using Microsoft.AspNetCore.Mvc;
using PokemonExplorer.API.Models;
using PokemonExplorer.API.Services;

namespace PokemonExplorer.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class PokemonController : ControllerBase
{
    private readonly IPokeMonClient _pokeMonClient;

    public PokemonController(IPokeMonClient pokeMonClient)
    {
        _pokeMonClient = pokeMonClient;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PokemonResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<PokemonResponse>>> GetAllPokeMons([FromQuery] int limit = 20, [FromQuery] int offset = 0)
    {
        if (limit <= 0 || offset < 0)
            return BadRequest("Limit must be greater than 0 and offset cannot be negative.");

        try
        {
            var result = await _pokeMonClient.GetPokeMonListAsync(limit, offset);
            return Ok(result.Results);
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, $"PokeAPI returned no data: {ex.Message}");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Unexpected error: {ex.Message}");
        }
    }

}