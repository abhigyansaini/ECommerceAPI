using System;
using System.Text.Json;
using System.Threading.Tasks;
using StackExchange.Redis;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var db = _redis.GetDatabase();
            var value = await db.StringGetAsync(key);

            if (value.HasValue == false || value.IsNullOrEmpty)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(value.ToString()!);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null)
        {
            var db = _redis.GetDatabase();
            var serializedValue = JsonSerializer.Serialize(value);
            
            if (expirationTime.HasValue)
            {
                await db.StringSetAsync(key, serializedValue, expirationTime.Value);
            }
            else
            {
                await db.StringSetAsync(key, serializedValue);
            }
        }

        public async Task RemoveAsync(string key)
        {
            var db = _redis.GetDatabase();
            await db.KeyDeleteAsync(key);
        }
    }
}
