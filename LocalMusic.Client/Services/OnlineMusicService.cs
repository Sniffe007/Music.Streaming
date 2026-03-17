using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using LocalMusic.Client.Models;

namespace LocalMusic.Client.Services
{
    public class OnlineMusicService
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://127.0.0.1:5029/")
        };

        public async Task<List<OnlineTrack>> SearchTracksAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<OnlineTrack>();
            }

            var url = $"api/jamendo/search?query={Uri.EscapeDataString(query)}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new List<OnlineTrack>();
            }

            var json = await response.Content.ReadAsStringAsync();

            var tracks = JsonSerializer.Deserialize<List<OnlineTrack>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return tracks ?? new List<OnlineTrack>();
        }
    }
}
