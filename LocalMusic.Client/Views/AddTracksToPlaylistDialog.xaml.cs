using System.Collections.Generic;
using System.Linq;
using System.Windows;
using LocalMusic.Client.Models;

namespace LocalMusic.Client.Views
{
    public partial class AddTracksToPlaylistDialog : Window
    {
        public List<Track> SelectedTracks { get; private set; } = new();

        public AddTracksToPlaylistDialog(List<Track> tracks)
        {
            InitializeComponent();
            TracksListView.ItemsSource = tracks;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedTracks = TracksListView.SelectedItems
                .OfType<Track>()
                .ToList();

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
