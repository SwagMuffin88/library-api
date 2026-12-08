using library_api.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace library_api.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }
    
    public DbSet<Book> books { get; set; }
    public DbSet<Reader> readers { get; set; }
    public DbSet<Loan> loans { get; set; }
}