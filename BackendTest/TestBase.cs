using library_api.ApplicationServices;
using library_api.Core.Domain;
using library_api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using TARge25BackendTest.macros;

namespace BackendTest;

public abstract class TestBase : IDisposable
{
    protected IServiceProvider ServiceProvider { get; private set; }
    protected LibraryDbContext DbContext { get; private set; }
    
    protected Book BookA { get; private set; } = null!;
    protected Book BookB { get; private set; } = null!;
    protected Book BookC { get; private set; } = null!;
    protected Reader ReaderA { get; private set; } = null!;
    protected Loan ActiveLoan { get; private set; } = null!;

    protected TestBase()
    {
        var services = new ServiceCollection();

        SetUpServices(services);
        ServiceProvider = services.BuildServiceProvider();

        DbContext = ServiceProvider.GetRequiredService<LibraryDbContext>();
        DbContext.Database.EnsureCreated();

        SeedTestData();

    }

    private void SetUpServices(ServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IReaderService, ReaderService>();
        services.AddScoped<ILoanService,  LoanService>();

        services.AddDbContext<LibraryDbContext>(options =>
        {
            options.UseInMemoryDatabase(Guid.NewGuid().ToString());
            options.ConfigureWarnings(builder => builder.Ignore(
                InMemoryEventId.TransactionIgnoredWarning));
        });
        
        RegisterMacros(services);
    }
    
    protected T Svc<T>()
    {
        return ServiceProvider.GetRequiredService<T>();
    }

    public void Dispose()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Dispose();
        
        if (ServiceProvider is IDisposable disposableProvider)
        {
            disposableProvider.Dispose();
        }
    }
    
    private void RegisterMacros(ServiceCollection services)
    {
        var macroBaseType = typeof(IMacros);

        var macros = macroBaseType.Assembly.GetTypes()
            .Where(t => macroBaseType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var macro in macros)
        {
            services.AddSingleton(macro);
        }
    }
    
    protected void SeedTestData()
    {
        BookA = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Tarkvara testimine",
            Author = "Mari Tamm",
            PublicationYear = 2020,
            IsAvailable = true
        };

        BookB = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Andmebaaside alused",
            Author = "Jaan Kask",
            PublicationYear = 2010,
            IsAvailable = false
        };

        BookC = new Book
        {
            Id = Guid.NewGuid(),
            Title = "Veebirakendused",
            Author = "Liis Saar",
            PublicationYear = 2020,
            IsAvailable = true
        };

        ReaderA = new Reader
        {
            Id = Guid.NewGuid(),
            FullName = "Kati Kask",
            Email = "kati.kask@example.test"
        };

        ActiveLoan = new Loan
        {
            Id = Guid.NewGuid(),
            BookId = BookB.Id,
            Book = BookB,
            ReaderId = ReaderA.Id,
            Reader = ReaderA,
            LoanDate = DateTime.UtcNow.AddDays(-3),
            ReturnDate = null
        };

        DbContext.books.AddRange(BookA, BookB, BookC);
        DbContext.readers.Add(ReaderA);
        DbContext.loans.Add(ActiveLoan);
        DbContext.SaveChanges();
    }
    
}