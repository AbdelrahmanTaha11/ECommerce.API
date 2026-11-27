using ECommerce.Domain.Contracts;
using StackExchange.Redis;


namespace ECommerce.Infrastructure.Repositories
{
    public class CacheRepository : ICacheRepository
    {
        private readonly StackExchange.Redis.IDatabase database;
        public CacheRepository(IConnectionMultiplexer connection) 
        {
            database = connection.GetDatabase();
        }

        public async Task<string?> GetAsync(string cachekey)
        {
            var value =await database.StringGetAsync(cachekey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string cachekey, string cacheValue, TimeSpan? timeToLive = null)
        {
            var value = await database.StringSetAsync(cachekey, cacheValue, timeToLive ?? TimeSpan.FromDays(2));
        }
    }
}
