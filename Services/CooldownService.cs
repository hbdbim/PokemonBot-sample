using System;
using System.Collections.Generic;

namespace PokemonBot_sample.Services
{
    public class CooldownService
    {
        private readonly Dictionary<string, Dictionary<string, DateTime>> _cooldowns =
            new Dictionary<string, Dictionary<string, DateTime>>();

        public bool IsOnCooldown(string userId, string command, int cooldownSeconds)
        {
            if (_cooldowns.TryGetValue(userId, out var userCooldowns))
            {
                if (userCooldowns.TryGetValue(command, out var lastUsed))
                {
                    if (DateTime.UtcNow < lastUsed.AddSeconds(cooldownSeconds))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void SetCooldown(string userId, string command)
        {
            if (!_cooldowns.ContainsKey(userId))
            {
                _cooldowns[userId] = new Dictionary<string, DateTime>();
            }
            _cooldowns[userId][command] = DateTime.UtcNow;
        }

        public TimeSpan GetRemainingCooldown(string userId, string command, int cooldownSeconds)
        {
            if (_cooldowns.TryGetValue(userId, out var userCooldowns))
            {
                if (userCooldowns.TryGetValue(command, out var lastUsed))
                {
                    var remaining = lastUsed.AddSeconds(cooldownSeconds) - DateTime.UtcNow;
                    return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
                }
            }
            return TimeSpan.Zero;
        }
    }
}
