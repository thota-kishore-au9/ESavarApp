using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Caching
{
    public class CacheProvider : ICacheProvider
    {
        private readonly IMemoryCache _cache;

        public CacheProvider(IMemoryCache memoryCache)
        {
            _cache = memoryCache;
        }

        public T GetOrSet<T>(string key, Func<T> fetchData, TimeSpan? absoluteExpire = null)
        {
            if (_cache.TryGetValue(key, out T value))
            {
                return value;
            }

            value = fetchData();

            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = absoluteExpire ?? TimeSpan.FromHours(1)
            };

            _cache.Set(key, value, options);

            return value;
        }

        public async Task<TResult> GetListAsync<TResult>(Func<Task<TResult>> factory)
        {
            return await factory();
        }

        public async Task<TResult> GetItemAsync<TResult>(object id, Func<Task<TResult>> factory)
        {
            return await factory();
        }

        public void Set<T>(string key, T value, MemoryCacheEntryOptions options)
        {
            _cache.Set(key, value, options);
        }

        public bool TryGetValue<T>(string key, out T value)
        {
            return _cache.TryGetValue(key, out value);
        }

        public void Remove(string key)
        {
            _cache.Remove(key);
        }

        public async Task ClearAsync()
        {
            if (_cache is MemoryCache memoryCache)
            {
                memoryCache.Compact(1.0);
            }

            await Task.CompletedTask;
        }
    }
}
