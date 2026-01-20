using Polly;
using Polly.Extensions.Http;
using Serilog;
using System.Diagnostics.CodeAnalysis;

namespace CurrencyConverter.Application.Resilience
{
    [ExcludeFromCodeCoverage]
    public static class PollyPolicies
    {
        public static IAsyncPolicy<HttpResponseMessage> RetryPolicy =>
            HttpPolicyExtensions
                .HandleTransientHttpError() // 5xx, 408
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: retryAttempt =>
                        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), // 2s, 4s, 8s
                    onRetry: (outcome, timespan, retryAttempt, _) =>
                    {
                        Log.Warning(
                            "Retry {RetryAttempt} after {Delay}s due to {Reason}",
                            retryAttempt,
                            timespan.TotalSeconds,
                            outcome.Exception?.Message ??
                            outcome.Result?.StatusCode.ToString());
                    });

        public static IAsyncPolicy<HttpResponseMessage> CircuitBreakerPolicy =>
            HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromSeconds(30),
                    onBreak: (outcome, breakDelay) =>
                    {
                        Log.Error(
                            "Circuit opened for {BreakDelay}s due to {Reason}",
                            breakDelay.TotalSeconds,
                            outcome.Exception?.Message ??
                            outcome.Result?.StatusCode.ToString());
                    },
                    onReset: () =>
                    {
                        Log.Information("Circuit closed");
                    },
                    onHalfOpen: () =>
                    {
                        Log.Information("Circuit half-open");
                    });
    }

}
