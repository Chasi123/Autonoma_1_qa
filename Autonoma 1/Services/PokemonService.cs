using Autonoma_1.Models;
using Newtonsoft.Json;

namespace Autonoma_1.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            var response = await _httpClient.GetStringAsync("https://pokeapi.co/api/v2/pokemon?limit=20");
            var data = JsonConvert.DeserializeObject<PokemonResponse>(response);
            return data?.Results ?? new List<Pokemon>();
        }
        public async Task<Pokemon> GetPokemonAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{id}");
            var pokemon = JsonConvert.DeserializeObject<Pokemon>(response);
            return pokemon ?? new Pokemon();
        }
    }
}