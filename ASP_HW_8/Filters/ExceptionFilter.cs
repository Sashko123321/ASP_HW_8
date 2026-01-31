using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ASP_HW_8.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        Console.WriteLine($"[EXCEPTION] {context.Exception}");

        context.Result = new ObjectResult(context.Exception.Message)
        {
            StatusCode = 400
        };

        context.ExceptionHandled = true;
    }
}