using E_Commerce.ServicesAbstraction.CacheServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
         private readonly int _durationInMin;
        public RedisCacheAttribute(int DurationInMin = 5)
        {
                        _durationInMin = DurationInMin;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Implement caching logic here,
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
            // create a BaseCacheKey based on the request path and query .
            var CacheKey = CreateCacheKey(context.HttpContext.Request);
            // e.g., check if the response is in Redis cache and return it if available.
             var chacheValue = await  CacheService.GetAysnc(CacheKey);
                if (chacheValue != null)
            {
                context.Result = new ContentResult()
                {
                    Content = chacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            // If not in cache, proceed with the action execution and store the result in Redis cache for future requests.
          var ExecutedContext = await  next.Invoke();
            if (ExecutedContext.Result is OkObjectResult  result && result.Value != null)
            {
                await CacheService.SetAsync(CacheKey, result.Value, TimeSpan.FromMinutes(_durationInMin));
            }
                // Example pseudo-code:
             
        }
        #region Helper Method to Create A Cache Key 
        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder Key = new StringBuilder();
            Key.Append($"{request.Path}");
            foreach (var item in request.Query.OrderBy(x=>x.Key))
                Key.Append($"| {item.Key} - {item.Value}");
           return Key.ToString();
        }
        #endregion

    }
}
 