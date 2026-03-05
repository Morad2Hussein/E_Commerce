using E_Commerce.Domain.Cantracts.CachingRepository;
namespace E_Commerce.Persistence.Repositries.CacheRepository
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
                        _database = connection.GetDatabase();
        }
        public async Task<string?> GetAysnc(string Cachekey)
        {
        var CacheValue = await _database.StringGetAsync(Cachekey);
            return CacheValue.IsNullOrEmpty ? null : CacheValue.ToString();

        }

        public async Task SetAsync(string Cachekey, string Cachevalue, TimeSpan TimeToLive)
        {
                 await _database.StringSetAsync(Cachekey, Cachevalue, TimeToLive);
        }
    }
}
