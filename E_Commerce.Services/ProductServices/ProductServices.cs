


namespace E_Commerce.Services.ProductServices
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BrandDTO>> GetAllProductBrandsAsync()
        {

            var Brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDTO>>(Brands);

        }

        public async Task<PaginatedResult<ProductDTO>> GetAllProductsAsync(ProductQueryParams queryParams)
        {
            var Repo = _unitOfWork.GetRepository<Product, int>();
            var Spec = new ProductWithTypeAndBrandSpecification(queryParams);
            var Products = await Repo.GetAllAsync(Spec);
            var DataToRetrun = _mapper.Map<IEnumerable<ProductDTO>>(Products);
            var CountResult = DataToRetrun.Count();
            var CountSpec =  new ProductCountSpecification(queryParams);
            var CountAllProducts = await Repo.CountAsync(CountSpec);
            return new PaginatedResult<ProductDTO>
                (queryParams.PageIndex, CountResult, CountAllProducts, DataToRetrun);

        }

        public async Task<IEnumerable<TypeDTO>> GetAllProductTypesAsync()
        {
            var Types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            return _mapper.Map<IEnumerable<TypeDTO>>(Types); 
        }

        public async Task<ProductDTO> GetProductByAsync(int id)
        {
             var Spec = new ProductWithTypeAndBrandSpecification(id);
            var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Spec);
            return _mapper.Map<ProductDTO>(Product);

        }
    }
}
