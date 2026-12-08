using library_api.ApplicationServices;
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

    protected TestBase()
    {
        var services = new ServiceCollection();

        SetUpServices(services);
        ServiceProvider = services.BuildServiceProvider();

        DbContext = ServiceProvider.GetRequiredService<LibraryDbContext>();
        DbContext.Database.EnsureCreated();
        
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
}