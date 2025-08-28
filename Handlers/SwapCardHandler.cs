using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(5)]
    public class SwapCardHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public SwapCardHandler(PlayerService playerService, WppConnectService wppConnectService)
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

            if (args.Length < 2)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Usage: `,swapcard [coll_pos] [deck_pos]` (to move a card from collection to an existing deck slot) or `,swapcard [coll_pos]` (to add a card to the end of your deck).");
                return;
            }

            if (!int.TryParse(args[0], out int collPos))
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "Invalid collection position.");
                return;
            }
            collPos--; // To 0-based index

            if (collPos < 0 || collPos >= player.Collection.Count)
            {
                await _wppConnectService.SendMessage(player.PhoneNumber, "That card does not exist in your collection.");
                return;
            }

            var cardToMove = player.Collection[collPos];

            if (args.Length > 1 && int.TryParse(args[1], out int deckPos))
            {
                // Replace a card in the deck
                deckPos--; // To 0-based index
                if (deckPos < 0 || deckPos >= player.Deck.Count)
                {
                    await _wppConnectService.SendMessage(player.PhoneNumber, "That deck slot does not exist.");
                    return;
                }
                var cardToReplace = player.Deck[deckPos];
                player.Deck[deckPos] = cardToMove;
                player.Collection.RemoveAt(collPos);
                player.Collection.Add(cardToReplace);
                await _wppConnectService.SendMessage(player.PhoneNumber, $"Moved {cardToMove.Name} to your deck, replacing {cardToReplace.Name}.");
            }
            else
            {
                // Add card to the end of the deck
                if (player.Deck.Count >= 12)
                {
                    await _wppConnectService.SendMessage(player.PhoneNumber, "Your deck is full (12 cards max). Replace a card instead.");
                    return;
                }
                player.Deck.Add(cardToMove);
                player.Collection.RemoveAt(collPos);
                await _wppConnectService.SendMessage(player.PhoneNumber, $"Added {cardToMove.Name} to your deck.");
            }

            _playerService.UpdatePlayer(player);
        }
    }
}
