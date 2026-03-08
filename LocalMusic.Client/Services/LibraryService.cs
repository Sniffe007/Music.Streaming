using LocalMusic.Client.Models;
using System.Security.Cryptography.X509Certificates;
using System.IO;
using TagLib;
namespace LocalMusic.Client.Services

{
    public class LibraryService
    {

        public List<Track> GetTracks()
        {
            var tracks = new List<Track>
            {
                new Track
                {
                    Id = 1,
                    Title = "Уфф Деньги..",
                    Artist = "MORGENSHTERN",
                    Album = "Уфф Деньги..",
                    DurationSeconds = 185,
                    FilePath = @"C:\Users\User\Desktop\Music\Uff_Dengi.mp3"
                },
                new Track
                {
                    Id = 2,
                    Title = "MLD",
                    Artist = "ЛСП",
                    Album = "MLD",
                    DurationSeconds = 204,
                    FilePath = @"C:\Users\User\Desktop\Music\MLD.mp3"
                },
                new Track
                {
                    Id = 3,
                    Title = "Unforgiven",
                    Artist = "Metallica",
                    Album = "Metallica",
                    DurationSeconds = 200,
                    FilePath = @"C:\Users\User\Desktop\Music\Unforgiven.mp3"
                }
            };

            return tracks;
        }

        public List<Track> LoadTracksFromFolder(string folderPath)
        {
            var tracks = new List<Track>();
            if (!Directory.Exists(folderPath))
            {
                return tracks;
            }
            var files = Directory.GetFiles(folderPath, "*.mp3", SearchOption.AllDirectories);

            int id = 1;
            foreach (var file in files)
            {
                try
                {
                    var tagFile = TagLib.File.Create(file);

                    var title = tagFile.Tag.Title;
                    var artist = tagFile.Tag.FirstPerformer;
                    var album = tagFile.Tag.Album;

                    var duraction = (int)tagFile.Properties.Duration.TotalSeconds;
                    byte[]? cover = null;
                    if (tagFile.Tag.Pictures.Length > 0)
                    {
                        cover = tagFile.Tag.Pictures[0].Data.Data;
                    }
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        title = Path.GetFileNameWithoutExtension(file);
                    }
                    if (string.IsNullOrWhiteSpace(artist))
                    {
                        artist = "Неизвестный исполнитель";
                    }
                    if (string.IsNullOrWhiteSpace(album))
                    {
                        album = "Неизвестный альбом";
                    }

                   
                    var track = new Track
                    {
                        Id = id,
                        Title = title,
                        Artist = artist,
                        Album = album,
                        DurationSeconds = duraction,
                        FilePath = file,
                        CoverImage = cover
                    };
                    tracks.Add(track);
                    id++;
                }
                catch
                {

                }

            }
            return tracks;
        }
    }
}
