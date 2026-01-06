using System;
using System.IO;
using System.Text.Json;

namespace RenkSecici.Properties
{
    public class Settings
    {
        private static Settings? _instance;
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "RenkSecici",
            "settings.json");

        public static Settings Default
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Load();
                }
                return _instance;
            }
        }

        public bool AlwaysOnTop { get; set; } = false;
        public bool StartMinimized { get; set; } = false;
        public bool ShowPreview { get; set; } = true;
        public bool AutoCopy { get; set; } = false;
        public int Sensitivity { get; set; } = 1;
        public bool DarkTheme { get; set; } = false;

        private static Settings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
                }
            }
            catch { }
            return new Settings();
        }

        public void Save()
        {
            try
            {
                var directory = Path.GetDirectoryName(SettingsPath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsPath, json);
            }
            catch { }
        }
    }
}

