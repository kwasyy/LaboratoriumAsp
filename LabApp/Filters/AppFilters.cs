using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace LabApp.Filters;

public class LogActionFilter : IActionFilter
{
    private readonly ILogger<LogActionFilter> _log;
    public LogActionFilter(ILogger<LogActionFilter> log) => _log = log;

    public void OnActionExecuting(ActionExecutingContext c) =>
        _log.LogInformation("START {Action}({Args})", c.ActionDescriptor.DisplayName,
            string.Join(", ", c.ActionArguments.Select(a => $"{a.Key}={a.Value}")));

    public void OnActionExecuted(ActionExecutedContext c) =>
        _log.LogInformation("KONIEC {Action}", c.ActionDescriptor.DisplayName);
}

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _log;
    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> log) => _log = log;

    public void OnException(ExceptionContext context)
    {
        _log.LogError(context.Exception, "Nieobsłużony wyjątek w {Path}", context.HttpContext.Request.Path);

        if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = 500,
                Title = "Wewnętrzny błąd serwera",
                Detail = context.Exception.Message
            }) { StatusCode = 500 };
        }
        else
        {
            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
            {
                ["StatusCode"] = 500,
                ["ErrorMessage"] = context.Exception.Message
            };
            context.Result = new ViewResult
            {
                ViewName = "~/Views/Home/HttpStatus.cshtml",
                ViewData = viewData,
                StatusCode = 500
            };
        }
        context.ExceptionHandled = true;
    }
}

public class MeasureTimeAttribute : ActionFilterAttribute
{
    private Stopwatch? _sw;
    public override void OnActionExecuting(ActionExecutingContext context) => _sw = Stopwatch.StartNew();

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        _sw?.Stop();
        context.HttpContext.Response.Headers["X-Action-Ms"] = _sw?.ElapsedMilliseconds.ToString() ?? "0";
    }
}

public class SecondOrderFilterAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context) =>
        Debug.WriteLine("--> SecondOrderFilter: OnActionExecuting");

    public override void OnActionExecuted(ActionExecutedContext context) =>
        Debug.WriteLine("<-- SecondOrderFilter: OnActionExecuted");
}