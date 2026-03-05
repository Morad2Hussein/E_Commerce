namespace E_Commerce.Shared.DTOS.BasketDTOS
{
    public record BasketDto(string Id , ICollection<BasketItemDto> Items);
}
