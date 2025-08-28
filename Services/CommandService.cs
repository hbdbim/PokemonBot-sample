using Microsoft.Extensions.DependencyInjection;
using PokemonBot_sample.Attributes;
using PokemonBot_sample.Handlers;
using PokemonBot_sample.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PokemonBot_sample.Services
{
    public class CommandService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly CooldownService _cooldownService;
        private readonly PlayerService _playerService;
        private readonly Dictionary<string, Type> _commandHandlers = new Dictionary<string, Type>(StringComparer.InvariantCultureIgnoreCase);

        public CommandService(IServiceProvider serviceProvider, CooldownService cooldownService, PlayerService playerService)
        {
            _serviceProvider = serviceProvider;
            _cooldownService = cooldownService;
            _playerService = playerService;
        }

        public void RegisterCommandHandler<T>(string command) where T : ICommandHandler
        {
            _commandHandlers[command] = typeof(T);
        }

        public async Task ExecuteCommand(string command, string[] args, Message message)
        {
            var player = _playerService.GetPlayer(message.From);
            if (player != null && player.IsBanned)
            {
                // Banned users can't do anything.
                return;
            }

            if (_commandHandlers.TryGetValue(command, out var handlerType))
            {
                var cooldownAttribute = handlerType.GetCustomAttribute<CooldownAttribute>();
                if (cooldownAttribute != null)
                {
                    if (_cooldownService.IsOnCooldown(message.From, command, cooldownAttribute.CooldownSeconds))
                    {
                        var remaining = _cooldownService.GetRemainingCooldown(message.From, command, cooldownAttribute.CooldownSeconds);
                        var wppService = _serviceProvider.GetRequiredService<WppConnectService>();
                        await wppService.SendMessage(message.From, $"This command is on cooldown. Please wait {remaining.TotalSeconds:F0} seconds.");
                        return;
                    }
                }

                var handler = (ICommandHandler)_serviceProvider.GetRequiredService(handlerType);
                await handler.Execute(args, message);

                if (cooldownAttribute != null)
                {
                    _cooldownService.SetCooldown(message.From, command);
                }
            }
            else
            {
                var wppService = _serviceProvider.GetRequiredService<WppConnectService>();
                await wppService.SendMessage(message.From, "No such command, baka!");
            }
        }
    }

    public interface ICommandHandler
    {
        Task Execute(string[] args, Message message);
    }
}
