namespace LocalMusic.Client.Models
{
    public class Track
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Artist { get; set; }

        public string Album { get; set; }

        public int DurationSeconds { get; set; }

        public string FilePath { get; set; }

        public byte[]? CoverImage { get; set; }

        public bool IsPlaying {  get; set; }

        public bool IsLiked { get; set; }

        public int PlayCount {  get; set; }
    }
}
