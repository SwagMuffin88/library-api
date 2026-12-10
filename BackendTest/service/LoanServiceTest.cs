using library_api.ApplicationServices;

namespace BackendTest.service;

public class LoanServiceTest : TestBase
{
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
}