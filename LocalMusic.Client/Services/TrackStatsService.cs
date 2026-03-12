using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LocalMusic.Client.Services
{
    public class TrackStatsService
    {
        private readonly string _filePath = "trackstats.json";
        public Dictionary<string,int> LoadStats()
        {
            if (!File.Exists(_filePath))
            {
                return new Dictionary<string, int>();
            }
            var json = File.ReadAllText(_filePath);
            var stats = JsonSerializer.Deserialize<Dictionary<string,int>>(json);
            return stats ?? new Dictionary<string, int>();
        }
        public void SaveStats(Dictionary<string, int> stats) 
        {
            var json = JsonSerializer.Serialize(stats, new JsonSerializerOptions
            {
                WriteIndented = true,
            });
            File.WriteAllText(_filePath, json);
        }
        public void IncrementPlayCount(string trackPath)
        {
            var stats = LoadStats();
            if (stats.ContainsKey(trackPath))
            {
                stats[trackPath]++;
            }
            else
            {
                stats[trackPath] = 1;
            }
            SaveStats(stats);
        }
        public int GetPlayCount(string trackPath) 
        {
            var stats = LoadStats();
            if (stats.ContainsKey(trackPath))
            {
                return stats[trackPath];
            }
            return 0;
        }
    }
}
