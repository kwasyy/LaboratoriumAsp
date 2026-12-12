using LabApp.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace LabApp.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly RequestStats _stats;
    public DashboardController(RequestStats stats) => _stats = stats;

    public IActionResult Index()
    {
        var topPaths = _stats.PathCounts
            .OrderByDescending(kv => kv.Value)
            .Take(5)
            .ToList();
        ViewBag.TotalRequests = _stats.Total;
        return View(topPaths);
    }
}