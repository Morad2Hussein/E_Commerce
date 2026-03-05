

using E_Commerce.ServicesAbstraction.BaketServices;
using E_Commerce.Shared.DTOS.BasketDTOS;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }
        #region Get Basket By Id
        // Get : BaseUrl/api/baskets/{id}
        [HttpGet]
        public async Task<ActionResult<BasketDto>> GetBasket ([FromQuery] string id)
        {
            var basket =await  _basketService.GetBasketByIdAsync(id);
         return Ok(basket);
        }
        #endregion
        #region Create Or Update Basket
        // Post : BaseUrl/api/baskets
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket([FromBody] BasketDto basket)
        {
            var createdOrUpdatedBasket = await _basketService.CreateOrUpdate(basket);
            return Ok(createdOrUpdatedBasket);
        }
        #endregion

        #region Delete Basket By Id
        // Delete : BaseUrl/api/baskets/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBasket(string id)
        {
            var result = await _basketService.DeleteBasketAsync(id);
            
            return Ok(result);
        }
        #endregion

    }
}
