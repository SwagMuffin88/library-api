using library_api.Core.Domain;
using library_api.Core.Dto;
using library_api.Data;
using Microsoft.EntityFrameworkCore;

namespace library_api.ApplicationServices;

public class ReaderService : IReaderService
{
    private readonly LibraryDbContext  _context;
    
    public ReaderService(LibraryDbContext context) => _context = context;
    
    public async Task<ReaderDto> AddAsync(CreateReaderDto dto)
    {
        var reader = new Reader
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
        };
        
        _context.readers.Add(reader);
        await _context.SaveChangesAsync();
        
        return new ReaderDto(reader.Id, reader.FullName, reader.Email);
    }

    public async Task<ReaderDto?> GetByEmailAsync(string email)
    {
        var reader = await _context.readers.FirstOrDefaultAsync(r => r.Email == email);
        
        return reader is null ? null : new ReaderDto(reader.Id, reader.FullName, reader.Email);
    }
}