using PokemonBot_sample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PokemonBot_sample.Services
{
    public class BattleService
    {
        private readonly Dictionary<string, Battle> _activeBattles = new Dictionary<string, Battle>();
        private readonly Dictionary<string, string> _pendingChallenges = new Dictionary<string, string>(); // Key: Challenged, Value: Challenger
        private readonly TypeChartService _typeChartService;
        private readonly PlayerService _playerService;
        private readonly RankService _rankService;

        public BattleService(TypeChartService typeChartService, PlayerService playerService, RankService rankService)
        {
            _typeChartService = typeChartService;
            _playerService = playerService;
            _rankService = rankService;
        }

        public bool CreateChallenge(string challengerId, string challengedId)
        {
            if (_pendingChallenges.ContainsKey(challengedId))
            {
                return false; // This player already has a pending challenge
            }
            _pendingChallenges[challengedId] = challengerId;
            return true;
        }

        public string GetChallenge(string challengedId)
        {
            _pendingChallenges.TryGetValue(challengedId, out var challengerId);
            return challengerId;
        }

        public void RemoveChallenge(string challengedId)
        {
            _pendingChallenges.Remove(challengedId);
        }

        public Battle StartPvpBattle(Player player1, Player player2)
        {
            if (_activeBattles.ContainsKey(player1.PhoneNumber) || _activeBattles.ContainsKey(player2.PhoneNumber))
            {
                return null;
            }

            var battle = new Battle
            {
                Type = BattleType.PVP,
                Player1 = player1,
                Player2 = player2,
                Player1Pokemon = player1.Party.FirstOrDefault(p => p.CurrentHp > 0),
                Player2Pokemon = player2.Party.FirstOrDefault(p => p.CurrentHp > 0)
            };

            if (battle.Player1Pokemon == null || battle.Player2Pokemon == null)
            {
                return null;
            }

            _activeBattles[player1.PhoneNumber] = battle;
            _activeBattles[player2.PhoneNumber] = battle;
            return battle;
        }

        public Battle StartPveBattle(Player player, Pokemon wildPokemon)
        {
            if (_activeBattles.ContainsKey(player.PhoneNumber))
            {
                return null;
            }

            var battle = new Battle
            {
                Type = BattleType.PVE,
                Player1 = player,
                Player1Pokemon = player.Party.FirstOrDefault(p => p.CurrentHp > 0),
                Player2Pokemon = wildPokemon
            };

            if (battle.Player1Pokemon == null)
            {
                return null;
            }

            _activeBattles[player.PhoneNumber] = battle;
            return battle;
        }

        public Battle GetBattle(string playerId)
        {
            _activeBattles.TryGetValue(playerId, out var battle);
            return battle;
        }

        public void EndBattle(string playerId)
        {
            _activeBattles.Remove(playerId);
        }

        public async Task<string> ProcessPlayerTurn(Battle battle, Move move, string playerId)
        {
            var turnLog = new StringBuilder();

            // Determine who is the attacker and defender for this turn
            Player attackerPlayer = (battle.Player1.PhoneNumber == playerId) ? battle.Player1 : battle.Player2;
            Pokemon attackerPokemon = (battle.Player1.PhoneNumber == playerId) ? battle.Player1Pokemon : battle.Player2Pokemon;
            Pokemon defenderPokemon = (battle.Player1.PhoneNumber == playerId) ? battle.Player2Pokemon : battle.Player1Pokemon;

            turnLog.AppendLine($"{attackerPokemon.Name} used {move.Name}!");

            int damage = CalculateDamage(attackerPokemon, defenderPokemon, move);
            defenderPokemon.CurrentHp = Math.Max(0, defenderPokemon.CurrentHp - damage);
            turnLog.AppendLine($"It dealt {damage} damage.");

            if (defenderPokemon.CurrentHp <= 0)
            {
                battle.State = (attackerPlayer == battle.Player1) ? BattleState.Player1Victory : BattleState.Player2Victory;
                turnLog.AppendLine($"The opposing {defenderPokemon.Name} fainted!");

                // Pokemon XP
                string xpMessage = AddXp(attackerPokemon, defenderPokemon, attackerPlayer);
                turnLog.AppendLine(xpMessage);

                // Player XP and Rank Up
                attackerPlayer.PlayerExperience += (long)defenderPokemon.Level * 10;
                var rankUpMessage = _rankService.CheckForRankUp(attackerPlayer);
                if (rankUpMessage != null)
                {
                    turnLog.AppendLine(rankUpMessage);
                }
                _playerService.UpdatePlayer(attackerPlayer);

                EndBattle(battle.Player1.PhoneNumber);
                if (battle.Type == BattleType.PVP) EndBattle(battle.Player2.PhoneNumber);
                return turnLog.ToString();
            }

            // In PvP, we wait for the other player's turn. In PvE, the AI responds immediately.
            if (battle.Type == BattleType.PVE)
            {
                turnLog.Append(ProcessWildPokemonTurn(battle));
            }
            else
            {
                battle.Turn = (battle.Turn == 0) ? 1 : 0; // Switch turns
                turnLog.AppendLine($"It is now {((battle.Turn == 0) ? battle.Player1.Name : battle.Player2.Name)}'s turn.");
            }

            return turnLog.ToString();
        }

        private string ProcessWildPokemonTurn(Battle battle)
        {
            var turnLog = new StringBuilder();
            var wildMove = battle.Player2Pokemon.Moves[new Random().Next(battle.Player2Pokemon.Moves.Count)];
            turnLog.AppendLine($"The wild {battle.Player2Pokemon.Name} used {wildMove.Name}!");

            int damage = CalculateDamage(battle.Player2Pokemon, battle.Player1Pokemon, wildMove);
            battle.Player1Pokemon.CurrentHp = Math.Max(0, battle.Player1Pokemon.CurrentHp - damage);
            turnLog.AppendLine($"It dealt {damage} damage.");

            if (battle.Player1Pokemon.CurrentHp <= 0)
            {
                turnLog.AppendLine($"{battle.Player1Pokemon.Name} fainted!");
                if (battle.Player1.Party.All(p => p.CurrentHp <= 0))
                {
                    battle.State = BattleState.Player2Victory; // Player loses in PVE
                    turnLog.AppendLine("You have no more Pokémon that can fight!");
                    EndBattle(battle.Player1.PhoneNumber);
                }
                else
                {
                    turnLog.AppendLine("You need to switch to your next Pokémon!");
                }
            }
            return turnLog.ToString();
        }

        private int CalculateDamage(Pokemon attacker, Pokemon defender, Move move)
        {
            if (move.Power <= 0) return 0;

            // Simplified damage formula
            float attack = attacker.Attack; // Simplified: should check move type (physical/special)
            float defense = defender.Defense; // Simplified: should check move type (physical/special)

            float damage = (((((2 * attacker.Level / 5f) + 2) * move.Power * (attack / defense)) / 50f) + 2);

            // Type effectiveness
            double effectiveness = 1.0;
            foreach (var defenderType in defender.Types)
            {
                effectiveness *= _typeChartService.GetEffectiveness(move.Type, defenderType);
            }
            damage *= (float)effectiveness;

            return (int)Math.Round(damage);
        }

        private string AddXp(Pokemon victoriousPokemon, Pokemon defeatedPokemon, Player player)
        {
            // Simplified XP formula
            int xpGained = (defeatedPokemon.BaseExperience * defeatedPokemon.Level) / 7;
            if (xpGained == 0) xpGained = 1;

            victoriousPokemon.Experience += xpGained;
            var levelUpMessage = CheckForLevelUp(victoriousPokemon, player);

            return $"{victoriousPokemon.Name} gained {xpGained} XP!{levelUpMessage}";
        }

        private string CheckForLevelUp(Pokemon pokemon, Player player)
        {
            var message = new StringBuilder();
            long nextLevelXp = GetXpForLevel(pokemon.Level + 1);
            bool leveledUp = false;

            while (pokemon.Experience >= nextLevelXp)
            {
                pokemon.Level++;
                leveledUp = true;
                message.AppendLine($"\n{pokemon.Name} grew to level {pokemon.Level}!");

                var newMove = pokemon.LevelUpMoves.FirstOrDefault(m => m.Level == pokemon.Level);
                if (newMove != null)
                {
                    if (pokemon.Moves.Count < 4)
                    {
                        // Automatically learn the move if there's space
                        // This part needs the full move info, which is not stored.
                        // For now, I'll just add the name. A proper implementation needs another service call.
                        pokemon.Moves.Add(new Move { Name = newMove.Name });
                        message.AppendLine($"{pokemon.Name} learned {newMove.Name}!");
                    }
                    else
                    {
                        // Prompt the user to replace a move
                        player.IsLearningMove = true;
                        player.PendingMoveToLearn = newMove.Name;
                        player.PokemonLearningMoveName = pokemon.Name;
                        _playerService.UpdatePlayer(player);
                        message.AppendLine($"{pokemon.Name} wants to learn the move {newMove.Name}, but it already knows 4 moves.");
                        message.AppendLine("To replace a move, use `,learn [move_number_to_replace]`. To cancel, use `,learn --cancel`.");
                    }
                }

                nextLevelXp = GetXpForLevel(pokemon.Level + 1);
            }

            return message.ToString();
        }

        private long GetXpForLevel(int level)
        {
            // Using the Medium-Fast growth rate formula: (4 * n^3) / 5
            return (long)(4 * Math.Pow(level, 3)) / 5;
        }

        public string ProcessCatch(Battle battle, PlayerService playerService)
        {
            if (battle.Type != BattleType.PVE)
            {
                return "You can only catch wild Pokémon!";
            }
            var pokemon = battle.Player2Pokemon; // The wild pokemon
            double maxHP = pokemon.Hp;
            double currentHP = pokemon.CurrentHp;
            double catchRate = pokemon.CatchRate;

            // Simplified catch formula
            double catchValue = ((3 * maxHP - 2 * currentHP) * catchRate) / (3 * maxHP);

            var random = new Random();
            if (random.Next(0, 255) < catchValue)
            {
                // Success
                battle.State = BattleState.PokemonCaught;
                var addResult = playerService.AddPokemonToPlayer(battle.Player, pokemon);
                EndBattle(battle.Player.PhoneNumber);
                return $"Gotcha! {pokemon.Name} was caught!\n{addResult}";
            }
            else
            {
                // Failure
                var turnResult = ProcessWildPokemonTurn(battle);
                return $"Aww, it appeared to be caught! But it broke free!\n\n{turnResult}";
            }
        }

        public bool ProcessRun()
        {
            // Simplified run logic: 50% chance to escape
            return new Random().Next(0, 2) == 0;
        }
    }
}
