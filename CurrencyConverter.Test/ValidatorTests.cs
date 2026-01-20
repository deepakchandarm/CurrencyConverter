using CurrencyConverter.Infrastructure.Domain.Exceptions;
using CurrencyConverter.Infrastructure.Domain.Validation;

namespace CurrencyConverter.Tests.Unit
{
    public class ValidatorTests
    {
        [Fact]
        public async Task CurrencyValidator_ThrowsInvalid()
        {
            // Arrange
            var invalidCurrency = "PLN";
            // Act & Assert
            Assert.Throws<InvalidCurrencyException>(() =>
                CurrencyValidator.Validate(invalidCurrency));
        }
    }
}
