using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace CurrencyConverter.Infrastructure.Controllers
{
    [ExcludeFromCodeCoverage]
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ApiControllerBase : ControllerBase
    {
        protected string ClientId => User?.FindFirst("client_id")?.Value ?? string.Empty;
    }
}
