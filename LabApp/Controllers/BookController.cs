using Microsoft.AspNetCore.Mvc;
using LaboratoriumAsp.Models;
using LabApp.Filters;

namespace LabApp.Controllers;
[ServiceFilter(typeof(LogActionFilter))]
[MeasureTime]
[SecondOrderFilter(Order = -1)]
public class BookController : Controller
{
    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public IActionResult Create(BookFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        BookStoreMemory.Books.Add(new Book
        {
            Id = BookStoreMemory.Books.Max(b => b.Id) + 1,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        TempData["Success"] = $"Dodano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }
    public IActionResult ByYear(int year)
    {
        var filtered = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();
        return View("Index", filtered);
    }

    public IActionResult ByIsbn(string isbn)
    {
        var book = BookStoreMemory.Books
            .FirstOrDefault(b => b.Isbn.Replace("-", "") == isbn);
        if (book == null) return NotFound();
        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    [HttpGet("Book/Details/{id:int}")]
    public IActionResult Details(int id)
    {
        var book = BookStoreMemory.Books.FirstOrDefault(b => b.Id == id);
        if (book == null) return NotFound();
        return View(book);
    }

    public IActionResult Archive(int year, int month)
    {
        var filtered = BookStoreMemory.Books
            .Where(b => b.PublicationDate?.Year == year)
            .ToList();
        return View("Index", filtered);
    }
}
