using CurrencyConverter.Infrastructure.Caching;
using CurrencyConverter.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.Tests.Unit
{
    public sealed class MemoryCacheServiceTests
    {
        private readonly ICacheService _cache;

        public MemoryCacheServiceTests()
        {
            var memoryCache = new MemoryCache(new MemoryCacheOptions());
            _cache = new MemoryCacheService(memoryCache);
        }

        [Fact]
        public async Task SetAndGet_ReturnsCachedValue()
        {
            // Arrange
            var key = "test-key";
            var value = 42;

            // Act
            await _cache.SetAsync(key, value, TimeSpan.FromMinutes(1));
            var result = await _cache.GetAsync<int?>(key);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(42, result);
        }

        [Fact]
        public async Task ExpiredEntry_ReturnsNull()
        {
            // Arrange
            var key = "expired-key";

            // Act
            await _cache.SetAsync(key, 10, TimeSpan.FromMilliseconds(10));
            await Task.Delay(50);
            var result = await _cache.GetAsync<int?>(key);

            // Assert
            Assert.Null(result);
        }
    }
}
