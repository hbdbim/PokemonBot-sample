using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(10)]
    public class AutoSpawnHandler : ICommandHandler
    {
        private readonly GroupSettingsService _groupSettingsService;
        private readonly WppConnectService _wppConnectService;

        public AutoSpawnHandler(GroupSettingsService groupSettingsService, WppConnectService wppConnectService)
        {
            _groupSettingsService = groupSettingsService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            if (!message.From.EndsWith("@g.us"))
            {
                await _wppConnectService.SendMessage(message.From, "This command can only be used in groups.");
                return;
            }

            // TODO: Add permission check for group admin/mod/owner

            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "Usage: `,autospawn [on|off]`");
                return;
            }

            var setting = args[0].ToLower();
            if (setting == "on")
            {
                _groupSettingsService.SetAutoSpawn(message.From, true);
                await _wppConnectService.SendMessage(message.From, "✅ Automatic Pokémon spawning has been enabled for this group.");
            }
            else if (setting == "off")
            {
                _groupSettingsService.SetAutoSpawn(message.From, false);
                await _wppConnectService.SendMessage(message.From, "❌ Automatic Pokémon spawning has been disabled for this group.");
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, "Invalid setting. Use `on` or `off`.");
            }
        }
    }
}
