using CurrencyConverter.Infrastructure.Domain.Models;
using CurrencyConverter.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CurrencyConverter.Tests.Integration
{
    public class RatesApiTests :
        IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public RatesApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetLatest_WithoutToken_Returns401()
        {
            var response = await _client.GetAsync("/api/v1/rates/latest");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetLatest_WithBasicRole_Returns200()
        {
            var token = TestJwtGenerator.Basic();

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/v1/rates/latest");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            Assert.Equal("EUR", json.GetProperty("base").GetString());
            Assert.True(json.GetProperty("rates").EnumerateObject().Any());
        }

        [Fact]
        public async Task GetLatest_WithExcludedCurrency_Returns400()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", TestJwtGenerator.Premium());

            var response = await _client.GetAsync("/api/v1/rates/latest?baseCurrency=TRY");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Convert_WithBasicRole_Returns403()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", TestJwtGenerator.Basic());

            var response = await _client.PostAsync(
                "/api/v1/rates/convert",
                JsonContent.Create(new
                {
                    from = "EUR",
                    to = "USD",
                    amount = 10
                }));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Convert_WithStandardRole_Returns200()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", TestJwtGenerator.Standard());

            var response = await _client.PostAsync(
                "/api/v1/rates/convert",
                JsonContent.Create(new CurrencyConversionRequest
                {
                    FromCurrency = "EUR",
                    ToCurrency = "USD",
                    Amount = 10
                }));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Historical_WithStandardRole_Returns403()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", TestJwtGenerator.Standard());

            var response = await _client.GetAsync(
                "/api/v1/rates/historical" +
                "?baseCurrency=EUR" +
                "&start=2024-01-01" +
                "&end=2024-01-10");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Historical_WithPremiumRole_Returns200()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", TestJwtGenerator.Premium());

            var response = await _client.GetAsync(
                "/api/v1/rates/historical" +
                "?baseCurrency=EUR" +
                "&startDate=2024-01-01" +
                "&endDate=2024-01-10");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
