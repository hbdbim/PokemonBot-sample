using Newtonsoft.Json;
using PokemonBot_sample.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PokemonBot_sample.Services
{
    public class PlayerService
    {
        private const string PlayerDataFile = "players.json";
        private List<Player> _players;

        public PlayerService()
        {
            LoadPlayerData();
        }

        private void LoadPlayerData()
        {
            if (File.Exists(PlayerDataFile))
            {
                var json = File.ReadAllText(PlayerDataFile);
                _players = JsonConvert.DeserializeObject<List<Player>>(json) ?? new List<Player>();
            }
            else
            {
                _players = new List<Player>();
            }
        }

        private void SavePlayerData()
        {
            var json = JsonConvert.SerializeObject(_players, Formatting.Indented);
            File.WriteAllText(PlayerDataFile, json);
        }

        public Player GetPlayer(string phoneNumber)
        {
            return _players.FirstOrDefault(p => p.PhoneNumber == phoneNumber);
        }

        public Player GetPlayerByName(string name)
        {
            return _players.FirstOrDefault(p => p.Name.Equals(name, System.StringComparison.InvariantCultureIgnoreCase));
        }

        public Player CreatePlayer(string name, string phoneNumber)
        {
            if (GetPlayer(phoneNumber) != null)
            {
                return null; // Player already exists
            }

            var role = UserRole.User;
            // The creator is a permanent owner and mod
            if (phoneNumber.Contains("26771256815"))
            {
                role = UserRole.Owner;
            }

            long startingMoney = 5000000;
            if (role == UserRole.Owner || role == UserRole.Mod)
            {
                startingMoney = 9000000;
            }

            var player = new Player
            {
                Name = name,
                PhoneNumber = phoneNumber,
                Role = role,
                Rank = "Citizen",
                Money = startingMoney,
                Party = new List<Pokemon>(),
                Pc = new List<Pokemon>(),
                Bag = new List<Item>()
            };

            _players.Add(player);
            SavePlayerData();
            return player;
        }

        public void UpdatePlayer(Player player)
        {
            var existingPlayer = GetPlayer(player.PhoneNumber);
            if (existingPlayer != null)
            {
                _players.Remove(existingPlayer);
                _players.Add(player);
                SavePlayerData();
            }
        }

        public void DeletePlayer(string phoneNumber)
        {
            var player = GetPlayer(phoneNumber);
            if (player != null)
            {
                _players.Remove(player);
                SavePlayerData();
            }
        }

        public string AddPokemonToPlayer(Player player, Pokemon pokemon)
        {
            if (player.Party.Count < 6)
            {
                player.Party.Add(pokemon);
                UpdatePlayer(player);
                return $"{pokemon.Name} has been added to your party.";
            }
            else
            {
                player.Pc.Add(pokemon);
                UpdatePlayer(player);
                return $"{pokemon.Name} has been sent to your PC because your party is full.";
            }
        }
    }
}
