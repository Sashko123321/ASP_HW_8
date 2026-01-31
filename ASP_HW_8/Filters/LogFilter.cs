using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP_HW_8.Filters;

public class LogFilter : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILogger<LogFilter>>();

        var stopwatch = Stopwatch.StartNew();

        logger.LogInformation(
            $"[LOG] {context.HttpContext.Request.Method} {context.HttpContext.Request.Path} started");

        var result = await next();

        stopwatch.Stop();

        logger.LogInformation(
            $"[LOG] Finished in {stopwatch.ElapsedMilliseconds} ms, Status: {context.HttpContext.Response.StatusCode}");
    }
}