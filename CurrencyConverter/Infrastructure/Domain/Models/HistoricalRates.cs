namespace CurrencyConverter.Infrastructure.Domain.Models
{
    public sealed class HistoricalRates
    {
        public string Base { get; init; } = default!;
        public DateOnly Start { get; init; }
        public DateOnly End { get; init; }
        public IReadOnlyDictionary<DateOnly, IReadOnlyDictionary<string, decimal>> Rates { get; set; } = default!;
    }
}
