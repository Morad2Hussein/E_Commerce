
namespace E_Commerce.Domain.Cantracts.CachingRepository
{
    public interface ICacheRepository
    {
        Task<string?> GetAysnc(string Cachekey);
        Task SetAsync(string Cachekey, string Cachevalue, TimeSpan TimeToLive);
    }
}
