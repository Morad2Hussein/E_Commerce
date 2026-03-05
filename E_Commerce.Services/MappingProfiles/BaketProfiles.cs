
namespace E_Commerce.Services.MappingProfiles
{
    public class BaketProfiles : Profile
    {
        public BaketProfiles()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItems, BasketItemDto>().ReverseMap();
        }

    }
}
