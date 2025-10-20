using PokemonExplorer.API.Models;

namespace PokemonExplorer.API.Services;

interface IPokeMonClient
{
    Task<PokemonResponse> GetPokeMonListAsync(int limit, int offset);
}