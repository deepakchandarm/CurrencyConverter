namespace CurrencyConverter.Infrastructure.Domain.Validation
{
    public static class CurrencyRules
    {
        public static readonly HashSet<string> ExcludedCurrencies = new(StringComparer.OrdinalIgnoreCase)
        {
            "TRY",
            "PLN",
            "THB",
            "MXN"
        };

        public static bool IsExcluded(string currency)
        {
            return ExcludedCurrencies.Contains(currency);
        }
    }
}
