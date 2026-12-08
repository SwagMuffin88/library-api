namespace library_api.Core.Dto;

public record CreateBookDto(string Title, string Author, int PublicationYear);
public record UpdateBookTitleDto(string Title);
public record BookDto(Guid Id, string Title, string Author, int PublicationYear, bool IsAvailable);