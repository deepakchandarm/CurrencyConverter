namespace CurrencyConverter.Infrastructure.Domain.Exceptions
{
    public class InvalidCurrencyException : Exception
    {
        public string Currency { get; }

        public InvalidCurrencyException(string currency) : base($"The currency '{currency}' is not supported.")
        {
            Currency = currency;
        }
    }
}
