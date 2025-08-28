using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    public class WalletHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public WalletHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            await _wppConnectService.SendMessage(message.From, $"*Wallet for {player.Name}*\n\n" +
                                                               $"You have ${player.Money}.");
        }
    }
}
