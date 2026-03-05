using E_Commerce.Presentation.Attributes;
using E_Commerce.Services.Abstraction.ProductServices;
using E_Commerce.Shared.DTOS.ProductDTOS;
using E_Commerce.Shared.Pagination;
using E_Commerce.Shared.QueryParams;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _productServices;

        public ProductController(IProductServices productServices)
        {
            _productServices = productServices;
        }


        #region GetAll Products

        [HttpGet]
        [RedisCache]
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProduct([FromQuery] ProductQueryParams queryParams)
        {
            var products = await _productServices.GetAllProductsAsync(queryParams);
            return Ok(products);

        }
        #endregion

        #region Get Product By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var product = await _productServices.GetProductByAsync(id);
            if (product == null)
            {
                return NotFound(new { Message = "Product not found." });
            }
            return Ok(product);
        }
        #endregion
        #region Get All Product Types
        [HttpGet("type")]
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllProductTypes()
        {
            var types = await _productServices.GetAllProductTypesAsync();
            return Ok(types);
        }
        #endregion
        #region Get All Product Brands
        [HttpGet("brand")]
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllProductBrands()
        {
            var brands = await _productServices.GetAllProductBrandsAsync();
            return Ok(brands);
        }
        #endregion
    }
}
