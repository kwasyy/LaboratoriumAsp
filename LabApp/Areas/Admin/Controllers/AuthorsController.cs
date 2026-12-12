using LabApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace LabApp.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthorsController : Controller
{
    public IActionResult Index() => View(AuthorStoreMemory.Authors);

    [HttpPost]
    public IActionResult Create(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            int nextId = AuthorStoreMemory.Authors.Any() ? AuthorStoreMemory.Authors.Max(a => a.Id) + 1 : 1;
            AuthorStoreMemory.Authors.Add(new AuthorItem { Id = nextId, Name = name.Trim() });
        }
        return RedirectToAction(nameof(Index));
    }
}