namespace E_Commerce.Domain.Entities.BasketModule
{
    public class BasketItems
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; } 
        public int Quantity { get; set; }   
    } 
}
