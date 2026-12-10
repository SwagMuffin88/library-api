using System.Collections.Immutable;
using library_api.ApplicationServices;
using library_api.Core.Dto;
using Org.BouncyCastle.Asn1;

namespace BackendTest.service;

public class BookServiceTest : TestBase
{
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
    [Fact]
    public async Task Should_GetBookByTitle_WithExistingTitle()
    {
        var testTitle = "Andmebaaside alused";
        
        var result = await Svc<IBookService>().GetByTitleAsync(testTitle);
        
        Assert.NotNull(result);
        Assert.Equal(testTitle, result.Title);
    }
    
    //X5
    [Fact]
    public async Task Should_SaveBookTitle_WhenUpdated()
    {
        var testTitle = "Andmebaaside alused 2";
        var updateDto = new UpdateBookTitleDto(testTitle);
        
        var result = await Svc<IBookService>().UpdateTitleAsync(BookA.Id, updateDto);
    }
}