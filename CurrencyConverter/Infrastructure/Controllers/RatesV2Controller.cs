using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace CurrencyConverter.Infrastructure.Controllers
{
    [ExcludeFromCodeCoverage]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/rates")]
    public class RatesV2Controller : ApiControllerBase
    {
        [HttpGet("latest")]
        public async Task<string> GetLatestTest()
        {
            return "TestV2";
        }
    }
}
