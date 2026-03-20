using System.Collections.Generic;

namespace LocalMusic.Client.Models
{
    public class Playlist
    {
        public string Name { get; set; } = string.Empty;

        public List<string> TrackPaths { get; set; } = new();

        public byte[]? CoverImage { get; set; }

        public List<OnlineTrack> OnlineTracks { get; set; } = new();
    }
}
