using PokemonExplorer.API.Services;
using PokemonExplorer.Tests.Mocks;

namespace PokemonExplorer.Tests;

public class PokeMonClientTests
{

    [Fact]
    public async Task GetPokeMonListAsync_ReturnsExpectedData()
    {
        //arrange
        var mockResponse = MockPokemonData.GetSampleListResponse();

        var httpClient = MockHttpClient.CreateMockHttpClient(mockResponse);

        var client = new PokeMonClient(httpClient);
        
        //act
        var result = await client.GetPokeMonListAsync(2, 0);

        //assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Results.Count);
    }
}