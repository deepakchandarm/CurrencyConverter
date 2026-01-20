using CurrencyConverter.Infrastructure.Domain.Exceptions;

namespace CurrencyConverter.Infrastructure.Domain.Validation
{
    public static class CurrencyValidator
    {
        public static void Validate(string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new InvalidCurrencyException(currency ?? "null");
            }
            if (CurrencyRules.IsExcluded(currency))
            {
                throw new InvalidCurrencyException(currency);
            }
        }
    }
}
