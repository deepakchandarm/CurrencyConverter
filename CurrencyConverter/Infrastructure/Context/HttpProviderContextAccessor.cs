using CurrencyConverter.Application.Providers;
using CurrencyConverter.Interfaces;
using System.Security.Claims;

namespace CurrencyConverter.Infrastructure.Context
{
    public class HttpProviderContextAccessor : IProviderContextAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HttpProviderContextAccessor(
            IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
        }

        public ProviderContext GetCurrent()
        {
            var httpContext = _httpContextAccessor.HttpContext;

            return new ProviderContext
            {
                ClientId = httpContext?.User.FindFirst("client_id")?.Value,
                Role = httpContext?.User.FindFirst(ClaimTypes.Role)?.Value,
                Environment = _webHostEnvironment.EnvironmentName
            };
        }
    }
}
