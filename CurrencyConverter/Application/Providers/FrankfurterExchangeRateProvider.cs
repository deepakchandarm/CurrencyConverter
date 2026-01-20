using CurrencyConverter.Infrastructure.Domain.Models;
using CurrencyConverter.Infrastructure.Domain.Validation;
using CurrencyConverter.Interfaces;

namespace CurrencyConverter.Application.Providers
{
    public class FrankfurterExchangeRateProvider : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FrankfurterExchangeRateProvider> _logger;
        private readonly ICacheService _cacheService;

        public FrankfurterExchangeRateProvider(
            HttpClient httpClient,
            ILogger<FrankfurterExchangeRateProvider> logger,
            ICacheService cacheService)
        {
            _httpClient = httpClient;
            _logger = logger;
            _cacheService = cacheService;
        }

        public async Task<LatestRates> GetLatestRates(string baseCurrency, CancellationToken cancellationToken)
        {
            string cacheKey = $"latest:{baseCurrency}";
            var cachedData = await _cacheService.GetAsync<LatestRates>(cacheKey);
            if (cachedData is not null)
            {
                _logger.LogDebug("Cache hit for latest rates with cache key {CacheKey}", cacheKey);
                return cachedData;
            }
            var response = await _httpClient.GetAsync($"latest?base={baseCurrency}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var dto = await response.Content.ReadFromJsonAsync<FrankfurterLatestDto>(cancellationToken: cancellationToken);
            var filteredRates = FilterExcludedCurrencies(dto!.Rates);
            var latestRates = new LatestRates
            {
                Base = dto!.Base,
                Date = DateOnly.Parse(dto.Date),
                Rates = filteredRates
            };
            await _cacheService.SetAsync(cacheKey, latestRates, TimeSpan.FromMinutes(10));
            return latestRates;
        }

        public async Task<decimal> ConvertCurrency(string fromCurrency, string toCurrency, decimal amount, CancellationToken cancellationToken)
        {
            decimal rate;
            string cacheKey = $"latest:{fromCurrency}";
            var cachedData = await _cacheService.GetAsync<LatestRates>(cacheKey);
            if (cachedData is not null)
            {
                _logger.LogDebug("Cache hit for latest rates with cache key {CacheKey}", cacheKey);
                rate = cachedData.Rates[toCurrency];
            }
            else
            {
                var response = await _httpClient.GetAsync($"latest?base={fromCurrency}&symbols={toCurrency}", cancellationToken);

                response.EnsureSuccessStatusCode();
                var dto = await response.Content.ReadFromJsonAsync<FrankfurterLatestDto>(cancellationToken: cancellationToken);
                rate = dto!.Rates[toCurrency];
            }
            return rate * amount;
        }

        public async Task<HistoricalRates> GetHistoricalRates(string baseCurrency, DateOnly startDate, DateOnly endDate, int page, int pageSize, CancellationToken cancellationToken)
        {
            var historicalRates = new HistoricalRates()
            {
                Base = baseCurrency,
                Start = startDate,
                End = endDate
            };
            var cacheKey = $"historical:{baseCurrency}:{startDate:yyyy-MM-dd}:{endDate:yyyy-MM-dd}";
            var cachedData = await _cacheService.GetAsync<HistoricalRates>(cacheKey);
            if (cachedData is not null)
            {
                _logger.LogDebug("Cache hit for historical rates with cache key {CacheKey}", cacheKey);
                var pagedRates = cachedData.Rates
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                historicalRates.Rates = pagedRates;
            }
            else
            {
                var response = await _httpClient.GetAsync($"{startDate:yyyy-MM-dd}..{endDate:yyyy-MM-dd}?base={baseCurrency}", cancellationToken);
                response.EnsureSuccessStatusCode();
                var dto = await response.Content.ReadFromJsonAsync<FrankfurterHistoricalDto>(cancellationToken: cancellationToken);
                var data = dto!.Rates
                    .ToDictionary(kvp => kvp.Key, kvp => (IReadOnlyDictionary<string, decimal>)FilterExcludedCurrencies(kvp.Value));

                historicalRates.Rates = data;
                await _cacheService.SetAsync(cacheKey, historicalRates, TimeSpan.FromHours(12));
            }

            var pagedHistoricalRates = new HistoricalRates
            {
                Base = historicalRates.Base,
                Start = historicalRates.Start,
                End = historicalRates.End,
                Rates = historicalRates.Rates
                    .OrderBy(kvp => kvp.Key)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value)
            };
            return pagedHistoricalRates;
        }

        private static Dictionary<string, decimal> FilterExcludedCurrencies(
            Dictionary<string, decimal> rates)
        {
            return rates.Where(r => !CurrencyRules.IsExcluded(r.Key))
                .ToDictionary(r => r.Key, r => r.Value);
        }
    }
}
