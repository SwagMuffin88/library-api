namespace library_api.Core.Dto;

public record CreateLoanDto(Guid BookId, Guid ReaderId);

public record LoanDto(
    Guid Id,
    Guid BookId,
    string BookTitle,
    Guid ReaderId,
    string ReaderName,
    DateTime LoanDate,
    DateTime? ReturnDate,
    bool IsActive
);