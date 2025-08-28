using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(5)]
    public class LearnHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly PokemonService _pokemonService;
        private readonly WppConnectService _wppConnectService;

        public LearnHandler(PlayerService playerService, PokemonService pokemonService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _pokemonService = pokemonService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player == null || !player.IsLearningMove)
            {
                await _wppConnectService.SendMessage(message.From, "You are not currently learning a move.");
                return;
            }

            var pokemon = player.Party.FirstOrDefault(p => p.Name == player.PokemonLearningMoveName);
            if (pokemon == null)
            {
                // This should not happen, but as a safeguard:
                player.IsLearningMove = false;
                _playerService.UpdatePlayer(player);
                await _wppConnectService.SendMessage(message.From, "An error occurred. Resetting move learning status.");
                return;
            }

            if (args.Length > 0 && args[0] == "--cancel")
            {
                player.IsLearningMove = false;
                _playerService.UpdatePlayer(player);
                await _wppConnectService.SendMessage(message.From, $"{pokemon.Name} did not learn {player.PendingMoveToLearn}.");
                return;
            }

            if (args.Length > 0 && int.TryParse(args[0], out int moveIndex) && moveIndex >= 1 && moveIndex <= 4)
            {
                var newMove = await _pokemonService.GetMoveInfo(player.PendingMoveToLearn); // Need to create this method
                if (newMove == null)
                {
                    await _wppConnectService.SendMessage(message.From, "An error occurred while fetching move data.");
                    return;
                }

                var oldMove = pokemon.Moves[moveIndex - 1];
                pokemon.Moves[moveIndex - 1] = newMove;

                player.IsLearningMove = false;
                _playerService.UpdatePlayer(player);

                await _wppConnectService.SendMessage(message.From, $"{pokemon.Name} forgot {oldMove.Name} and learned {newMove.Name}!");
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, "Invalid command. Please specify a move number from 1 to 4 to replace, or use `--cancel`.");
            }
        }
    }
}
