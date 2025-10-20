using PokemonExplorer.API.Models;

namespace PokemonExplorer.API.Services;

public class PokeMonClient : IPokeMonClient
{

    private readonly HttpClient _httpClient;

    public PokeMonClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<PokemonResponse> GetPokeMonListAsync(int limit, int offset)
    {
        var url = $"pokemon?limit={limit}&offset={offset}";
        var response = await _httpClient.GetFromJsonAsync<PokemonResponse>(url);
        if (response is null)
        {
            throw new InvalidOperationException("No data returned from PokeAPI.");
        }
        return response;
    }

}