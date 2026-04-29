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


    public class RedisCacheAttribute(int data =5) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var Service = context.HttpContext.RequestServices.GetRequiredService<ICascheServices>();
            var Key = CreateKey(context.HttpContext);
            var value =await Service.GetCascheAysnc(Key);
            if (value is not null)
            {
                context.Result = new ContentResult { Content= value,StatusCode=StatusCodes.Status200OK,ContentType= "aplecation/json" };
                return;
            }
            var result =await next.Invoke();
            if (result.Result is OkObjectResult ok)
            {
               await Service.SetCascheAsync(Key, ok.Value!, TimeSpan.FromHours(data));
            }

        }
        private string CreateKey (HttpContext context)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(context.Request.Path);
            foreach (var a in context.Request.Query.OrderBy(x => x.Key))
            {
                sb.Append($"{a.Key}-{a.Value}");
            }
            return sb.ToString();
        }
    }
}


