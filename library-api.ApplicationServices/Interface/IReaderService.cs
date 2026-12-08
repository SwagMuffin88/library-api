using library_api.Core.Dto;

namespace library_api.ApplicationServices;

public interface IReaderService
{
    Task<ReaderDto> AddAsync(CreateReaderDto dto);
    Task<ReaderDto?> GetByEmailAsync(string email);
}