using PokemonExplorer.API.Models;

namespace PokemonExplorer.API.Services;

public interface IPokeMonClient
{
    Task<PokemonResponse> GetPokeMonListAsync(int limit, int offset);
}