namespace PokemonExplorer.API.Models;

public class Pokemon
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    public int Id => ExtractIdFromUrl();

    private int ExtractIdFromUrl()
    {
        // Exempel: https://pokeapi.co/api/v2/pokemon/25/
        var segments = Url.TrimEnd('/').Split('/');
        return int.TryParse(segments.Last(), out var id) ? id : 0;
    }
}