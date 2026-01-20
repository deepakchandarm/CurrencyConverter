using CurrencyConverter.Application.Providers;
using CurrencyConverter.Infrastructure.Domain.Models;
using CurrencyConverter.Interfaces;
using CurrencyConverter.Tests.Unit.Helper;
using Microsoft.Extensions.Logging;
using Moq;

namespace CurrencyConverter.Tests.Unit
{
    public class FrankfurterExchangeRateProviderTests
    {
        private readonly Mock<ICacheService> _cacheMock;
        private readonly Mock<ILogger<FrankfurterExchangeRateProvider>> _loggerMock;

        public FrankfurterExchangeRateProviderTests()
        {
            _cacheMock = new Mock<ICacheService>();
            _loggerMock = new Mock<ILogger<FrankfurterExchangeRateProvider>>();
        }

        private FrankfurterExchangeRateProvider CreateProvider(HttpClient client)
        {
            return new FrankfurterExchangeRateProvider(
                client,
                _loggerMock.Object,
                _cacheMock.Object);
        }

        // -------------------------------
        // GetLatestRates
        // -------------------------------

        [Fact]
        public async Task GetLatestRates_ReturnsCachedData_WhenCacheHit()
        {
            var cached = new LatestRates
            {
                Base = "EUR",
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                Rates = new Dictionary<string, decimal> { { "USD", 1.1m } }
            };

            _cacheMock
                .Setup(c => c.GetAsync<LatestRates>("latest:EUR"))
                .ReturnsAsync(cached);

            var provider = CreateProvider(new HttpClient());

            var result = await provider.GetLatestRates("EUR", CancellationToken.None);

            Assert.Equal("EUR", result.Base);
            Assert.True(result.Rates.ContainsKey("USD"));
        }

        [Fact]
        public async Task GetLatestRates_FiltersExcludedCurrencies()
        {
            var dto = new FrankfurterLatestDto
            {
                Base = "EUR",
                Date = "2024-01-01",
                Rates = new Dictionary<string, decimal>
            {
                { "USD", 1.1m },
                { "TRY", 35.0m }
            }
            };

            var client = FakeHttpMessageHandler.CreateClient(dto);

            _cacheMock
                .Setup(c => c.GetAsync<LatestRates>("latest:EUR"))
                .ReturnsAsync((LatestRates?)null);

            var provider = CreateProvider(client);

            var result = await provider.GetLatestRates("EUR", CancellationToken.None);

            Assert.True(result.Rates.ContainsKey("USD"));
            Assert.False(result.Rates.ContainsKey("TRY"));
        }

        // -------------------------------
        // ConvertCurrency
        // -------------------------------

        [Fact]
        public async Task ConvertCurrency_UsesCache_WhenAvailable()
        {
            var cached = new LatestRates
            {
                Base = "EUR",
                Rates = new Dictionary<string, decimal> { { "USD", 2.0m } }
            };

            _cacheMock
                .Setup(c => c.GetAsync<LatestRates>("latest:EUR"))
                .ReturnsAsync(cached);

            var provider = CreateProvider(new HttpClient());

            var result = await provider.ConvertCurrency(
                "EUR", "USD", 10, CancellationToken.None);

            Assert.Equal(20m, result);
        }

        [Fact]
        public async Task ConvertCurrency_CallsApi_WhenCacheMiss()
        {
            var dto = new FrankfurterLatestDto
            {
                Base = "EUR",
                Rates = new Dictionary<string, decimal> { { "USD", 1.5m } }
            };

            var client = FakeHttpMessageHandler.CreateClient(dto);

            _cacheMock
                .Setup(c => c.GetAsync<LatestRates>("latest:EUR"))
                .ReturnsAsync((LatestRates?)null);

            var provider = CreateProvider(client);

            var result = await provider.ConvertCurrency(
                "EUR", "USD", 10, CancellationToken.None);

            Assert.Equal(15m, result);
        }

        // -------------------------------
        // GetHistoricalRates
        // -------------------------------

        [Fact]
        public async Task GetHistoricalRates_PaginatesCorrectly()
        {
            var dto = new FrankfurterHistoricalDto
            {
                Rates = new Dictionary<DateOnly, Dictionary<string, decimal>>
                {
                    [DateOnly.Parse("2024-01-01")] = new() { { "USD", 1.1m } },
                    [DateOnly.Parse("2024-01-02")] = new() { { "USD", 1.2m } },
                    [DateOnly.Parse("2024-01-03")] = new() { { "USD", 1.3m } }
                }
            };

            var client = FakeHttpMessageHandler.CreateClient(dto);

            _cacheMock
                .Setup(c => c.GetAsync<HistoricalRates>(It.IsAny<string>()))
                .ReturnsAsync((HistoricalRates?)null);

            var provider = CreateProvider(client);

            var result = await provider.GetHistoricalRates(
                "EUR",
                new DateOnly(2024, 1, 1),
                new DateOnly(2024, 1, 3),
                page: 1,
                pageSize: 2,
                CancellationToken.None);

            Assert.Equal(2, result.Rates.Count);
        }
    }
}