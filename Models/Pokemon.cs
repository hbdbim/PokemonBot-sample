using System.Collections.Generic;

namespace PokemonBot_sample.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public long Experience { get; set; }
        public int BaseExperience { get; set; }

        // Base stats
        public int Hp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }

        // In-battle stats
        public int CurrentHp { get; set; }

        public List<Move> Moves { get; set; }
        public List<string> Types { get; set; }
        public List<LevelUpMove> LevelUpMoves { get; set; }
        public int CatchRate { get; set; }
        public string ImageUrl { get; set; }

        public Pokemon()
        {
            Moves = new List<Move>();
            Types = new List<string>();
            LevelUpMoves = new List<LevelUpMove>();
        }
    }
}
