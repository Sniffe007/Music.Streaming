namespace LocalMusic.Client.Models
{
    public class PlaylistTrackItem
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public int DurationSeconds { get; set; }

        public byte[]? CoverImage { get; set; }
        public string CoverUrl { get; set; } = string.Empty;

        public bool IsOnline { get; set; }
        public string FilePathOrUrl { get; set; } = string.Empty;
        public string PlaybackUrl { get; set; } = string.Empty;
    }
}
