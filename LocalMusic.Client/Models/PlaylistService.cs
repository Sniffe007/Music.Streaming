using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace LocalMusic.Client.Models
{
    public class PlaylistService
    {
        private readonly string _filePath = "playlists.json";

        public List<Playlist> LoadPlaylists()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Playlist>();
            }
            var json = File.ReadAllText(_filePath);
            var playlists = JsonSerializer.Deserialize<List<Playlist>>(json);

            return playlists ?? new List<Playlist>();

        }
        public void SavePlaylists(List<Playlist> playlists)
        {
            var json = JsonSerializer.Serialize(playlists, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_filePath, json);
        }
    }
}
