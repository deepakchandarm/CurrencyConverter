
using CurrencyConverter.Infrastructure.Domain.Models;

namespace CurrencyConverter.Interfaces
{
    public interface IExchangeRateProvider
    {
        Task<LatestRates> GetLatestRates(string baseCurrency, CancellationToken cancellationToken);
        Task<decimal> ConvertCurrency(string fromCurrency, string toCurrency, decimal amount, CancellationToken cancellationToken);
        Task<HistoricalRates> GetHistoricalRates(string baseCurrency, DateOnly startDate, DateOnly endDate, int page, int pageSize, CancellationToken cancellationToken);
    }
}
