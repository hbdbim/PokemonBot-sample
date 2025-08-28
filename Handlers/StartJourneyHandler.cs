using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(3600)] // 1 hour cooldown
    public class StartJourneyHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly PokemonService _pokemonService;
        private readonly WppConnectService _wppConnectService;

        public StartJourneyHandler(PlayerService playerService, PokemonService pokemonService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _pokemonService = pokemonService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player != null)
            {
                await _wppConnectService.SendMessage(message.From, $"{message.SenderName}, you have already started your journey!");
                return;
            }

            if (args.Length == 0)
            {
                var response = "Welcome, new trainer! To start your journey, choose one of these starter Pokémon:\n\n" +
                               "Bulbasaur 🌱\n" +
                               "Charmander 🔥\n" +
                               "Squirtle 💧\n\n" +
                               "Use the command `,start-journey [pokemon-name]` to make your choice.";
                await _wppConnectService.SendMessage(message.From, response);
                return;
            }

            var starterChoice = args[0].ToLower();
            if (starterChoice != "bulbasaur" && starterChoice != "charmander" && starterChoice != "squirtle")
            {
                await _wppConnectService.SendMessage(message.From, "That's not a valid starter choice. Please choose Bulbasaur, Charmander, or Squirtle.");
                return;
            }

            var newPlayer = _playerService.CreatePlayer(message.SenderName, message.From);
            var starterPokemon = await _pokemonService.GetPokemonInfo(starterChoice);

            if (starterPokemon != null)
            {
                starterPokemon.Level = 5;
                var resultMessage = _playerService.AddPokemonToPlayer(newPlayer, starterPokemon);

                await _wppConnectService.SendMessage(message.From, $"Congratulations, {newPlayer.Name}! You have chosen {starterPokemon.Name} as your partner. Your Pokémon journey has begun!");
                await _wppConnectService.SendMessage(message.From, resultMessage);
                await _wppConnectService.SendPokemon(message.From, starterPokemon, $"Level {starterPokemon.Level} {starterPokemon.Name}");
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, "An error occurred while creating your starter Pokémon. Please try again.");
            }
        }
    }
}
