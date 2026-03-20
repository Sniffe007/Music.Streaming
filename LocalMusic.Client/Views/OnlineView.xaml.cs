using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;

namespace LocalMusic.Client.Views
{
    public partial class OnlineView : System.Windows.Controls.UserControl
    {
        private readonly OnlineMusicService _onlineMusicService = new OnlineMusicService();

        public event Action<OnlineTrack?>? SelectedOnlineTrackChanged;
        public event Action<OnlineTrack>? AddToPlaylistRequested;

        public OnlineView()
        {
            InitializeComponent();
        }
        public void SelectNextTrack()
        {
            var tracks = ResultsListView.Items
                .OfType<OnlineTrack>()
                .ToList();

            if (tracks.Count == 0)
            {
                return;
            }

            var currentTrack = ResultsListView.SelectedItem as OnlineTrack;

            if (currentTrack == null)
            {
                ResultsListView.SelectedItem = tracks[0];
                ResultsListView.ScrollIntoView(tracks[0]);
                return;
            }

            int currentIndex = tracks.FindIndex(t => t.Id == currentTrack.Id);

            if (currentIndex == -1)
            {
                ResultsListView.SelectedItem = tracks[0];
                ResultsListView.ScrollIntoView(tracks[0]);
                return;
            }

            int nextIndex = currentIndex + 1;

            if (nextIndex >= tracks.Count)
            {
                nextIndex = 0;
            }

            ResultsListView.SelectedItem = tracks[nextIndex];
            ResultsListView.ScrollIntoView(tracks[nextIndex]);
            ResultsListView.UpdateLayout();
        }

        public void SelectPreviousTrack()
        {
            var tracks = ResultsListView.Items
                .OfType<OnlineTrack>()
                .ToList();

            if (tracks.Count == 0)
            {
                return;
            }

            var currentTrack = ResultsListView.SelectedItem as OnlineTrack;

            if (currentTrack == null)
            {
                ResultsListView.SelectedItem = tracks[0];
                ResultsListView.ScrollIntoView(tracks[0]);
                return;
            }

            int currentIndex = tracks.FindIndex(t => t.Id == currentTrack.Id);

            if (currentIndex == -1)
            {
                ResultsListView.SelectedItem = tracks[0];
                ResultsListView.ScrollIntoView(tracks[0]);
                return;
            }

            int previousIndex = currentIndex - 1;

            if (previousIndex < 0)
            {
                previousIndex = tracks.Count - 1;
            }

            ResultsListView.SelectedItem = tracks[previousIndex];
            ResultsListView.ScrollIntoView(tracks[previousIndex]);
            ResultsListView.UpdateLayout();
        }
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadSearchResultsAsync();
        }

        private async Task LoadSearchResultsAsync()
        {
            string query = SearchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                System.Windows.MessageBox.Show("Введите запрос для поиска.");
                return;
            }

            var tracks = await _onlineMusicService.SearchTracksAsync(query);

            ResultsListView.ItemsSource = null;
            ResultsListView.ItemsSource = tracks;

            if (tracks.Count == 0)
            {
                System.Windows.MessageBox.Show("Ничего не найдено.");
            }
        }

        public OnlineTrack? GetSelectedTrack()
        {
            return ResultsListView.SelectedItem as OnlineTrack;
        }

        private void ResultsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTrack = ResultsListView.SelectedItem as OnlineTrack;
            SelectedOnlineTrackChanged?.Invoke(selectedTrack);
        }
        private void AddToPlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is OnlineTrack track)
            {
                AddToPlaylistRequested?.Invoke(track);
            }
        }
    }
}
