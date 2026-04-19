using E_Commerce.ServicesAbstraction;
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


    public class RedisCacheAttribute(int _timespqn = 5) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var service = context.HttpContext.RequestServices.GetRequiredService<ICascheServices>();
            var key = CreateKey(context.HttpContext);
            var result =await service.GetCascheAysnc(key);
            if (result is not null)
            {
                context.Result= new ContentResult { Content=result,StatusCode=StatusCodes.Status200OK,ContentType="application/json"};
                return;
            }
            var b = await next.Invoke();
            if (b.Result is  OkObjectResult result1)
            {
               await service.SetCascheAsync(key, result1, TimeSpan.FromMinutes(_timespqn));
            }


        }

        private string CreateKey(HttpContext http)
        {
            StringBuilder sb = new StringBuilder();
            var Path = http.Request.Path;
            sb.Append(Path);
            foreach (var item in http.Request.Query.OrderBy(p => p.Key))
            {
                sb.Append($"|{item.Key}-{item.Value}");
            }
            return sb.ToString();
        }
    }
}


