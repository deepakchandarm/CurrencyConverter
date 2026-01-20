using CurrencyConverter.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace CurrencyConverter.Infrastructure.Caching
{
    [ExcludeFromCodeCoverage]
    public class RedisCacheService : ICacheService
    {
        public Task<T?> GetAsync<T>(string key)
        {
            throw new NotImplementedException();
        }

        public Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            throw new NotImplementedException();
        }
    }
}
