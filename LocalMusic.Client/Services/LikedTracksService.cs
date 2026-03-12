using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LocalMusic.Client.Services
{
    public class LikedTracksService
    {
        private readonly string _filePath = "LikedTracksService.cs";
        public List<string> LoadLikedTrackPath()
        {
            if (!File.Exists(_filePath))
            {
                return new List<string>();
            }
            var json = File.ReadAllText(_filePath);
            var likedTracks = JsonSerializer.Deserialize<List<string>>(json);

            return likedTracks ?? new List<string>();
        }
        public void SaveLikedTrackPaths(List<string> trackPaths)
        {
            var json = JsonSerializer.Serialize(trackPaths, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_filePath, json);
        }
    }
}
