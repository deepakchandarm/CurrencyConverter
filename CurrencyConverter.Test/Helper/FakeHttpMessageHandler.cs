using System.Net;
using System.Text;
using System.Text.Json;

namespace CurrencyConverter.Tests.Unit.Helper
{
    internal sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public FakeHttpMessageHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_response);
        }

        public static HttpClient CreateClient(object responseObject)
        {
            var json = JsonSerializer.Serialize(responseObject);

            var handler = new FakeHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });

            return new HttpClient(handler)
            {
                BaseAddress = new Uri("https://api.app/")
            };
        }
    }
}
