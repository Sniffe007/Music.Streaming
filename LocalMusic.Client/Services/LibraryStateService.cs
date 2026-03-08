using System;
using System.Collections.Generic;
using LocalMusic.Client.Models;

namespace LocalMusic.Client.Services
{
    public class LibraryStateService
    {
        private List<Track> _tracks = new List<Track>();

        public IReadOnlyList<Track> Tracks => _tracks;

        public event Action? TracksChanged;

        public void SetTracks(List<Track> tracks)
        {
            _tracks = tracks;
            TracksChanged?.Invoke();
        }
    }
}
