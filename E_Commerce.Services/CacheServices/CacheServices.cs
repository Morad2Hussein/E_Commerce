using E_Commerce.Domain.Cantracts.CachingRepository;
using E_Commerce.ServicesAbstraction.CacheServices;
using System.Text.Json;

namespace E_Commerce.Services.CacheServices
{
    public class CacheServices : ICacheServices
    {
        private readonly ICacheRepository _cacheRepository;
        public CacheServices(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public async Task<string?> GetAysnc(string Cachekey)
        {
            return await _cacheRepository.GetAysnc(Cachekey);
        }

        public async Task SetAsync(string Cachekey, object Cachevalue, TimeSpan TimeToLive)
        {
            var Value = JsonSerializer.Serialize(Cachevalue);
            await _cacheRepository.SetAsync(Cachekey, Value, TimeToLive);
        }
    }
}
