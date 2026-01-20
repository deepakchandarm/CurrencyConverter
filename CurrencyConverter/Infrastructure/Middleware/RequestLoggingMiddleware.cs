using System.Diagnostics;

namespace CurrencyConverter.Infrastructure.Middleware
{
    public sealed class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            await _next(context);
            stopwatch.Stop();
            _logger.LogInformation("HTTP {Method} {Path} responded {StatusCode} in {ElapsedMs}ms | ClientId={ClientId} | ClientIP={ClientIP}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                context.User.FindFirst("client_id")?.Value ?? "anonymous",
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown");
                //"Finished handling request",
                //new
                //{
                //    ClientIp = context.Connection.RemoteIpAddress?.ToString(),
                //    ClientId = context.User.FindFirst("client_id")?.Value,
                //    Method = context.Request.Method,
                //    Path = context.Request.Path,
                //    StatusCode = context.Response.StatusCode,
                //    ResponseTime = stopwatch.ElapsedMilliseconds,
                //    TraceId = Activity.Current?.TraceId.ToString()
                //});
        }
    }
}
