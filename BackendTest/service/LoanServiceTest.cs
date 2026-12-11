using library_api.ApplicationServices;
using library_api.Core.Dto;
using Microsoft.EntityFrameworkCore;

namespace BackendTest.service;

public class LoanServiceTest : TestBase
{
    /*
     * Contains tests for cases X4, X6, X12.
     */
    
    // X4
    [Fact]
    public async Task Should_ActiveLoanedBooks_WithValidData()
    {
        var result = await Svc<ILoanService>().GetActiveAsync();

        Assert.NotNull(result);
        Assert.Null(result[0].ReturnDate);
    }
    
    // X6
    [Fact]
    public async Task Should_AddReturnDate_WhenBookIsReturned()
    {
        var activeLoanList = await Svc<ILoanService>().GetActiveAsync();
        var activeLoan = activeLoanList.FirstOrDefault();
        
        var result = await Svc<ILoanService>().ReturnAsync(activeLoan.Id);
        
        Assert.NotNull(result);
        Assert.NotNull(result.ReturnDate);
        Assert.False(result.IsActive);
        Assert.True(BookB.IsAvailable);
    }
    
    // X12
    [Fact]
    public async Task Should_CreateNewLoanValidBookAndReader_WithValidData()
    {
        var loanRequest = new CreateLoanDto(BookA.Id, ReaderA.Id);
        
        var createdLoan = await Svc<ILoanService>().CreateAsync(loanRequest);
        
        Assert.NotNull(createdLoan);
        Assert.Equal(BookA.Id, createdLoan.BookId);
        Assert.Equal(ReaderA.Id, createdLoan.ReaderId);
        
        DbContext.ChangeTracker.Clear();
        var loanInDb = await DbContext.loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .FirstOrDefaultAsync(l => l.Id == createdLoan.Id);
        
        Assert.NotNull(loanInDb);
        Assert.NotNull(loanInDb.Book);
        Assert.NotNull(loanInDb.Reader);
        Assert.Equal(BookA.Id, loanInDb.BookId);
        Assert.Equal(ReaderA.Id, loanInDb.ReaderId);
    }
}