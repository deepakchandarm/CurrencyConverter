using CurrencyConverter.Application.Providers;

namespace CurrencyConverter.Interfaces
{
    public interface IProviderContextAccessor
    {
        ProviderContext GetCurrent();
    }
}
