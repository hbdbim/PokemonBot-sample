using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class DeckHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public DeckHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            var deckBuilder = new StringBuilder();
            deckBuilder.AppendLine($"*{player.Name}'s Deck ({player.Deck.Count}/12)*");

            if (player.Deck.Any())
            {
                for (int i = 0; i < player.Deck.Count; i++)
                {
                    var card = player.Deck[i];
                    deckBuilder.AppendLine($"{i + 1}. {card.Name} ({card.Type})");
                }
            }
            else
            {
                deckBuilder.AppendLine("Your deck is empty.");
            }

            await _wppConnectService.SendMessage(player.PhoneNumber, deckBuilder.ToString());
        }
    }
}
