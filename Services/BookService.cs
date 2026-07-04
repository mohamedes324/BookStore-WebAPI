using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.Interfaces;
using BookStoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResultDto<BookResponseDto>> GetBooksAsync(BookQueryDto query)
    {
        var q = _db.Books.AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(b => EF.Functions.Like(b.Title, $"%{query.Search}%"));

        if (query.CategoryId.HasValue)
            q = q.Where(b => b.CategoryId == query.CategoryId.Value);

        if (query.AuthorId.HasValue)
            q = q.Where(b => b.AuthorId == query.AuthorId.Value);

        if (query.MinPrice.HasValue)
            q = q.Where(b => b.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            q = q.Where(b => b.Price <= query.MaxPrice.Value);

        var totalCount = await q.CountAsync();

        var items = await q
            .OrderBy(b => b.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(b => ToDto(b))
            .ToListAsync();

        return new PagedResultDto<BookResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<BookResponseDto?> GetBookByIdAsync(int id)
    {
        var book = await _db.Books.AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        return book == null ? null : ToDto(book);
    }

    public async Task<BookResponseDto> CreateBookAsync(BookCreateDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            AuthorId = dto.AuthorId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        await _db.Entry(book).Reference(b => b.Category).LoadAsync();
        await _db.Entry(book).Reference(b => b.Author).LoadAsync();

        return ToDto(book);
    }

    public async Task<BookResponseDto?> UpdateBookAsync(int id, BookUpdateDto dto)
    {
        var book = await _db.Books
            .Include(b => b.Category)
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return null;

        book.Title = dto.Title;
        book.Description = dto.Description;
        book.Price = dto.Price;
        book.CategoryId = dto.CategoryId;
        book.AuthorId = dto.AuthorId;

        await _db.SaveChangesAsync();

        await _db.Entry(book).Reference(b => b.Category).LoadAsync();
        await _db.Entry(book).Reference(b => b.Author).LoadAsync();

        return ToDto(book);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return false;

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return true;
    }

    private static BookResponseDto ToDto(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Description = b.Description,
        Price = b.Price,
        CategoryName = b.Category?.Name ?? string.Empty,
        AuthorName = b.Author?.Name ?? string.Empty
    };
}
