using library_api.Core.Domain;
using library_api.Core.Dto;
using library_api.Data;
using Microsoft.EntityFrameworkCore;

namespace library_api.ApplicationServices;

public class LoanService : ILoanService
{
    private readonly LibraryDbContext _context;

    public LoanService(LibraryDbContext context) => _context = context;

    public async Task<LoanDto?> CreateAsync(CreateLoanDto dto)
    {
        var book = await _context.books.FindAsync(dto.BookId);
        var reader = await _context.readers.FindAsync(dto.ReaderId);

        if (book is null || reader is null)
            return null;

        book.IsAvailable = false;

        var loan = new Loan
        {
            Id = Guid.NewGuid(),
            BookId = book.Id,
            Book = book,
            ReaderId = reader.Id,
            Reader = reader,
            LoanDate = DateTime.UtcNow,
            ReturnDate = null
        };

        _context.loans.Add(loan);
        await _context.SaveChangesAsync();

        return MapToDto(loan);
    }

    public async Task<LoanDto?> GetByIdAsync(Guid id)
    {
        var loan = await _context.loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .FirstOrDefaultAsync(l => l.Id == id);

        return loan is null ? null : MapToDto(loan);
    }

    public async Task<List<LoanDto>> GetActiveAsync()
    {
        return await _context.loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .Where(l => l.ReturnDate == null)
            .Select(l => MapToDto(l))
            .ToListAsync();
    }

    public async Task<List<LoanDto>> GetByReaderAsync(Guid readerId)
    {
        return await _context.loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .Where(l => l.ReaderId == readerId)
            .Select(l => MapToDto(l))
            .ToListAsync();
    }

    public async Task<LoanDto?> ReturnAsync(Guid id)
    {
        var loan = await _context.loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan is null || loan.ReturnDate is not null)
            return null;
        
        loan.ReturnDate = DateTime.UtcNow;
        loan.Book.IsAvailable = true;
        
        await _context.SaveChangesAsync();
        return MapToDto(loan);
    }

    private static LoanDto MapToDto(Loan loan)
    {
        return new LoanDto(
            loan.Id,
            loan.BookId,
            loan.Book?.Title ?? string.Empty,
            loan.ReaderId,
            loan.Reader?.FullName ?? string.Empty,
            loan.LoanDate,
            loan.ReturnDate,
            loan.ReturnDate is null
        );
    }
}