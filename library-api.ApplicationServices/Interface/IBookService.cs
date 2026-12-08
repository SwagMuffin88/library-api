using library_api.Core.Dto;

namespace library_api.ApplicationServices;

public interface IBookService
{
    Task<BookDto> AddAsync(CreateBookDto dto);
    Task<List<BookDto>> GetByYearAsync(int publicationYear);
    Task<BookDto?> GetByTitleAsync(string title);
    Task<List<BookDto>> GetByAuthorAsync(string author);
    Task<BookDto?> UpdateTitleAsync(Guid id, UpdateBookTitleDto dto);
    Task<bool> DeleteAsync(Guid id);
}