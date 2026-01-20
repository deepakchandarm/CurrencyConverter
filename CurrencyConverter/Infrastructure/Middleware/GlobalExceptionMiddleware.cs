using CurrencyConverter.Infrastructure.Domain.Exceptions;

namespace CurrencyConverter.Infrastructure.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (InvalidCurrencyException ex)
            {
                _logger.LogWarning(ex, "Invalid currency {Currency} in request {Path}.", ex.Currency, context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    error = ex.Message
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unhandled Exception");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                var errorResponse = new
                {
                    error = "An unexpected error occurred"
                };
                await context.Response.WriteAsJsonAsync(errorResponse);
            }
        }
    }
}
