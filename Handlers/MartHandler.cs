using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class MartHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly ItemService _itemService;
        private readonly WppConnectService _wppConnectService;

        public MartHandler(PlayerService playerService, ItemService itemService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _itemService = itemService;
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

            if (args.Length > 0 && args[0].ToLower() == "buy")
            {
                await HandleBuy(args.Skip(1).ToArray(), player);
            }
            else
            {
                await HandleShowMart(player);
            }
        }

        private async Task HandleShowMart(Player player)
        {
            var items = _itemService.GetItems();
            var martBuilder = new StringBuilder();
            martBuilder.AppendLine("*Welcome to the Poké Mart!*");
            martBuilder.AppendLine("To buy an item, use `,mart buy [item_number] [amount]`.");
            martBuilder.AppendLine();

            foreach (var item in items)
            {
                martBuilder.AppendLine($"{item.Id}. {item.Name} - ${item.Price}");
                martBuilder.AppendLine($"   - {item.Description}");
            }

            await _wppConnectService.SendMessage(player.PhoneNumber, martBuilder.ToString());
        }

        private async Task HandleBuy(string[] args, Player player)
        {
            if (args.Length < 1)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Usage: `,mart buy [item_number] [amount]`");
                return;
            }

            if (!int.TryParse(args[0], out int itemId))
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Invalid item number.");
                return;
            }

            int amount = 1;
            if (args.Length > 1 && !int.TryParse(args[1], out amount))
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Invalid amount.");
                return;
            }

            var itemToBuy = _itemService.GetItem(itemId);
            if (itemToBuy == null)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "That item does not exist.");
                return;
            }

            long totalCost = itemToBuy.Price * amount;
            if (player.Money < totalCost)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "You don't have enough money!");
                return;
            }

            player.Money -= totalCost;

            var existingItem = player.Bag.FirstOrDefault(i => i.Id == itemId);
            // The Item model doesn't have a quantity. For now, I'll just add multiple copies.
            // A better implementation would have an ItemInstance model with quantity.
            for (int i = 0; i < amount; i++)
            {
                player.Bag.Add(itemToBuy);
            }

            _playerService.UpdatePlayer(player);

            await _wppConnectService.SendMessage(player.PhoneNumber, $"You bought {amount}x {itemToBuy.Name} for ${totalCost}.");
        }
    }
}
