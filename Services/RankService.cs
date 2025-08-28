using PokemonBot_sample.Models;
using System.Collections.Generic;
using System.Linq;

namespace PokemonBot_sample.Services
{
    public class RankInfo
    {
        public string Name { get; set; }
        public long XpRequired { get; set; }
    }

    public class RankService
    {
        private readonly List<RankInfo> _ranks;

        public RankService()
        {
            _ranks = new List<RankInfo>
            {
                new RankInfo { Name = "Citizen", XpRequired = 0 },
                new RankInfo { Name = "Cleric", XpRequired = 1000 },
                new RankInfo { Name = "Mage", XpRequired = 5000 },
                new RankInfo { Name = "Noble", XpRequired = 15000 },
                new RankInfo { Name = "Noble II", XpRequired = 30000 },
                new RankInfo { Name = "Noble III", XpRequired = 50000 },
                new RankInfo { Name = "Elite", XpRequired = 80000 },
                new RankInfo { Name = "Elite II", XpRequired = 120000 },
                new RankInfo { Name = "Elite III", XpRequired = 170000 },
                new RankInfo { Name = "Ace", XpRequired = 230000 },
                new RankInfo { Name = "Ace II", XpRequired = 300000 },
                new RankInfo { Name = "Ace III", XpRequired = 400000 },
                new RankInfo { Name = "Knight", XpRequired = 550000 },
                new RankInfo { Name = "Knight II", XpRequired = 750000 },
                new RankInfo { Name = "Knight III", XpRequired = 1000000 },
                new RankInfo { Name = "Master", XpRequired = 1500000 },
                new RankInfo { Name = "Master II", XpRequired = 2500000 },
                new RankInfo { Name = "Master III", XpRequired = 5000000 },
                new RankInfo { Name = "Lord", XpRequired = 10000000 },
                new RankInfo { Name = "Lord II", XpRequired = 20000000 },
                new RankInfo { Name = "Lord III", XpRequired = 50000000 },
                new RankInfo { Name = "Aura farmer 🎊", XpRequired = 100000000 }
            };
        }

        public string GetRankForXp(long xp)
        {
            return _ranks.LastOrDefault(r => xp >= r.XpRequired)?.Name ?? "Citizen";
        }

        public string CheckForRankUp(Player player)
        {
            var newRank = GetRankForXp(player.PlayerExperience);
            if (newRank != player.Rank)
            {
                var oldRank = player.Rank;
                player.Rank = newRank;
                return $"Congratulations, you have been promoted from {oldRank} to {newRank}!";
            }
            return null;
        }
    }
}
