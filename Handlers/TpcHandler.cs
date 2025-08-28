using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    public class TpcHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public TpcHandler(PlayerService playerService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player == null)
            {
                await _wppConnectService.SendMessage(message.From, "You have not started your journey yet. Use `,start-journey` to begin.");
                return;
            }

            if (player.Party.Count <= 1)
            {
                await _wppConnectService.SendMessage(message.From, "You can't store your last Pokémon!");
                return;
            }

            if (args.Length < 1)
            {
                await _wppConnectService.SendMessage(message.From, "Please provide the party position of the Pokémon to store. Usage: `,tpc [pos]`");
                return;
            }

            if (!int.TryParse(args[0], out int pos))
            {
                await _wppConnectService.SendMessage(message.From, "Invalid position. Please use a number. Usage: `,tpc [pos]`");
                return;
            }

            pos--; // Adjust to 0-based index

            if (pos < 0 || pos >= player.Party.Count)
            {
                await _wppConnectService.SendMessage(message.From, "Invalid party position. Check your party with the `,p` command.");
                return;
            }

            var pokemonToStore = player.Party[pos];
            player.Party.RemoveAt(pos);
            player.Pc.Add(pokemonToStore);

            _playerService.UpdatePlayer(player);

            await _wppConnectService.SendMessage(message.From, $"Stored {pokemonToStore.Name} in your PC.");
        }
    }
}
