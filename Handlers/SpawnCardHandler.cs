using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(20)]
    public class SpawnCardHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly CardService _cardService;
        private readonly WppConnectService _wppConnectService;

        public SpawnCardHandler(PlayerService playerService, CardService cardService, WppConnectService wppConnectService)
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

            if (player.Money < 2050)
            {
                await _wppConnectService.SendMessage(message.From, "You do not have enough money to search for a card. You need at least $2,050.");
                return;
            }

            player.Money -= 2050;

            var card = await _cardService.GetRandomCard();
            if (card == null)
            {
                await _wppConnectService.SendMessage(message.From, "Could not find a random card. Please try again.");
                return;
            }

            player.Collection.Add(card);
            _playerService.UpdatePlayer(player);

            var caption = new StringBuilder();
            caption.AppendLine($"*You spawned: {card.Name}*");
            caption.AppendLine($"Type: {card.Type}");
            if (card.Atk > 0) caption.AppendLine($"ATK: {card.Atk} / DEF: {card.Def}");
            caption.AppendLine("This card has been added to your collection. Use `,coll` to see it.");

            await _wppConnectService.SendFileUrl(message.From, caption.ToString(), $"{card.Id}.jpg", card.ImageUrl);
        }
    }
}
