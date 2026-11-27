using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace ECommerce.API.Attributes;

public class RedisCasheAttribute : ActionFilterAttribute
{
    private readonly int durationSecond;

    public RedisCasheAttribute(int durationSecond )
    {
        this.durationSecond = durationSecond;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var casheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

        var cacheKey = CreateCacheKey(context.HttpContext.Request);

        var data = await casheService.GetDateAsync(cacheKey);

        if (!string.IsNullOrEmpty(data))
        {
            context.Result = new ContentResult()
            {
                Content = data,
                ContentType = "application/json",
                StatusCode = StatusCodes.Status200OK

            };
            return;
        }

        var executedCondext = await next.Invoke();

        if (executedCondext.Result is OkObjectResult {Value : not null } ok)
        {
            await casheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(durationSecond));
        }
       
    }


    private static string CreateCacheKey(HttpRequest request)
    {
        var Key = new StringBuilder();
        Key.Append(request.Path);

        if (request.Query.Any())
        {
            Key.Append("?");

            foreach (var (k,v) in request.Query.OrderBy(x=>x.Key))
            {
                Key.Append(k).Append("=").Append(v).Append("&");


            }
        }
        return Key.ToString();

    }
}
