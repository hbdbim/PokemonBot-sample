using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class BagHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public BagHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            var bagBuilder = new StringBuilder();
            bagBuilder.AppendLine($"*{player.Name}'s Bag*");

            if (player.Bag.Any())
            {
                var itemGroups = player.Bag.GroupBy(i => i.Name)
                                           .Select(g => new { Name = g.Key, Count = g.Count(), Description = g.First().Description });

                foreach (var itemGroup in itemGroups)
                {
                    bagBuilder.AppendLine($"{itemGroup.Name} x{itemGroup.Count}");
                    bagBuilder.AppendLine($"   - {itemGroup.Description}");
                }
            }
            else
            {
                bagBuilder.AppendLine("Your bag is empty.");
            }

            await _wppConnectService.SendMessage(player.PhoneNumber, bagBuilder.ToString());
        }
    }
}
