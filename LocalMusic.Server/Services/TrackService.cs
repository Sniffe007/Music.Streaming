using LocalMusic.Server.Models;

namespace LocalMusic.Server.Services
{
    public class TrackService
    {
        public List<Track> GetAll()
        {
            var tracks = new List<Track>
            {
                new Track
                {
                    Id = 1,
                    Title = "Numb",
                    Artist = "Linkin Park",
                    Album = "Meteora",
                    DurationSeconds = 185,
                    FilePath = @"C:\Music\Numb.mp3"
                },
                new Track
                {
                    Id = 2,
                    Title = "Believer",
                    Artist = "Imagine Dragons",
                    Album = "Evolve",
                    DurationSeconds = 204,
                     FilePath = @"C:\Music\Believer.mp3"
                },
                new Track
                {
                    Id = 3,
                    Title = "Blinding Lights",
                    Artist = "The Weeknd",
                    Album = "After Hours",
                    DurationSeconds = 200,
                     FilePath = @"C:\Music\BlidingLights.mp3"
                }
            };

            return tracks;
        }

        public Track? GetById(int id)
        {
            var tracks = GetAll();

            foreach (var track in tracks)
            {
                if (track.Id == id)
                {
                    return track;
                }
            }

            return null;
        }
    }
}

