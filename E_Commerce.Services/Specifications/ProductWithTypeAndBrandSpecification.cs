
namespace E_Commerce.Services.Specifications
{
    internal class ProductWithTypeAndBrandSpecification : BaseSpecification<Product , int>
    {
        public ProductWithTypeAndBrandSpecification(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
        public ProductWithTypeAndBrandSpecification(ProductQueryParams queryParams) :
            base(
                SpecificationsProductHelper.GetProductCriteria(queryParams)
                )
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);

            #region Sorting
            // Add Sorting
            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;

            }
            #endregion
            #region Paginations

            ApplyPagination (queryParams.PageSize, queryParams.PageIndex);
            #endregion


        }
    }
}
