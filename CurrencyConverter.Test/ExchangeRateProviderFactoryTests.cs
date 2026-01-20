using CurrencyConverter.Application.Providers;
using CurrencyConverter.Infrastructure.Caching;
using CurrencyConverter.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CurrencyConverter.Tests.Unit
{
    public sealed class ExchangeRateProviderFactoryTests
    {
        [Fact]
        public void DevelopmentEnvironment_ReturnsMockProvider()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                        .AddInMemoryCollection([
                            new KeyValuePair<string, string?>("IsExchangeRateMocked", "true")
                        ])
                        .Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(config);
            services.AddScoped<MockExchangeRateProvider>();
            services.AddMemoryCache();
            services.AddScoped<ICacheService, MemoryCacheService>();
            services.AddHttpClient<FrankfurterExchangeRateProvider>();

            var serviceProvider = services.BuildServiceProvider();

            var factory = new ExchangeRateProviderFactory(serviceProvider, config);

            var context = new ProviderContext
            {
                Environment = Environments.Development
            };

            // Act
            var provider = factory.GetProvider(context);

            // Assert
            Assert.NotNull(provider);
            Assert.IsType<MockExchangeRateProvider>(provider);
        }

        [Fact]
        public void DevelopmentEnvironment_ReturnsFrankfurterProvider()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                        .AddInMemoryCollection([
                            new KeyValuePair<string, string?>("IsExchangeRateMocked", "false")
                        ])
                        .Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(config);
            services.AddScoped<MockExchangeRateProvider>();
            services.AddMemoryCache();
            services.AddScoped<ICacheService, MemoryCacheService>();
            services.AddHttpClient<FrankfurterExchangeRateProvider>();

            var serviceProvider = services.BuildServiceProvider();

            var factory = new ExchangeRateProviderFactory(serviceProvider, config);

            var context = new ProviderContext
            {
                Environment = Environments.Development
            };

            // Act
            var provider = factory.GetProvider(context);

            // Assert
            Assert.NotNull(provider);
            Assert.IsType<FrankfurterExchangeRateProvider>(provider);
        }
    }
}
