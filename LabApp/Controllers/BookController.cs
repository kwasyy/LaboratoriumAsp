using LabApp.Filters;
using LabApp.Models;
using LabApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabApp.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[MeasureTime]
[SecondOrderFilter(Order = -1)]
public class BookController : Controller
{
    private readonly IBookService _books;
    public BookController(IBookService books) => _books = books;

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null, string? sort = "title", string? dir = "asc")
    {
        ViewBag.Search = search;
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;
        var result = await _books.GetPageAsync(page, pageSize, search, sort, dir);
        return View(result);
    }

    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    public async Task<IActionResult> ByYear(int year)
    {
        var list = await _books.GetByYearAsync(year);
        return View("Index", new PagedResult<Book>(list, 1, Math.Max(1, list.Count), list.Count));
    }

    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);
        if (book == null) return NotFound();
        return RedirectToAction(nameof(Details), new { id = book.Id });
    }

    public async Task<IActionResult> Archive(int year, int month) => await ByYear(year);

    [HttpGet]
    public IActionResult Create() => View(new BookFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (await _books.IsbnExistsAsync(vm.Isbn))
            ModelState.AddModelError(nameof(vm.Isbn), "Książka o podanym numerze ISBN już istnieje.");

        if (!ModelState.IsValid) return View(vm);

        await _books.AddAsync(new Book
        {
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

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null) return NotFound();

        return View(new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, BookFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _books.IsbnExistsAsync(vm.Isbn, excludeId: id))
            ModelState.AddModelError(nameof(vm.Isbn), "Inna książka posiada już ten numer ISBN.");

        if (!ModelState.IsValid) return View(vm);

        var updated = await _books.UpdateAsync(new Book
        {
            Id = vm.Id,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author
        });

        if (!updated) return NotFound();

        TempData["Success"] = $"Zaktualizowano książkę „{vm.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _books.DeleteAsync(id);
        TempData["Success"] = "Książka została usunięta.";
        return RedirectToAction(nameof(Index));
    }
}