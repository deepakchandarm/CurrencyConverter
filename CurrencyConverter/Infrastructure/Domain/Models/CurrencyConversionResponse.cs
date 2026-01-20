namespace CurrencyConverter.Infrastructure.Domain.Models
{
    public class CurrencyConversionResponse
    {
        public string? FromCurrency { get; internal set; }
        public string? ToCurrency { get; internal set; }
        public decimal OriginalAmount { get; internal set; }
        public decimal ConvertedAmount { get; internal set; }
    }
}
