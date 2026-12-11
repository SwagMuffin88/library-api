using System.Runtime.InteropServices;
using library_api.ApplicationServices;
using library_api.Core.Dto;

namespace BackendTest.service;

public class ReaderServiceTest : TestBase
{
    /*
     * Contains tests for cases X7 and X11.
     */
    
    // X7
    [Fact]
    public async Task Should_SaveNewReader_WithValidData()
    {
        var dto = new CreateReaderDto
        (
            "Jane Doe",
            "janedoe@mail.com"
        );

        var result = await Svc<IReaderService>().AddAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.FullName, result.FullName);
        Assert.Equal(dto.Email, result.Email);
    }
    
    // X11
    [Theory]
    [InlineData("kati.kask@example.test", true)]
    [InlineData("tundmatu.lugeja@mail.ee", false)]
    public async Task Should_FindReaderByEmail_WhenEmailExists(string email, bool shouldFind)
    {
        var result = await Svc<IReaderService>().GetByEmailAsync(email);

        if (shouldFind)
        {
            Assert.NotNull(result);
            Assert.Equal(result.Email, email);
        }
        else Assert.Null(result);
    }
    
}