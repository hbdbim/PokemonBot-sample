using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    public class PcHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public PcHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            var pcBuilder = new StringBuilder();
            pcBuilder.AppendLine($"*Your PC*");

            if (player.Pc.Any())
            {
                for (int i = 0; i < player.Pc.Count; i++)
                {
                    var pokemon = player.Pc[i];
                    pcBuilder.AppendLine($"{i + 1}. {pokemon.Name} (Lvl {pokemon.Level})");
                }
            }
            else
            {
                pcBuilder.AppendLine("Your PC is empty.");
            }

            await _wppConnectService.SendMessage(message.From, pcBuilder.ToString());
        }
    }
}
