using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(30)]
    public class GroupManagementHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly WppConnectService _wppConnectService;

        public GroupManagementHandler(PlayerService playerService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player == null) return; // Must be a player to use these commands

            if (args.Length < 1)
            {
                await _wppConnectService.SendMessage(message.From, "Usage: `,group [join|leave]`");
                return;
            }

            var command = args[0].ToLower();

            if (command == "join")
            {
                if (player.Role < UserRole.Mod)
                {
                    await _wppConnectService.SendMessage(message.From, "You do not have permission to add the bot to groups.");
                    return;
                }
                if (args.Length < 2)
                {
                    await _wppConnectService.SendMessage(message.From, "Usage: `,group join [invite_link]`");
                    return;
                }
                var inviteLink = args[1];
                await _wppConnectService.JoinGroup(inviteLink);
                await _wppConnectService.SendMessage(message.From, "Attempting to join group...");
            }
            else if (command == "leave")
            {
                if (player.Role < UserRole.Owner)
                {
                    await _wppConnectService.SendMessage(message.From, "Only Owners can make the bot leave groups.");
                    return;
                }
                if (!message.From.EndsWith("@g.us"))
                {
                    await _wppConnectService.SendMessage(message.From, "This command can only be used inside the group you want the bot to leave.");
                    return;
                }
                await _wppConnectService.SendMessage(message.From, "Goodbye!");
                await _wppConnectService.LeaveGroup(message.From);
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, "Invalid command. Use `join` or `leave`.");
            }
        }
    }
}
