using System;
using System.IO;
using System.Text.Json;

namespace LocalMusic.Client.Services
{
    public class AppSettingsService
    {
        private readonly string _folderPath;
        private readonly string _filePath;

        public AppSettingsService()
        {
            _folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "RoxPi");

            _filePath = Path.Combine(_folderPath, "appsettings.json");

            Directory.CreateDirectory(_folderPath);
        }

        public AppSettings LoadSettings()
        {
            if (!File.Exists(_filePath))
            {
                return new AppSettings();
            }

            var json = File.ReadAllText(_filePath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json);

            return settings ?? new AppSettings();
        }

        public void SaveSettings(AppSettings settings)
        {
            Directory.CreateDirectory(_folderPath);

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }

    public class AppSettings
    {
        public string MusicFolderPath { get; set; } = string.Empty;
    }
}
