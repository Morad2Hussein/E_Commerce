

namespace E_Commerce.Shared.QueryParams
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? Search { get; set; }
        public ProductSortingOptions Sort { get; set; }
        private int _pageIndex = 1;
        public int PageIndex
        {
            get
            {
                return _pageIndex;
            }
            set
            {
                 _pageIndex = (value <= 0) ? 1  : value;

            }
        }
        private const int DefualtPageSize = 5;
        private const int MaxPageSize = 10;
        private int _pageSize = DefualtPageSize;
         
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set {
                if (value <= 0)
                    _pageSize = DefualtPageSize;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;


            }
        }
    }
}
