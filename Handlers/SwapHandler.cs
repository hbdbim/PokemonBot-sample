using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    public class SwapHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public SwapHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            if (args.Length < 2)
            {
                await _wppConnectService.SendMessage(message.From, "Please provide the two party positions you want to swap. Usage: `,swap [pos1] [pos2]`");
                return;
            }

            if (!int.TryParse(args[0], out int pos1) || !int.TryParse(args[1], out int pos2))
            {
                await _wppConnectService.SendMessage(message.From, "Invalid positions. Please use numbers. Usage: `,swap [pos1] [pos2]`");
                return;
            }

            pos1--; // Adjust to 0-based index
            pos2--; // Adjust to 0-based index

            if (pos1 < 0 || pos1 >= player.Party.Count || pos2 < 0 || pos2 >= player.Party.Count)
            {
                await _wppConnectService.SendMessage(message.From, "Invalid party position. Check your party with the `,p` command.");
                return;
            }

            var temp = player.Party[pos1];
            player.Party[pos1] = player.Party[pos2];
            player.Party[pos2] = temp;

            _playerService.UpdatePlayer(player);

            await _wppConnectService.SendMessage(message.From, $"Swapped {player.Party[pos2].Name} and {player.Party[pos1].Name} in your party.");
        }
    }
}
