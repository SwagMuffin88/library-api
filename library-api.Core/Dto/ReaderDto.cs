namespace library_api.Core.Dto;

public record CreateReaderDto(string FullName, string Email);
public record ReaderDto(Guid Id, string FullName, string Email);