using System;
using System.Configuration;
using System.Runtime.Caching;

namespace AdoNetDataService.Services
{
    public static class ProductCache
    {
        private static readonly ObjectCache Cache = MemoryCache.Default;
        private const string AllProductsKey = "products:all";

        private static int ExpirationSeconds
        {
            get
            {
                int seconds;
                return int.TryParse(ConfigurationManager.AppSettings["CacheExpirationSeconds"], out seconds) && seconds > 0
                    ? seconds : 60;
            }
        }

        public static T GetOrCreate<T>(string key, Func<T> factory)
        {
            var cached = Cache.Get(key);
            if (cached != null) return (T)cached;

            var value = factory();
            Cache.Set(key, value, DateTimeOffset.Now.AddSeconds(ExpirationSeconds));
            return value;
        }

        public static string AllProductsKeyValue { get { return AllProductsKey; } }

        public static void Invalidate()
        {
            Cache.Remove(AllProductsKey);
        }
    }
}
