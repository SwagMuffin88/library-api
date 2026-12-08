using library_api.ApplicationServices;
using library_api.Core.Dto;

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
}