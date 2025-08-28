using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class CollectionHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public CollectionHandler(PlayerService playerService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player == null)
            {
                await _wppConnectService.SendMessage(message.From, "You must start your journey first with `,start-journey`.");
                return;
            }

            var collBuilder = new StringBuilder();
            collBuilder.AppendLine($"*{player.Name}'s Card Collection*");

            if (player.Collection.Any())
            {
                for (int i = 0; i < player.Collection.Count; i++)
                {
                    var card = player.Collection[i];
                    collBuilder.AppendLine($"{i + 1}. {card.Name} ({card.Type})");
                }
            }
            else
            {
                collBuilder.AppendLine("Your collection is empty.");
            }

            await _wppConnectService.SendMessage(player.PhoneNumber, collBuilder.ToString());
        }
    }
}
