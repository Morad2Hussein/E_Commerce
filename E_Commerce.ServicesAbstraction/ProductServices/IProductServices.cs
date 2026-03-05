
using E_Commerce.Shared.DTOS.ProductDTOS;
using E_Commerce.Shared.Pagination;
using E_Commerce.Shared.QueryParams;

namespace E_Commerce.Services.Abstraction.ProductServices
{
    public interface IProductServices
    {
        #region Get all and by id 

        Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams);
        Task<ProductDTO> GetProductByAsync(int id);
        #endregion
        #region Get Brand and Type
          Task<IEnumerable<BrandDTO>> GetAllProductBrandsAsync();
        Task<IEnumerable<TypeDTO>> GetAllProductTypesAsync();

        #endregion


    }
}
