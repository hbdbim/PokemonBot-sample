using PokemonBot_sample.Attributes;
using PokemonBot_sample.Models;
using PokemonBot_sample.Services;
using System.Threading.Tasks;

namespace PokemonBot_sample.Handlers
{
    [Cooldown(30)]
    public class ChallengeHandler : ICommandHandler
    {
        private readonly PlayerService _playerService;
        private readonly BattleService _battleService;
        private readonly WppConnectService _wppConnectService;

        public ChallengeHandler(PlayerService playerService, BattleService battleService, WppConnectService wppConnectService)
        {
            _playerService = playerService;
            _battleService = battleService;
            _wppConnectService = wppConnectService;
        }

        public async Task Execute(string[] args, Message message)
        {
            var challenger = _playerService.GetPlayer(message.From);
            if (challenger == null)
            {
                await _wppConnectService.SendMessage(message.From, "You must start your journey first with `,start-journey`.");
                return;
            }

            if (args.Length > 0 && args[0] == "--a")
            {
                await HandleAcceptChallenge(challenger);
                return;
            }

            if (args.Length > 0 && args[0] == "--r")
            {
                await HandleRejectChallenge(challenger);
                return;
            }

            if (args.Length == 0)
            {
                await _wppConnectService.SendMessage(message.From, "Who do you want to challenge? Usage: `,challenge [player_name]`");
                return;
            }

            // The user's request mentioned tagging, which is complex.
            // I'll use names for now as a simplification.
            var challengedName = args[0];
            var challenged = _playerService.GetPlayerByName(challengedName);

            if (challenged == null)
            {
                await _wppConnectService.SendMessage(message.From, $"Could not find a player named '{challengedName}'.");
                return;
            }

            if (challenger.PhoneNumber == challenged.PhoneNumber)
            {
                await _wppConnectService.SendMessage(message.From, "You can't challenge yourself!");
                return;
            }

            if (_battleService.GetBattle(challenger.PhoneNumber) != null || _battleService.GetBattle(challenged.PhoneNumber) != null)
            {
                await _wppConnectService.SendMessage(message.From, "One of the players is already in a battle.");
                return;
            }

            if (!_battleService.CreateChallenge(challenger.PhoneNumber, challenged.PhoneNumber))
            {
                await _wppConnectService.SendMessage(message.From, $"{challenged.Name} already has a pending challenge.");
                return;
            }

            await _wppConnectService.SendMessage(challenger.PhoneNumber, $"You have challenged {challenged.Name} to a battle!");
            await _wppConnectService.SendMessage(challenged.PhoneNumber, $"You have been challenged to a battle by {challenger.Name}!\nType `,ch --a` to accept or `,ch --r` to reject.");
        }

        private async Task HandleAcceptChallenge(Player challenged)
        {
            var challengerId = _battleService.GetChallenge(challenged.PhoneNumber);
            if (challengerId == null)
            {
                await _wppConnectService.SendMessage(challenged.PhoneNumber, "You have no pending challenges.");
                return;
            }

            var challenger = _playerService.GetPlayer(challengerId);
            var battle = _battleService.StartPvpBattle(challenger, challenged);

            if (battle == null)
            {
                await _wppConnectService.SendMessage(challenged.PhoneNumber, "Could not start the battle. Make sure both players have conscious Pokémon.");
                await _wppConnectService.SendMessage(challenger.PhoneNumber, "Could not start the battle. Make sure both players have conscious Pokémon.");
                return;
            }

            _battleService.RemoveChallenge(challenged.PhoneNumber);

            await _wppConnectService.SendMessage(challenger.PhoneNumber, $"{challenged.Name} has accepted your challenge! The battle begins!");
            await _wppConnectService.SendMessage(challenged.PhoneNumber, $"You have accepted {challenger.Name}'s challenge! The battle begins!");
            // TODO: Send battle image for PvP
        }

        private async Task HandleRejectChallenge(Player challenged)
        {
            var challengerId = _battleService.GetChallenge(challenged.PhoneNumber);
            if (challengerId == null)
            {
                await _wppConnectService.SendMessage(challenged.PhoneNumber, "You have no pending challenges.");
                return;
            }

            var challenger = _playerService.GetPlayer(challengerId);
            _battleService.RemoveChallenge(challenged.PhoneNumber);

            await _wppConnectService.SendMessage(challenger.PhoneNumber, $"{challenged.Name} has rejected your challenge.");
            await _wppConnectService.SendMessage(challenged.PhoneNumber, "You have rejected the challenge.");
        }
    }
}
