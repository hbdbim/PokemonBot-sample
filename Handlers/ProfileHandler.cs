using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(30)]
    public class ProfileHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public ProfileHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            var profileBuilder = new StringBuilder();
            profileBuilder.AppendLine($"*Profile for {player.Name}*");
            profileBuilder.AppendLine($"*Rank:* {player.Rank}");
            profileBuilder.AppendLine($"*Money:* ${player.Money}");
            profileBuilder.AppendLine();
            profileBuilder.AppendLine("*Party:*");

            if (player.Party.Any())
            {
                foreach (var pokemon in player.Party)
                {
                    profileBuilder.AppendLine($"- {pokemon.Name} (Lvl {pokemon.Level})");
                }
            }
            else
            {
                profileBuilder.AppendLine("Your party is empty.");
            }

            await _wppConnectService.SendMessage(message.From, profileBuilder.ToString());
        }
    }
}
