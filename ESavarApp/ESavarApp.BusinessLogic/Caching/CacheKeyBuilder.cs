using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Caching
{
    public static class CacheKeyBuilder
    {
        public static string BuildKey(string baseKey, object filterRequest)
        {
            if (filterRequest == null)
                return baseKey + "_List";

            var props = filterRequest.GetType().GetProperties();
            var keyParts = new List<string> { baseKey };
            foreach (var prop in props)
            {
                var value = prop.GetValue(filterRequest)?.ToString() ?? "null";
                keyParts.Add(value.Replace(":", "-"));
            }
            return string.Join(":", keyParts);
        }
    }
}
