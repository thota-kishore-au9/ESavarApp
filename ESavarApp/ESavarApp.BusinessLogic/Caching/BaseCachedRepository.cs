using ESavarApp.BusinessLogic.Caching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public abstract class BaseCachedRepository<T>
    {
        protected readonly ICacheProvider _cache;
        private readonly string _baseKey;

        protected BaseCachedRepository(ICacheProvider cacheProvider, string baseKey)
        {
            _cache = cacheProvider;
            _baseKey = baseKey;
        }

        protected async Task<List<T>> GetAllCachedAsync(Func<Task<List<T>>> factory)
        {
            string key = _baseKey + "_List";

            if (_cache.TryGetValue(key, out List<T> cached))
            {
                return cached;
            }

            var data = await factory();

            _cache.Set(key, data, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(3),
                SlidingExpiration = TimeSpan.FromHours(1),
                Size = 1024
            });

            return data;
        }

        protected async Task<List<T>> GetAllCachedAsync(object filterRequest, Func<Task<List<T>>> factory)
        {
            string key = CacheKeyBuilder.BuildKey(_baseKey, filterRequest);

            if (_cache.TryGetValue(key, out List<T> cached))
                return cached;

            var data = await factory();

            _cache.Set(key, data, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(3),
                SlidingExpiration = TimeSpan.FromHours(1),
                Size = 1024
            });

            return data;
        }

        protected async Task<TEntity?> GetCachedItemAsync<TEntity>(
            int id,
            IQueryable<TEntity> query,
            Func<Task<TEntity?>> getData)
            where TEntity : class
        {
            string key = _baseKey + "_" + id;

            if (_cache.TryGetValue(key, out TEntity cached))
            {
                return cached;
            }

            var item = await getData();

            if (item != null)
            {
                _cache.Set(key, item, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(3),
                    SlidingExpiration = TimeSpan.FromHours(1),
                    Size = 1024
                });
            }

            return item;
        }

        protected void ClearCache()
        {
            _cache.Remove(_baseKey + "_List");
        }

        protected void ClearItemCache(int id)
        {
            _cache.Remove(_baseKey + "_" + id);
        }
    }
}
