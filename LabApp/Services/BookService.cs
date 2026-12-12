using LabApp.Data;
using LabApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LabApp.Services;

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public interface IBookService
{
    Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null, string? sort = "title", string? dir = "asc");
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<IReadOnlyList<Book>> GetByYearAsync(int year);
    Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);
    Task<Book> AddAsync(Book book);
    Task<bool> UpdateAsync(Book book);
    Task<bool> DeleteAsync(int id);
}

public class BookService : IBookService
{
    private readonly AppDbContext _db;
    public BookService(AppDbContext db) => _db = db;

    public async Task<PagedResult<Book>> GetPageAsync(int page, int pageSize, string? search = null, string? sort = "title", string? dir = "asc")
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Book> q = _db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(b => b.Title.Contains(search) || b.Isbn.Contains(search));

        bool isDesc = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase);
        q = (sort?.ToLower(), isDesc) switch
        {
            ("price", false) => q.OrderBy(b => (double)b.Price),
            ("price", true)  => q.OrderByDescending(b => (double)b.Price),
            ("date", false)  => q.OrderBy(b => b.PublicationDate),
            ("date", true)   => q.OrderByDescending(b => b.PublicationDate),
            (_, true)        => q.OrderByDescending(b => b.Title),
            _                => q.OrderBy(b => b.Title)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<Book>(items, page, pageSize, total);
    }

    public async Task<Book?> GetByIdAsync(int id) =>
        await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Book?> GetByIsbnAsync(string isbn) =>
        await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Isbn.Replace("-", "") == isbn);

    public async Task<IReadOnlyList<Book>> GetByYearAsync(int year) =>
        await _db.Books.AsNoTracking()
            .Where(b => b.PublicationDate != null && b.PublicationDate.Value.Year == year)
            .ToListAsync();

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null) =>
        await _db.Books.AnyAsync(b => b.Isbn == isbn && (!excludeId.HasValue || b.Id != excludeId.Value));

    public async Task<Book> AddAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing == null) return false;

        existing.Title = book.Title;
        existing.Isbn = book.Isbn;
        existing.PublicationDate = book.PublicationDate;
        existing.NumPages = book.NumPages;
        existing.Price = book.Price;
        existing.Author = book.Author;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Books.FindAsync(id);
        if (existing == null) return false;

        _db.Books.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}