using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalMusic.Client.Models
{
    public class Playlist
    {
        public string Name {  get; set; } = string.Empty;
        public List<string> TrackPaths { get; set; } = new List<string>();

        public string? CoverImagePath { get; set; }

        public byte[] CoverImage { get; set; }
    }
}
