using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LocalMusic.Client.Models
{
    public class PlaylistService
    {
        private readonly string _folderPath;
        private readonly string _filePath;

        public PlaylistService()
        {
            _folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "RoxPi");

            _filePath = Path.Combine(_folderPath, "playlists.json");

            Directory.CreateDirectory(_folderPath);
        }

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
            Directory.CreateDirectory(_folderPath);

            var json = JsonSerializer.Serialize(playlists, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }
}
