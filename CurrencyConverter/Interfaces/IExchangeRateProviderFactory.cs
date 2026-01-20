using CurrencyConverter.Application.Providers;

namespace CurrencyConverter.Interfaces
{
    public interface IExchangeRateProviderFactory
    {
        IExchangeRateProvider GetProvider(ProviderContext providerContext);
    }
}
