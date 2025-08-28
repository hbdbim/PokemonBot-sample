using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    public class TprHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public TprHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            if (player.Party.Count >= 6)
            {
                await _wppConnectService.SendMessage(message.From, "Your party is full. Store a Pokémon first with the `,tpc` command.");
                return;
            }

            if (args.Length < 1)
            {
                await _wppConnectService.SendMessage(message.From, "Please provide the PC position of the Pokémon to retrieve. Usage: `,tpr [pos]`");
                return;
            }

            if (!int.TryParse(args[0], out int pos))
            {
                await _wppConnectService.SendMessage(message.From, "Invalid position. Please use a number. Usage: `,tpr [pos]`");
                return;
            }

            pos--; // Adjust to 0-based index

            if (pos < 0 || pos >= player.Pc.Count)
            {
                await _wppConnectService.SendMessage(message.From, "Invalid PC position. Check your PC with the `,pc` command.");
                return;
            }

            var pokemonToRetrieve = player.Pc[pos];
            player.Pc.RemoveAt(pos);
            player.Party.Add(pokemonToRetrieve);

            _playerService.UpdatePlayer(player);

            await _wppConnectService.SendMessage(message.From, $"Retrieved {pokemonToRetrieve.Name} from your PC.");
        }
    }
}
