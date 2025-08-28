using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class PokedexHandler : ICommandHandler
    {
        private readonly PokemonService _pokemonService;
        private readonly WppConnectService _wppConnectService;

        public PokedexHandler(PokemonService pokemonService, WppConnectService wppConnectService)
        {
            _pokemonService = pokemonService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "Please provide a Pokemon name or number.");
                return;
            }

            var pokemonName = args[0];
            var pokemon = await _pokemonService.GetPokemonInfo(pokemonName);

            if (pokemon != null)
            {
                var caption = $"*Name:* {pokemon.Name.ToUpper()}\n" +
                              $"*HP:* {pokemon.Hp}\n" +
                              $"*Attack:* {pokemon.Attack}\n" +
                              $"*Defense:* {pokemon.Defense}\n" +
                              $"*Sp. Atk:* {pokemon.SpecialAttack}\n" +
                              $"*Sp. Def:* {pokemon.SpecialDefense}\n" +
                              $"*Speed:* {pokemon.Speed}";
                await _wppConnectService.SendPokemon(message.From, pokemon, caption);
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, $"Could not find a Pokemon with the name or number: {pokemonName}");
            }
        }
    }
}
