using System.Text.Json;
using LocalMusic.Backend.Models;

namespace LocalMusic.Backend.Services
{
    public class JamendoService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public JamendoService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<List<OnlineTrackDto>> SearchTracksAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<OnlineTrackDto>();
            }

            string clientId = _configuration["Jamendo:ClientId"] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(clientId))
            {
                throw new InvalidOperationException("Jamendo ClientId не настроен.");
            }

            string url =
     $"https://api.jamendo.com/v3.0/tracks/" +
     $"?client_id={Uri.EscapeDataString(clientId)}" +
     $"&format=json" +
     $"&limit=20" +
     $"&audioformat=mp31" +
     $"&imagesize=300" +
     $"&namesearch={Uri.EscapeDataString(query)}";

            string json = await _httpClient.GetStringAsync(url);

            using var document = JsonDocument.Parse(json);

            var result = new List<OnlineTrackDto>();

            if (!document.RootElement.TryGetProperty("results", out var resultsElement) ||
                resultsElement.ValueKind != JsonValueKind.Array)
            {
                return result;
            }

            foreach (var item in resultsElement.EnumerateArray())
            {
                string id = item.TryGetProperty("id", out var idProp)
                    ? idProp.ToString()
                    : string.Empty;

                string title = item.TryGetProperty("name", out var nameProp)
                    ? nameProp.GetString() ?? string.Empty
                    : string.Empty;

                string artist = item.TryGetProperty("artist_name", out var artistProp)
                    ? artistProp.GetString() ?? string.Empty
                    : string.Empty;

                string audio = item.TryGetProperty("audio", out var audioProp)
                    ? audioProp.GetString() ?? string.Empty
                    : string.Empty;

                string coverUrl = string.Empty;

                if (item.TryGetProperty("image", out var imageProp))
                {
                    coverUrl = imageProp.GetString() ?? string.Empty;
                }

                if (string.IsNullOrWhiteSpace(coverUrl) &&
                    item.TryGetProperty("album_image", out var albumImageProp))
                {
                    coverUrl = albumImageProp.GetString() ?? string.Empty;
                }

                int durationSeconds = 0;
                if (item.TryGetProperty("duration", out var durationProp))
                {
                    if (durationProp.ValueKind == JsonValueKind.String)
                    {
                        int.TryParse(durationProp.GetString(), out durationSeconds);
                    }
                    else if (durationProp.ValueKind == JsonValueKind.Number)
                    {
                        durationSeconds = durationProp.GetInt32();
                    }
                }

                if (string.IsNullOrWhiteSpace(audio))
                {
                    continue;
                }

                result.Add(new OnlineTrackDto
                {
                    Id = id,
                    Title = title,
                    Artist = artist,
                    StreamUrl = audio,
                    PlaybackUrl = audio,
                    CoverUrl = coverUrl,
                    DurationsMs = durationSeconds * 1000
                });
            }

            return result;
        }
    }
}
