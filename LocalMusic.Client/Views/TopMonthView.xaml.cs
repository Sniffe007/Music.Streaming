using System.Linq;
using LocalMusic.Client.Services;

namespace LocalMusic.Client.Views
{
    public partial class TopMonthView : System.Windows.Controls.UserControl
    {
        private readonly LibraryStateService _libraryStateService;
        private readonly TrackStatsService _trackStatsService = new TrackStatsService();

        public TopMonthView(LibraryStateService libraryStateService)
        {
            InitializeComponent();

            _libraryStateService = libraryStateService;
            LoadTopTracks();
        }

        public void RefreshTopTracks()
        {
            LoadTopTracks();
        }

        private void LoadTopTracks()
        {
            var tracks = _libraryStateService.Tracks.ToList();
            var stats = _trackStatsService.LoadStats();

            foreach (var track in tracks)
            {
                if (stats.ContainsKey(track.FilePath))
                {
                    track.PlayCount = stats[track.FilePath];
                }
                else
                {
                    track.PlayCount = 0;
                }
            }

            var topTracks = tracks
                .Where(t => t.PlayCount > 0)
                .OrderByDescending(t => t.PlayCount)
                .Take(20)
                .ToList();

            TopTracksListView.ItemsSource = null;
            TopTracksListView.ItemsSource = topTracks;
        }
    }
}
    
