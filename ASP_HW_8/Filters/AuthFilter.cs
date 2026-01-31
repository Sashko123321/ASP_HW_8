
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP_HW_8.Filters;

public class AuthFilter : Attribute, IActionFilter
{
    private const string ApiKeyHeader = "X-API-KEY";
    private const string ValidApiKey = "SECRET123";

    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeader, out var apiKey)
            || apiKey != ValidApiKey)
        {
            context.Result = new ContentResult
            {
                StatusCode = 401,
                Content = "Unauthorized. Invalid API Key."
            };
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {

    }
}
