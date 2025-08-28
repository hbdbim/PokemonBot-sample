using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class AdminHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;
        private readonly CardService _cardService;

        public AdminHandler(PlayerService playerService, WppConnectService wppConnectService, CardService cardService)
        {
            _playerService = playerService;
            _wppConnectService = wppConnectService;
            _cardService = cardService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var adminPlayer = _playerService.GetPlayer(message.From);
            if (adminPlayer == null || adminPlayer.Role < UserRole.Mod)
            {
                await _wppConnectService.SendMessage(message.From, "You do not have permission to use this command.");
                return;
            }

            if (args.Length < 1)
            {
                await _wppConnectService.SendMessage(message.From, "Admin command requires a sub-command.");
                return;
            }

            var command = args[0].ToLower();

            // Handle commands that don't require a target player
            if (command == "gg")
            {
                if (adminPlayer.Role < UserRole.Owner)
                {
                    await _wppConnectService.SendMessage(message.From, "Only Owners can use this command.");
                    return;
                }
                if (args.Length < 2 || !long.TryParse(args[1], out long amount))
                {
                    await _wppConnectService.SendMessage(message.From, "Usage: `,admin gg [amount]`");
                    return;
                }
                if (amount > 1000000000000)
                {
                    await _wppConnectService.SendMessage(message.From, "Amount cannot exceed 1 trillion.");
                    return;
                }
                adminPlayer.Money += amount;
                _playerService.UpdatePlayer(adminPlayer);
                await _wppConnectService.SendMessage(message.From, $"Added {amount:N0} to your wallet. Your new balance is {adminPlayer.Money:N0}.");
                return;
            }

            // Handle commands that DO require a target player
            if (args.Length < 2)
            {
                await _wppConnectService.SendMessage(message.From, $"The command `{command}` requires a target player. e.g., `,admin {command} [player_name]`");
                return;
            }

            var targetName = args[1];
            var targetPlayer = _playerService.GetPlayerByName(targetName);

            if (targetPlayer == null)
            {
                await _wppConnectService.SendMessage(message.From, $"Player '{targetName}' not found.");
                return;
            }

            // The creator can never be the target of an admin command
            if (targetPlayer.PhoneNumber.Contains("26771256815"))
            {
                await _wppConnectService.SendMessage(message.From, "This player cannot be targeted by admin commands.");
                return;
            }

            switch (command)
            {
                case "addsudo":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can make new Mods."); return; }
                    targetPlayer.Role = UserRole.Mod;
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been promoted to Mod.");
                    await _wppConnectService.SendMessage(targetPlayer.PhoneNumber, "You have been promoted to Mod!");
                    break;

                case "delsudo":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can demote Mods."); return; }
                    if (targetPlayer.Role == UserRole.Mod)
                    {
                        targetPlayer.Role = UserRole.User;
                        _playerService.UpdatePlayer(targetPlayer);
                        await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been demoted to User.");
                        await _wppConnectService.SendMessage(targetPlayer.PhoneNumber, "You have been demoted to User.");
                    } else { await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} is not a Mod."); }
                    break;

                case "promsudo":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can make new Owners."); return; }
                    targetPlayer.Role = UserRole.Owner;
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been promoted to Owner.");
                    await _wppConnectService.SendMessage(targetPlayer.PhoneNumber, "You have been promoted to Owner!");
                    break;

                case "demprom":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can demote other Owners."); return; }
                    if (targetPlayer.Role == UserRole.Owner)
                    {
                        targetPlayer.Role = UserRole.Mod;
                        _playerService.UpdatePlayer(targetPlayer);
                        await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been demoted to Mod.");
                        await _wppConnectService.SendMessage(targetPlayer.PhoneNumber, "You have been demoted to Mod.");
                    } else { await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} is not an Owner."); }
                    break;

                case "ban":
                    if (targetPlayer.Role >= adminPlayer.Role) { await _wppConnectService.SendMessage(message.From, "You cannot ban a player with the same or higher rank."); return; }
                    targetPlayer.IsBanned = true;
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been banned.");
                    break;

                case "unban":
                    targetPlayer.IsBanned = false;
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been unbanned.");
                    break;

                case "rank-up":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can change ranks."); return; }
                    if (args.Length < 3) { await _wppConnectService.SendMessage(message.From, "Usage: `,admin rank-up [name] [rank]`"); return; }
                    var newRank = args[2];
                    targetPlayer.Rank = newRank;
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name}'s rank has been set to {newRank}.");
                    break;

                case "reset":
                    if (adminPlayer.Role < UserRole.Owner) { await _wppConnectService.SendMessage(message.From, "Only Owners can reset players."); return; }
                    var originalRole = targetPlayer.Role;
                    _playerService.DeletePlayer(targetPlayer.PhoneNumber);
                    var newPlayer = _playerService.CreatePlayer(targetPlayer.Name, targetPlayer.PhoneNumber);
                    newPlayer.Role = originalRole;
                    _playerService.UpdatePlayer(newPlayer);
                    await _wppConnectService.SendMessage(message.From, $"{targetPlayer.Name} has been reset.");
                    break;

                case "spawncard":
                    if (args.Length < 3) { await _wppConnectService.SendMessage(message.From, "Usage: `,admin spawncard [player_name] [card_name_or_tier]`"); return; }

                    var identifier = string.Join(" ", args.Skip(2));
                    Card card = null;

                    // Check if the identifier is a tier first
                    if (identifier.Length <= 2 && (char.IsDigit(identifier[0]) || identifier.ToUpper() == "S"))
                    {
                        card = await _cardService.GetRandomCardByTier(identifier);
                    }
                    else
                    {
                        card = await _cardService.GetCardInfo(identifier);
                    }

                    if (card == null) { await _wppConnectService.SendMessage(message.From, $"Card or tier '{identifier}' not found."); return; }

                    targetPlayer.Collection.Add(card);
                    _playerService.UpdatePlayer(targetPlayer);
                    await _wppConnectService.SendMessage(message.From, $"Gave {card.Name} to {targetPlayer.Name}.");
                    break;

                default:
                    await _wppConnectService.SendMessage(message.From, $"Unknown admin command: {command}");
                    break;
            }
        }
    }
}
