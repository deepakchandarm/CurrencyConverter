namespace CurrencyConverter.Infrastructure.Domain.Models
{
    public sealed class LatestRates
    {
        public string Base { get; init; } = default!;
        public DateOnly Date { get; init; }
        public IReadOnlyDictionary<string, decimal> Rates { get; init; } = default!;
    }
}
