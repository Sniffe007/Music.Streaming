using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LocalMusic.Client.Services
{
    public class TrackStatsService
    {
        private readonly string _folderPath;
        private readonly string _filePath;

        public TrackStatsService()
        {
            _folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "RoxPi");

            _filePath = Path.Combine(_folderPath, "trackstats.json");

            Directory.CreateDirectory(_folderPath);
        }

        public Dictionary<string, int> LoadStats()
        {
            if (!File.Exists(_filePath))
            {
                return new Dictionary<string, int>();
            }

            var json = File.ReadAllText(_filePath);
            var stats = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            return stats ?? new Dictionary<string, int>();
        }

        public void SaveStats(Dictionary<string, int> stats)
        {
            Directory.CreateDirectory(_folderPath);

            var json = JsonSerializer.Serialize(stats, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        public void IncrementPlayCount(string trackPath)
        {
            var stats = LoadStats();

            if (stats.ContainsKey(trackPath))
                stats[trackPath]++;
            else
                stats[trackPath] = 1;

            SaveStats(stats);
        }

        public int GetPlayCount(string trackPath)
        {
            var stats = LoadStats();

            if (stats.ContainsKey(trackPath))
                return stats[trackPath];

            return 0;
        }
    }
}
