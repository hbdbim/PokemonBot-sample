using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(5)] // Cooldown for battle commands
    public class BattleCommandHandler : ICommandHandler
    {
        private readonly BattleService _battleService;
        private readonly WppConnectService _wppConnectService;
        private readonly PlayerService _playerService;

        public BattleCommandHandler(BattleService battleService, WppConnectService wppConnectService, PlayerService playerService)
        {
            _battleService = battleService;
            _wppConnectService = wppConnectService;
            _playerService = playerService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var battle = _battleService.GetBattle(message.From);
            if (battle == null)
            {
                await _wppConnectService.SendMessage(message.From, "You are not currently in a battle.");
                return;
            }

            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "You need to specify a battle command. (e.g., `,b fight 1`, `,b switch 2`, `,b run`, `,b catch`)");
                return;
            }

            var command = args[0].ToLower();
            var commandArgs = args.Skip(1).ToArray();

            switch (command)
            {
                case "fight":
                    await HandleFight(commandArgs, message, battle);
                    break;
                // case "switch":
                //     await HandleSwitch(commandArgs, message, battle);
                //     break;
                case "switch":
                    await HandleSwitch(commandArgs, message, battle);
                    break;
                case "run":
                    await HandleRun(commandArgs, message, battle);
                    break;
                case "catch":
                case "c":
                    await HandleCatch(commandArgs, message, battle);
                    break;
                default:
                    await _wppConnectService.SendMessage(message.From, $"Invalid battle command: {command}");
                    break;
            }
        }

        private async Task HandleFight(string[] args, Message message, Battle battle)
        {
            // In PvP, check if it's the player's turn
            if (battle.Type == BattleType.PVP)
            {
                var currentPlayerTurn = (battle.Turn == 0) ? battle.Player1 : battle.Player2;
                if (currentPlayerTurn.PhoneNumber != message.From)
                {
                    await _wppConnectService.SendMessage(message.From, "It's not your turn!");
                    return;
                }
            }

            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "You need to specify which move to use. Usage: `,b fight [1-4]`");
                return;
            }

            var currentPokemon = (battle.Player1.PhoneNumber == message.From) ? battle.Player1Pokemon : battle.Player2Pokemon;
            if (!int.TryParse(args[0], out int moveIndex) || moveIndex < 1 || moveIndex > currentPokemon.Moves.Count)
            {
                await _wppConnectService.SendMessage(message.From, "Invalid move number.");
                return;
            }

            var move = currentPokemon.Moves[moveIndex - 1];

            var turnResult = await _battleService.ProcessPlayerTurn(battle, move, message.From);

            // In PvP, send the result to both players
            if (battle.Type == BattleType.PVP)
            {
                await _wppConnectService.SendMessage(battle.Player1.PhoneNumber, turnResult);
                await _wppConnectService.SendMessage(battle.Player2.PhoneNumber, turnResult);
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, turnResult);
            }
        }

        private async Task HandleCatch(string[] args, Message message, Battle battle)
        {
            var result = _battleService.ProcessCatch(battle, _playerService);
            await _wppConnectService.SendMessage(message.From, result);
        }

        private async Task HandleRun(string[] args, Message message, Battle battle)
        {
            if (_battleService.ProcessRun())
            {
                _battleService.EndBattle(message.From);
                await _wppConnectService.SendMessage(message.From, "You got away safely!");
            }
            else
            {
                await _wppConnectService.SendMessage(message.From, "You couldn't get away!");
                var turnResult = _battleService.ProcessWildPokemonTurn(battle);
                await _wppConnectService.SendMessage(message.From, turnResult);
            }
        }

        private async Task HandleSwitch(string[] args, Message message, Battle battle)
        {
            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "You need to specify which Pokémon to switch to. Usage: `,b switch [party_number]`");
                return;
            }

            if (!int.TryParse(args[0], out int partyIndex) || partyIndex < 1 || partyIndex > battle.Player1.Party.Count)
            {
                await _wppConnectService.SendMessage(message.From, "Invalid party number.");
                return;
            }

            var newPokemon = battle.Player1.Party[partyIndex - 1];

            if (newPokemon.CurrentHp <= 0)
            {
                await _wppConnectService.SendMessage(message.From, $"{newPokemon.Name} has fainted and cannot battle!");
                return;
            }

            if (newPokemon == battle.Player1Pokemon)
            {
                await _wppConnectService.SendMessage(message.From, $"{newPokemon.Name} is already in battle!");
                return;
            }

            battle.Player1Pokemon = newPokemon;
            await _wppConnectService.SendMessage(message.From, $"Go, {newPokemon.Name}!");
            var turnResult = _battleService.ProcessWildPokemonTurn(battle);
            await _wppConnectService.SendMessage(message.From, turnResult);
        }
    }
}
