using PokemonExplorer.API.Models;
using PokemonExplorer.API.Services;
using PokemonExplorer.Tests.Mocks;
using System.Net;

namespace PokemonExplorer.Tests;

public class PokeMonClientTests
{

    [Fact]
    public async Task GetPokeMonListAsync_ReturnsExpectedData()
    {
        //arrange
        var mockResponse = MockPokemonData.GetSampleListResponse();

        var httpClient = MockHttpClient.CreateMockHttpClient(HttpStatusCode.OK, mockResponse);

        var client = new PokeMonClient(httpClient);

        //act
        var result = await client.GetPokeMonListAsync(2, 0);

        //assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Results.Count);
    }


    [Fact]
    public async Task GetPokeMonListAsync_ReturnsEmptyList_WhenNoResults()
    {
        var mockResponse = new PokemonResponse
        {
            Count = 0,
            Results = new List<Pokemon>()
        };

        var httpClient = MockHttpClient.CreateMockHttpClient(HttpStatusCode.OK, mockResponse);
        var client = new PokeMonClient(httpClient);

        var result = await client.GetPokeMonListAsync(20, 0);

        Assert.NotNull(result);
        Assert.Empty(result.Results);
    }

    [Fact]
    public async Task GetPokeMonListAsync_ThrowsHttpRequestException_WhenApiReturns404()
    {
        var httpClient = MockHttpClient.CreateMockHttpClient(HttpStatusCode.NotFound);
        var client = new PokeMonClient(httpClient);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetPokeMonListAsync(20, 0));
    }
}