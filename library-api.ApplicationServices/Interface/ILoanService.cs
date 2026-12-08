using library_api.Core.Dto;

namespace library_api.ApplicationServices;

public interface ILoanService
{
    Task<LoanDto?> CreateAsync(CreateLoanDto dto);
    Task<LoanDto?> GetByIdAsync(Guid id);
    Task<List<LoanDto>> GetActiveAsync();
    Task<List<LoanDto>> GetByReaderAsync(Guid readerId);
    Task<LoanDto?> ReturnAsync(Guid id);
}