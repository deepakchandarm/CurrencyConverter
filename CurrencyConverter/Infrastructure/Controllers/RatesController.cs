using Asp.Versioning;
using CurrencyConverter.Infrastructure.Domain.Models;
using CurrencyConverter.Infrastructure.Domain.Validation;
using CurrencyConverter.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Infrastructure.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/rates")]
    public class RatesController : ApiControllerBase
    {
        private readonly ILogger<RatesController> _logger;
        private readonly IExchangeRateProvider _rateProvider;

        public RatesController(ILogger<RatesController> logger,
            IExchangeRateProviderFactory rateProviderFactory,
            IProviderContextAccessor providerContextAccessor)
        {
            _logger = logger;
            _rateProvider = rateProviderFactory.GetProvider(providerContextAccessor.GetCurrent());
        }

        /// <summary>
        /// Retrieves the latest currency exchange rates using the specified base currency.
        /// </summary>
        /// <param name="baseCurrency">The currency code to use as the base for exchange rates. Defaults to "EUR" if not specified. Must
        /// be a valid, supported currency code.</param>
        /// <returns>An <see cref="IActionResult"/> containing the latest exchange rates for the specified base currency if
        /// available; otherwise, a NotFound result if rates are not found.</returns>
        [HttpGet("latest")]
        [Authorize(Policy = "CanReadLatest")]
        public async Task<IActionResult> GetLatestRates([FromQuery] string baseCurrency = "EUR", CancellationToken cancellationToken = default)
        {
            CurrencyValidator.Validate(baseCurrency);

            var rates = await _rateProvider.GetLatestRates(baseCurrency.ToUpperInvariant(), cancellationToken);
            if (rates == null)
            {
                return NotFound("Rates not found.");
            }
            return Ok(rates);
        }

        /// <summary>
        /// Converts a specified amount from one currency to another using the exchange rate
        /// </summary>
        /// <param name="request">The currency conversion request containing the source currency, target currency, and amount to convert.
        /// Cannot be null.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing the conversion result if the exchange rate is found; otherwise, a
        /// <see cref="NotFoundObjectResult"/> if the conversion rate is unavailable.</returns>
        [HttpPost("convert")]
        [Authorize(Policy = "CanConvert")]
        public async Task<IActionResult> ConvertCurrency([FromBody] CurrencyConversionRequest request, CancellationToken cancellationToken = default)
        {
            CurrencyValidator.Validate(request.FromCurrency);
            CurrencyValidator.Validate(request.ToCurrency);

            var result = await _rateProvider.ConvertCurrency(request.FromCurrency.ToUpperInvariant(),
                request.ToCurrency.ToUpperInvariant(), request.Amount, cancellationToken);
            if (result == null)
            {
                return NotFound("Conversion rate not found.");
            }
            return Ok(new CurrencyConversionResponse
            {
                FromCurrency = request.FromCurrency.ToUpperInvariant(),
                ToCurrency = request.ToCurrency.ToUpperInvariant(),
                OriginalAmount = request.Amount,
                ConvertedAmount = result
            });
        }

        /// <summary>
        /// Retrieves the historical values for the specified base currency
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="baseCurrency"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("historical")]
        [Authorize(Policy = "CanReadHistorical")]
        public async Task<IActionResult> GetHistoricalRates(
            [FromQuery] DateOnly startDate,
            [FromQuery] DateOnly endDate,
            [FromQuery] string baseCurrency = "EUR",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            CurrencyValidator.Validate(baseCurrency);

            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and Pagesize must be greater than 0");

            var result = await _rateProvider.GetHistoricalRates(
                baseCurrency.ToUpperInvariant(),
                startDate,
                endDate,
                page,
                pageSize,
                cancellationToken);

            return Ok(result);
        }
    }
}