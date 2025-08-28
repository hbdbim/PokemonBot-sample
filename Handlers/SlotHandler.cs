using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(15)]
    public class SlotHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public SlotHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            if (args.Length < 1 || !long.TryParse(args[0], out long bet) || bet <= 0)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Please place a valid bet. Usage: `,slot [amount]`");
                return;
            }

            if (player.Money - bet < 10000)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "You can't bet that much! Your balance cannot drop below $10,000.");
                return;
            }

            player.Money -= bet;

            var reels = new[] { "🍒", "🍋", "🔔", "💰" };
            var random = new Random();
            var result = new[] { reels[random.Next(reels.Length)], reels[random.Next(reels.Length)], reels[random.Next(reels.Length)] };

            var slotResult = $"[ {string.Join(" | ", result)} ]";
            long winnings = 0;

            if (result[0] == "💰" && result[1] == "💰" && result[2] == "💰")
            {
                winnings = bet * 100;
            }
            else if (result.All(r => r == result[0]))
            {
                winnings = bet * 10;
            }
            else if (result[0] == result[1] || result[1] == result[2])
            {
                winnings = bet * 2;
            }

            var resultMessage = new StringBuilder();
            resultMessage.AppendLine(slotResult);

            if (winnings > 0)
            {
                player.Money += winnings;
                resultMessage.AppendLine($"\nCongratulations! You won ${winnings:N0}!");
            }
            else
            {
                resultMessage.AppendLine("\nBetter luck next time!");
            }

            resultMessage.AppendLine($"Your new balance is ${player.Money:N0}.");
            _playerService.UpdatePlayer(player);
            await _wppConnectService.SendMessage(player.PhoneNumber, resultMessage.ToString());
        }
    }
}
