
using E_Commerce.Shared.DTOS.BasketDTOS;

namespace E_Commerce.ServicesAbstraction.BaketServices
{
    public interface IBasketService
    {
        Task<BasketDto> CreateOrUpdate(BasketDto basket);
        Task<BasketDto> GetBasketByIdAsync(string id);
        Task<bool> DeleteBasketAsync(string id);
    }
}
