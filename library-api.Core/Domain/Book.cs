namespace library_api.Core.Domain;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public string Author { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}