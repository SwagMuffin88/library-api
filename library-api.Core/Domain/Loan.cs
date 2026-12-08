namespace library_api.Core.Domain;

public class Loan
{
    public Guid Id { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int ReaderId { get; set; }
    public Reader Reader { get; set; } = null!;

    public DateTime LoanDate { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDate { get; set; }
}