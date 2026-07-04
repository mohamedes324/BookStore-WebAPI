using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.Interfaces;
using BookStoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Services;

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _db;

    public AuthorService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<AuthorResponseDto>> GetAllAsync()
    {
        return await _db.Authors.AsNoTracking()
            .Select(a => new AuthorResponseDto { Id = a.Id, Name = a.Name })
            .ToListAsync();
    }

    public async Task<AuthorResponseDto?> GetByIdAsync(int id)
    {
        var a = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return a == null ? null : new AuthorResponseDto { Id = a.Id, Name = a.Name };
    }

    public async Task<AuthorResponseDto> CreateAsync(AuthorCreateDto dto)
    {
        var author = new Author { Name = dto.Name };
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();
        return new AuthorResponseDto { Id = author.Id, Name = author.Name };
    }

    public async Task<AuthorResponseDto?> UpdateAsync(int id, AuthorCreateDto dto)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return null;

        author.Name = dto.Name;
        await _db.SaveChangesAsync();
        return new AuthorResponseDto { Id = author.Id, Name = author.Name };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return false;

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();
        return true;
    }
}
