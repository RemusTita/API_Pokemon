using FrontEnd.Models;
using System.Text.Json;

namespace FrontEnd.Data;

public class PokemonClient
{
    private readonly HttpClient _client;

    public PokemonClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<PokemonModel> GetPokemon(string id)
    {

        var response = await _client.GetAsync($"https://localhost:44388/api/pokemon/{id}");
        var content = await response.Content.ReadAsStringAsync();

        JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        return JsonSerializer.Deserialize<PokemonModel>(content, options);
    }
}
