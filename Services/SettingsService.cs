using System;
using System.IO;
using System.Text.Json;
using Library.Models;

namespace Library.Services
{
    public class SettingsService
    {
        private readonly string _path;
        private Settings _settings;

        public SettingsService()
        {
            _path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
            Load();
        }

        public Settings Get() => _settings;

        public void Save(Settings s)
        {
            _settings = s;
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_settings, opts);
                File.WriteAllText(_path, json);
            }
            catch { }
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_path))
                {
                    var json = File.ReadAllText(_path);
                    _settings = JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
                }
                else
                {
                    _settings = new Settings();
                    Save(_settings);
                }
            }
            catch
            {
                _settings = new Settings();
            }
        }
    }
}
