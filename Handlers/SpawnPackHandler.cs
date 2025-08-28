using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(60)]
    public class SpawnPackHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly CardService _cardService;
        private readonly WppConnectService _wppConnectService;

        public SpawnPackHandler(PlayerService playerService, CardService cardService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _cardService = cardService;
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

            long packCost = 10000;
            if (player.Money < packCost)
            {
                await _wppConnectService.SendMessage(message.From, $"You do not have enough money to buy a pack. You need at least ${packCost}.");
                return;
            }

            player.Money -= packCost;

            var pack = new List<Card>();
            var packMessage = new StringBuilder();
            packMessage.AppendLine("*You opened a pack and found:*");

            for (int i = 0; i < 5; i++)
            {
                var card = await _cardService.GetRandomCard();
                if (card != null)
                {
                    pack.Add(card);
                    packMessage.AppendLine($"- {card.Name}");
                }
            }

            player.Collection.AddRange(pack);
            _playerService.UpdatePlayer(player);

            packMessage.AppendLine("\nThese cards have been added to your collection.");
            await _wppConnectService.SendMessage(player.PhoneNumber, packMessage.ToString());
        }
    }
}
