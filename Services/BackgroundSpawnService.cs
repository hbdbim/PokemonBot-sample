using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PokemonBot_sample.Services
{
    public class BackgroundSpawnService : IHostedService, IDisposable
    {
        private Timer _timer;
        private readonly GroupSettingsService _groupSettingsService;
        private readonly PokemonService _pokemonService;
        private readonly WppConnectService _wppConnectService;

        public BackgroundSpawnService(GroupSettingsService groupSettingsService, PokemonService pokemonService, WppConnectService wppConnectService)
        {
            _groupSettingsService = groupSettingsService;
            _pokemonService = pokemonService;
            _wppConnectService = wppConnectService;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // Spawn every 10 minutes
            _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromMinutes(10));
            return Task.CompletedTask;
        }

        private async void DoWork(object state)
        {
            var enabledGroups = _groupSettingsService.GetEnabledGroups();
            foreach (var groupId in enabledGroups)
            {
                var random = new Random();
                var pokemonId = random.Next(1, 898);
                var wildPokemon = await _pokemonService.GetPokemonInfo(pokemonId.ToString());
                if (wildPokemon != null)
                {
                    await _wppConnectService.SendMessage(groupId, $"A wild {wildPokemon.Name} has appeared! Type `,c {wildPokemon.Name}` to catch it!");
                    // Note: This is a simplified catch mechanic for auto-spawns.
                    // A full implementation would require a temporary "catchable" state.
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
