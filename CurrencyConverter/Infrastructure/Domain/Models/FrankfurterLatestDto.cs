namespace CurrencyConverter.Infrastructure.Domain.Models
{
    public sealed class FrankfurterLatestDto
    {
        public string Base { get; init; } = default!;
        public string Date { get; init; } = default!;
        public Dictionary<string, decimal> Rates { get; init; } = default!;
    }
}
