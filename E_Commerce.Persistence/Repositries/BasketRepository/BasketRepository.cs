
using E_Commerce.Domain.Cantracts.Basket;
using E_Commerce.Domain.Entities.BasketModule;
using System.Text.Json;

namespace E_Commerce.Persistence.Repositries.BasketRepository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database; 
        public BasketRepository(IConnectionMultiplexer connection) {
         _database = connection.GetDatabase();
        }
        #region Create Or Update Basket
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan timeSpan = default)
        {
           var JsonBasket =  JsonSerializer.Serialize(basket);
           var IsCreatedOrUpdated = await _database.StringSetAsync(basket.Id, JsonBasket,
                (timeSpan == default) ? TimeSpan.FromDays(7) : timeSpan);
            if (IsCreatedOrUpdated)
            {
                return await GetBasketAsync(basket.Id);
            }
            return null;

        }
        #endregion

        #region Delete Basket 
        public async Task<bool> DeleteBasketAsync(string basketId) => await  _database.KeyDeleteAsync(basketId);

        
        #endregion
        #region Get Basket By Id
        public async Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
               var Basket = await _database.StringGetAsync(basketId);
                if (Basket.IsNullOrEmpty) return null;
                return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
        } 
        #endregion
    }
}
