
using Microsoft.Extensions.Configuration;

using static System.Net.WebRequestMethods;

namespace E_Commerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {
        private readonly IConfiguration _cinfiguration;

        public ProductPictureUrlResolver(IConfiguration cinfiguration)
        {
            _cinfiguration = cinfiguration;
        }

        string IValueResolver<Product, ProductDTO, string>.Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
            // step01 check if image url is null or empty
            if (string.IsNullOrEmpty(source.PictureUrl))

                return string.Empty;

            // step02  return the full url by combining base url with picture url
            if (source.PictureUrl.StartsWith("http"))

                return source.PictureUrl;
            var BaseUrl = _cinfiguration.GetSection("URLs")["BaseURL"];
            if (string.IsNullOrEmpty(BaseUrl)) return string.Empty;
            var picUrl = $"{BaseUrl}{source.PictureUrl}";
            return picUrl;

        }
    }
}
