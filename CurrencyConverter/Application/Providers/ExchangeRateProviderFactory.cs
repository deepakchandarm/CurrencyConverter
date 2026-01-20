using CurrencyConverter.Interfaces;

namespace CurrencyConverter.Application.Providers
{
    public class ExchangeRateProviderFactory : IExchangeRateProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public ExchangeRateProviderFactory(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        public IExchangeRateProvider GetProvider(ProviderContext providerContext)
        {
            if (providerContext.Environment == Environments.Development && _configuration["IsExchangeRateMocked"] == "true")
            {
                return _serviceProvider.GetRequiredService<MockExchangeRateProvider>();
            }
            return _serviceProvider.GetRequiredService<FrankfurterExchangeRateProvider>();
        }
    }
}
