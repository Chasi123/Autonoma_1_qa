namespace Autonoma_1.Models
{
    public class PokemonResponse
    {
        public List<Pokemon> Results { get; set; }
    }

    public class Pokemon
    {
        public string Name { get; set; }
        public string Url { get; set; }

        // Propiedad mágica para sacar el ID de la URL: "https://pokeapi.co/api/v2/pokemon/1/" -> "1"
        public string Id => Url.TrimEnd('/').Split('/').Last();

        // Usamos el ID para traer la imagen de alta calidad
        public string Image => $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{Id}.png";
    }
}