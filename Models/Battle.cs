using System.Collections.Generic;

namespace PokemonBot_sample.Models
{
    public enum BattleState
    {
        InProgress,
        Player1Victory,
        Player2Victory,
        Fled,
        PokemonCaught
    }

    public enum BattleType
    {
        PVE,
        PVP
    }

    public class Battle
    {
        public string BattleId { get; set; }
        public BattleType Type { get; set; }
        public BattleState State { get; set; }

        public Player Player1 { get; set; }
        public Pokemon Player1Pokemon { get; set; }

        // Player2 can be null in PVE
        public Player Player2 { get; set; }
        public Pokemon Player2Pokemon { get; set; } // This is the wild pokemon in PVE

        public int Turn { get; set; } // 0 for Player1, 1 for Player2

        public Battle()
        {
            BattleId = System.Guid.NewGuid().ToString();
            State = BattleState.InProgress;
            Turn = 0;
        }
    }
}
