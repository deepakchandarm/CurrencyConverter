namespace CurrencyConverter.Infrastructure.Domain.Models
{
    public sealed class FrankfurterHistoricalDto
    {
        public string Base { get; init; } = default!;
        public Dictionary<DateOnly, Dictionary<string, decimal>> Rates { get; init; } = default!;
    }
}
