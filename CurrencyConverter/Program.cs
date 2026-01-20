using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using CurrencyConverter.Application.Providers;
using CurrencyConverter.Application.Resilience;
using CurrencyConverter.Infrastructure.Caching;
using CurrencyConverter.Infrastructure.Context;
using CurrencyConverter.Infrastructure.Middleware;
using CurrencyConverter.Infrastructure.Observability;
using CurrencyConverter.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Formatting.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Logging - Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "CurrencyConverter")
    .Enrich.With<ActivityEnricher>()
    .WriteTo.Console(new JsonFormatter())
    .CreateLogger();
builder.Logging.ClearProviders();
builder.Logging.AddSerilog();
builder.Host.UseSerilog();

// OpenTelemetry Tracing
builder.Services.AddOpenTelemetry()
    .WithTracing(tracer =>
    {
        tracer
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddConsoleExporter();
    });

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SigningKey"])
                ),
            RoleClaimType = "role"
        };
    });

// Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("PerClientPolicy", context =>
    {
        var clientId = context.User.FindFirst("client_id")?.Value ?? "anonymous";

        var role = context.User.FindFirst("role")?.Value ?? "basic";

        (var limit, var queue) = role switch
        {
            "premium" => (120, 20),
            "standard" => (60, 10),
            _ => (30, 5)
        };

        return RateLimitPartition.GetFixedWindowLimiter(
            clientId,
            _ => new FixedWindowRateLimiterOptions()
            {
                PermitLimit = limit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = queue,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            });
    });

    options.OnRejected = async (context, _) =>
    {
        var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogWarning("Rate Limit Exceeded for client_id:{ClientId}, path:{Path}",
                context.HttpContext.User.FindFirst("client_id")?.Value,
                context.HttpContext.Request.Path);
    };
});

// Authorization
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanReadLatest", policy => policy.RequireRole("basic", "standard", "premium"))
    .AddPolicy("CanConvert", policy => policy.RequireRole("standard", "premium"))
    .AddPolicy("CanReadHistorical", policy => policy.RequireRole("premium"));

// Dependency Injection
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IProviderContextAccessor, HttpProviderContextAccessor>();
builder.Services.AddScoped<IExchangeRateProviderFactory, ExchangeRateProviderFactory>();
builder.Services.AddScoped<MockExchangeRateProvider>();
builder.Services.AddHttpClient<FrankfurterExchangeRateProvider>(client =>
{
    client.BaseAddress = new Uri("https://api.frankfurter.app/");
    client.Timeout = TimeSpan.FromSeconds(10);
}).AddPolicyHandler(PollyPolicies.RetryPolicy)
  .AddPolicyHandler(PollyPolicies.CircuitBreakerPolicy);
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

// Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token"
    });
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement()
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        app.Services.GetRequiredService<IApiVersionDescriptionProvider>()
            .ApiVersionDescriptions
            .ToList()
            .ForEach(description =>
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            });
    });
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers()
    .RequireRateLimiting("PerClientPolicy");

app.Run();
