using CurrencyConverter.Infrastructure.Domain.Models;
using CurrencyConverter.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace CurrencyConverter.Application.Providers
{
    [ExcludeFromCodeCoverage]
    public class MockExchangeRateProvider : IExchangeRateProvider
    {
        public Task<decimal> ConvertCurrency(string fromCurrency, string toCurrency, decimal amount, CancellationToken cancellationToken)
        {
            return Task.FromResult(amount * 1.1m);
        }

        public Task<HistoricalRates> GetHistoricalRates(string baseCurrency, DateOnly startDate, DateOnly endDate, int page, int pageSize, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HistoricalRates
            {
                Base = baseCurrency,
                Start = startDate,
                End = endDate,
                Rates = new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>
                {
                    [startDate] = new Dictionary<string, decimal>
                    {
                        ["USD"] = 1.2m,
                        ["GBP"] = 0.9m
                    },
                    [endDate] = new Dictionary<string, decimal>
                    {
                        ["USD"] = 1.3m,
                        ["GBP"] = 0.95m
                    }
                }
            });
        }

        public Task<LatestRates> GetLatestRates(string baseCurrency, CancellationToken cancellationToken)
        {
            return Task.FromResult(new LatestRates
            {
                Base = baseCurrency,
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                Rates = new Dictionary<string, decimal>
                {
                    ["USD"] = 1.2m,
                    ["GBP"] = 0.9m,
                    ["EUR"] = 1.0m
                }
            });
        }
    }
}