using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalMusic.Client.Models
{
    public class OnlineTrack
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string StreamUrl { get; set; } = string.Empty;
        public string CoverUrl { get; set; } = string.Empty;
        public string PlaybackUrl { get; set; } = string.Empty;
        public int DurationsMs{get; set;}
    }
}
