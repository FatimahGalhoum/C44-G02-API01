using E_Commerce.Services_Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInMinutes;

        public RedisCacheAttribute(int durationInMinutes = 5)
        {
            _durationInMinutes = durationInMinutes;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Get Cache Service from DI Container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            //Create cache key based on the request path and query parameters
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            //check if cashed data exist
            var cacheValue = await cacheService.GetAsync(cacheKey);

            //if exists, return cached data and skip the executing of the endpoint
            if(cacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            //if not exists, execute the endpoint and store the data in cache if 200 OK response
            var ExecutedContext = await next.Invoke();

            if(ExecutedContext.Result is OkObjectResult result)
            {
                await cacheService.SetAsync(cacheKey, result.Value!, TimeSpan.FromMinutes(_durationInMinutes));
            }
        }


        private string CreateCacheKey(HttpRequest request)
        {
            StringBuilder keyBuilder = new StringBuilder();
            keyBuilder.Append(request.Path);//api/Products
            foreach (var item in request.Query.OrderBy(r => r.Key))
                keyBuilder.Append($"|{item.Key}-{item.Value}");//api/Products|typeid-1|productid-10

            return keyBuilder.ToString();
        }
    }
}
