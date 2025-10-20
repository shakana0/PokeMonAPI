using PokemonExplorer.API.Models;

namespace PokemonExplorer.Tests.Mocks;

public static class MockPokemonData
{
    public static PokemonResponse GetSampleListResponse()
    {
        return new PokemonResponse
        {
            Count = 2,
            Results = new List<Pokemon>
            {
                new() { Name = "bulbasaur", Url = "https://pokeapi.co/api/v2/pokemon/1/" },
                new() { Name = "ivysaur", Url = "https://pokeapi.co/api/v2/pokemon/2/" }
            }
        };
    }
}
