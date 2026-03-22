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
            return new List<Track>();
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
