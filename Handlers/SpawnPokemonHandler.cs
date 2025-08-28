using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(60)]
    public class SpawnPokemonHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly PokemonService _pokemonService;
        private readonly BattleService _battleService;
        private readonly WppConnectService _wppConnectService;
        private readonly ImageService _imageService;

        public SpawnPokemonHandler(PlayerService playerService, PokemonService pokemonService, BattleService battleService, WppConnectService wppConnectService, ImageService imageService)
        {
            _playerService = playerService;
            _pokemonService = pokemonService;
            _battleService = battleService;
            _wppConnectService = wppConnectService;
            _imageService = imageService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player == null)
            {
                await _wppConnectService.SendMessage(message.From, "You have not started your journey yet. Use `,start-journey` to begin.");
                return;
            }

            if (_battleService.GetBattle(player.PhoneNumber) != null)
            {
                await _wppConnectService.SendMessage(message.From, "You are already in a battle!");
                return;
            }

            if (player.Money < 2050)
            {
                await _wppConnectService.SendMessage(message.From, "You do not have enough money to search for a Pokémon. You need at least $2,050.");
                return;
            }

            player.Money -= 2050;
            _playerService.UpdatePlayer(player);

            // For now, spawn a random pokemon. Will add mod/owner logic later.
            var random = new Random();
            var pokemonId = random.Next(1, 898); // Total number of pokemon in PokeAPI
            var wildPokemon = await _pokemonService.GetPokemonInfo(pokemonId.ToString());

            if (wildPokemon == null)
            {
                await _wppConnectService.SendMessage(message.From, "A wild Pokémon couldn't be found. Please try again.");
                return;
            }

            wildPokemon.Level = random.Next(20, 31);

            var battle = _battleService.StartPveBattle(player, wildPokemon);

            if (battle == null)
            {
                await _wppConnectService.SendMessage(message.From, "Could not start the battle. Make sure you have at least one conscious Pokémon in your party.");
                return;
            }

            await _wppConnectService.SendMessage(message.From, $"A wild Level {wildPokemon.Level} {wildPokemon.Name} appeared!");

            var imagePath = await _imageService.CreateBattleImage(battle.PlayerPokemon, wildPokemon);
            if (imagePath != null)
            {
                await _wppConnectService.SendFile(message.From, $"What will {battle.PlayerPokemon.Name} do?", imagePath);
                System.IO.File.Delete(imagePath); // Clean up the temp file
            }
            else
            {
                // Fallback to old method if image creation fails
                await _wppConnectService.SendPokemon(message.From, wildPokemon, $"What will {battle.PlayerPokemon.Name} do?");
            }
        }
    }
}
