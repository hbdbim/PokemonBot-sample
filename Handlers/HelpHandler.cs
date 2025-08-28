using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System;
using System.Text;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(20)]
    public class HelpHandler : ICommandHandler
    {
        private readonly WppConnectService _wppConnectService;
        private readonly string[] _imageUrls = new[]
        {
            "https://i.pinimg.com/originals/b3/3b/09/b33b0998cf974828735a8e6e3b6345a2.jpg", // Naruto
            "https://i.pinimg.com/originals/9e/7c/4f/9e7c4f6f2e1a3b4f6e4d2bfa4081c74c.jpg", // Ichigo
            "https://i.pinimg.com/originals/b9/e2/b8/b9e2b860243a4199f923b9d031945f87.jpg", // Sasuke
            "https://i.pinimg.com/originals/c7/a2/33/c7a2336e18975971430b8a4f8d48a1e5.jpg", // Rukia
            "https://i.pinimg.com/originals/9c/ac/32/9cac32a2e585f6549202534571836f3c.jpg", // Kakashi
            "https://i.pinimg.com/originals/1b/b4/0f/1bb40f3b55a80f0c058c6a6f1d2a1b9c.jpg"  // Byakuya
        };

        public HelpHandler(WppConnectService wppConnectService)
        {
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var random = new Random();
            var imageUrl = _imageUrls[random.Next(_imageUrls.Length)];

            var helpText = new StringBuilder();
            helpText.AppendLine("*Uchiha-Madara Bot*");
            helpText.AppendLine("Prefix: ,");
            helpText.AppendLine("--------------------");
            helpText.AppendLine("*General Commands*");
            helpText.AppendLine("`,start-journey [name]` - Begin your adventure.");
            helpText.AppendLine("`,p` or `,profile` - View your profile.");
            helpText.AppendLine("`,wallet` or `,bal` - Check your money.");
            helpText.AppendLine("`,pc` - View your stored Pokémon.");
            helpText.AppendLine("`,swap [pos1] [pos2]` - Swap Pokémon in your party.");
            helpText.AppendLine("`,tpc [pos]` - Store a Pokémon from party to PC.");
            helpText.AppendLine("`,tpr [pos]` - Retrieve a Pokémon from PC.");
            helpText.AppendLine("`,spawnpokemon` - Find a wild Pokémon to battle.");
            helpText.AppendLine("`,b fight [1-4]` - Attack in a battle.");
            helpText.AppendLine("`,b catch` or `,b c` - Catch a wild Pokémon.");
            helpText.AppendLine("`,b run` - Run from a battle.");
            helpText.AppendLine("`,b switch [pos]` - Switch Pokémon in a battle.");
            helpText.AppendLine("`,challenge [name]` or `,ch [name]` - Challenge a player.");
            helpText.AppendLine("`,ch --a` or `,ch --r` - Accept/reject a challenge.");
            helpText.AppendLine("`,learn --[1-4]` or `,learn --cancel` - Learn a new move.");
            helpText.AppendLine("`,mart` - View the shop.");
            helpText.AppendLine("`,mart buy [id] [amt]` - Buy items.");
            helpText.AppendLine("`,bag` - View your items.");
            helpText.AppendLine("`,slot [amount]` - Play the slot machine.");
            helpText.AppendLine("`,help` or `,menu` - Show this menu.");

            await _wppConnectService.SendFileUrl(message.From, helpText.ToString(), "menu.jpg", imageUrl);
        }
    }
}
