using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Caching
{
    public interface ICacheProvider
    {
        T GetOrSet<T>(string key, Func<T> fetchData, TimeSpan? absoluteExpire = null);

        Task<TResult> GetListAsync<TResult>(Func<Task<TResult>> factory);

        Task<TResult> GetItemAsync<TResult>(object id, Func<Task<TResult>> factory);

        void Set<T>(string key, T value, MemoryCacheEntryOptions options);

        bool TryGetValue<T>(string key, out T value);

        void Remove(string key);

        Task ClearAsync();
    }
}
