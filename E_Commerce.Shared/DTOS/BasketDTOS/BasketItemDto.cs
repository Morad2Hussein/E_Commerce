
using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Shared.DTOS.BasketDTOS
{
    public record BasketItemDto(
        int Id,
        string Name,
        string PictureUrl,
        [Range (1, 10000)]
        decimal Price,
        [Range (1 , 100)]
        int Quantity

        );


}
