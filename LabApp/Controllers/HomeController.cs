using Microsoft.AspNetCore.Mvc.ActionConstraints;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;

namespace LabApp.Controllers;

public class HomeController : Controller
{
    private readonly IActionDescriptorCollectionProvider _provider;

    public HomeController(IActionDescriptorCollectionProvider provider)
    {
        _provider = provider;
    }

    public IActionResult Index() => View();
    public IActionResult Privacy() => View();

    public IActionResult Docs(string? path) =>
        Content($"Przechwycona ścieżka: {path ?? "(brak)"}");

    public IActionResult Routes()
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Adres / Wzorzec | Kontroler.Akcja | Metoda HTTP |");
        sb.AppendLine("|---|---|---|");

        foreach (var ad in _provider.ActionDescriptors.Items)
        {
            var pattern = ad.AttributeRouteInfo?.Template ?? "(konwencjonalna)";
            var name = ad.DisplayName?.Split(' ')[0] ?? ad.DisplayName;
            var methods = ad.ActionConstraints?.OfType<HttpMethodActionConstraint>()
                .FirstOrDefault()?.HttpMethods;
            var httpMethod = methods != null ? string.Join(", ", methods) : "ANY";

            sb.AppendLine($"| `{pattern}` | `{name}` | {httpMethod} |");
        }

        return Content(sb.ToString(), "text/plain; charset=utf-8");
    }

    public IActionResult Boom() => throw new InvalidOperationException("Celowy wyjątek");

    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.StatusCode = code;
        return View();
    }
}