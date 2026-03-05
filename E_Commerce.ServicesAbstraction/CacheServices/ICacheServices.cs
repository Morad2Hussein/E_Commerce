
namespace E_Commerce.ServicesAbstraction.CacheServices
{
    public interface ICacheServices
    {
        Task<string?> GetAysnc(string Cachekey);
        Task SetAsync(string Cachekey, object Cachevalue, TimeSpan TimeToLive);
    }
}
