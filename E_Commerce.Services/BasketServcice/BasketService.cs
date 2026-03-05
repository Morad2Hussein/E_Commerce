


namespace E_Commerce.Services.BasketServcice
{
    public class BasketService : IBasketService
    {
        private readonly    IBasketRepository  _basketRepository ;
         private readonly IMapper _mapper;
        public BasketService(IBasketRepository basketRepository , IMapper mapper) {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        #region Create Or Update Basket
        public async Task<BasketDto> CreateOrUpdate(BasketDto basket)
        {
            var CustomerBasket = _mapper.Map<BasketDto, CustomerBasket>(basket);
          var CreatedOrUpdateBasket = await  _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            return _mapper.Map<CustomerBasket, BasketDto>(CreatedOrUpdateBasket!);

        }

        #endregion
        #region Delete Basket By Id
        public async Task<bool> DeleteBasketAsync(string id)=> await _basketRepository.DeleteBasketAsync(id);
        #endregion
        #region Get Basket By Id 

        public async Task<BasketDto> GetBasketByIdAsync(string id)
        {
         var Basket = await   _basketRepository.GetBasketAsync(id);
            return  _mapper.Map<CustomerBasket, BasketDto>(Basket!);
        }

        #endregion
    }
}
