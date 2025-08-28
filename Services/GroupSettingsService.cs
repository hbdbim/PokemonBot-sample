using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace PokemonBot_sample.Services
{
    public class GroupSettings
    {
        public bool AutoSpawnEnabled { get; set; } = false;
    }

    public class GroupSettingsService
    {
        private const string SettingsFile = "group_settings.json";
        private Dictionary<string, GroupSettings> _settings;

        public GroupSettingsService()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            if (File.Exists(SettingsFile))
            {
                var json = File.ReadAllText(SettingsFile);
                _settings = JsonConvert.DeserializeObject<Dictionary<string, GroupSettings>>(json) ?? new Dictionary<string, GroupSettings>();
            }
            else
            {
                _settings = new Dictionary<string, GroupSettings>();
            }
        }

        private void SaveSettings()
        {
            var json = JsonConvert.SerializeObject(_settings, Formatting.Indented);
            File.WriteAllText(SettingsFile, json);
        }

        public GroupSettings GetSettings(string groupId)
        {
            if (!_settings.ContainsKey(groupId))
            {
                _settings[groupId] = new GroupSettings();
            }
            return _settings[groupId];
        }

        public void SetAutoSpawn(string groupId, bool isEnabled)
        {
            var settings = GetSettings(groupId);
            settings.AutoSpawnEnabled = isEnabled;
            SaveSettings();
        }

        public IEnumerable<string> GetEnabledGroups()
        {
            return _settings.Where(s => s.Value.AutoSpawnEnabled).Select(s => s.Key);
        }
    }
}
