using library_api.Core.Domain;
using library_api.Core.Dto;
using library_api.Data;
using Microsoft.EntityFrameworkCore;

namespace library_api.ApplicationServices;

public class BookService : IBookService
{
    private readonly LibraryDbContext _context;

    public BookService(LibraryDbContext context) => _context = context;
    
    public async Task<BookDto> AddAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Author = dto.Author,
            PublicationYear = dto.PublicationYear,
            IsAvailable = true
        };

        _context.books.Add(book);
        await _context.SaveChangesAsync();

        return MapToDto(book);
    }

    public async Task<List<BookDto>> GetByYearAsync(int publicationYear)
    {
        return await _context.books
            .Where(b => b.PublicationYear == publicationYear)
            .Select(b => MapToDto(b))
            .ToListAsync();
    }

    public async Task<BookDto?> GetByTitleAsync(string title)
    {
        var book = await _context.books.FirstOrDefaultAsync(b => b.Title == title);
        return book is null ? null : MapToDto(book);
    }

    public async Task<List<BookDto>> GetByAuthorAsync(string author)
    {
        return await _context.books
            .Where(b => b.Author == author)
            .Select(b => MapToDto(b))
            .ToListAsync();
    }

    public async Task<BookDto?> UpdateTitleAsync(Guid id, UpdateBookTitleDto dto)
    {
        var book = await _context.books.FindAsync(id);
        if (book is null) return null;

        book.Title = dto.Title;
        
        await _context.SaveChangesAsync();
        return MapToDto(book);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var book = await _context.books
            .Include(b => b.Loans)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        if (book is null) return false;

        if (book.Loans.Any(l => l.ReturnDate == null))
            return false;
        
        _context.books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
    
    private static BookDto MapToDto(Book book)
        => new(book.Id, book.Title, book.Author, book.PublicationYear, book.IsAvailable);
}