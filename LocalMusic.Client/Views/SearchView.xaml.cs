using System;
using System.Linq;
using System.Windows.Controls;
using LocalMusic.Client.Services;

namespace LocalMusic.Client.Views
{
    public partial class SearchView : System.Windows.Controls.UserControl
    {
        private readonly LibraryStateService _libraryStateService;

        public SearchView(LibraryStateService libraryStateService)
        {
            InitializeComponent();

            _libraryStateService = libraryStateService;
            _libraryStateService.TracksChanged += OnTracksChanged;

            RefreshResults();
        }

        private void OnTracksChanged()
        {
            RefreshResults();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshResults();
        }

        private void RefreshResults()
        {
            var query = SearchTextBox?.Text?.Trim() ?? string.Empty;
            var tracks = _libraryStateService.Tracks;

            if (string.IsNullOrWhiteSpace(query))
            {
                ResultsListView.ItemsSource = tracks.ToList();
                return;
            }

            var filtered = tracks
                .Where(t =>
                    (!string.IsNullOrWhiteSpace(t.Title) &&
                     t.Title.Contains(query, StringComparison.OrdinalIgnoreCase)) ||

                    (!string.IsNullOrWhiteSpace(t.Artist) &&
                     t.Artist.Contains(query, StringComparison.OrdinalIgnoreCase)) ||

                    (!string.IsNullOrWhiteSpace(t.Album) &&
                     t.Album.Contains(query, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            ResultsListView.ItemsSource = filtered;
        }
    }
}