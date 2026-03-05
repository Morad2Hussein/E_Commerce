

using E_Commerce.Domain.Entities.BasketModule;

namespace E_Commerce.Domain.Cantracts.Basket
{
    public interface IBasketRepository
    {
        // Create or update a basket
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeSpan = default);

        // Get a basket by id
        Task<CustomerBasket?> GetBasketAsync(string basketId);
        // Delete a basket by id
        Task<bool> DeleteBasketAsync(string basketId);

    }
}
