using System.Collections.Immutable;
using library_api.ApplicationServices;
using library_api.Core.Dto;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;

namespace BackendTest.service;

public class BookServiceTest : TestBase
{
    /*
     * Contains tests for cases X1, X2, X3, X5, X8.
     */
    
    // X1
    [Fact]
    public async Task Should_CreateNewAvailableBook_WithValidData()
    {
        var dto = new CreateBookDto(
            "Clean Code: A Handbook of Agile Software Craftsmanship",
            "Uncle Bob",
            2008
            );

        var result = await Svc<IBookService>().AddAsync(dto);
        
        Assert.NotNull(result);
        Assert.Equal("Clean Code: A Handbook of Agile Software Craftsmanship", result.Title);
        Assert.Equal("Uncle Bob", result.Author);
    }
    
    // X2
    [Fact]
    public async Task Should_GetBookByPublicationDate_WithValidData()
    {
         var testYear = 2020;
         
         var result = await Svc<IBookService>().GetByYearAsync(testYear);
         
         Assert.NotNull(result);
         Assert.Equal(2,  result.Count);
         Assert.Contains(result, book => book.Id == BookA.Id);
         Assert.Contains(result, book => book.Id == BookC.Id);
         Assert.DoesNotContain(result, book => book.Id == BookB.Id);
    }
    
    // X3
    [Theory]
    [InlineData("Andmebaaside alused", true)]
    [InlineData("Oliver Twisti seiklused", false)]
    public async Task Should_GetBookByTitle_WithExistingTitle(string title, bool shouldFind)
    {
        var result = await Svc<IBookService>().GetByTitleAsync(title);
        
        if (shouldFind)
        {
            Assert.NotNull(result);
            Assert.Equal(title, result.Title);
        }
        else Assert.Null(result);
    }
    
    //X5
    [Fact]
    public async Task Should_SaveBookTitle_WhenUpdated()
    {
        var testTitle = "Andmebaaside alused 2";
        var updateDto = new UpdateBookTitleDto(testTitle);
        
        var result = await Svc<IBookService>().UpdateTitleAsync(BookA.Id, updateDto);
    }
    
    // X8
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task ShouldNot_DeleteBook_WhenLoanIsActive(bool deleteAvailableBook, bool expectedDeleted)
    {
        var targetBookId = deleteAvailableBook ? BookA.Id : BookB.Id;
        
        var deleted =  await Svc<IBookService>().DeleteAsync(targetBookId);

        Assert.Equal(expectedDeleted, deleted);
        
        DbContext.ChangeTracker.Clear();
        var bookInDb = await DbContext.books.FirstOrDefaultAsync(b => b.Id == targetBookId);

        if (expectedDeleted) Assert.Null(bookInDb);
        else Assert.NotNull(bookInDb);
    }
}