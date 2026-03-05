



namespace E_Commerce.Services.Specifications
{
    internal class ProductCountSpecification : BaseSpecification<Product, int>
    {
       public ProductCountSpecification (ProductQueryParams productQuery) : base(
               SpecificationsProductHelper.GetProductCriteria(productQuery)
                )
        {
        }


    }
}
