using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace LocalMusic.Client.Views
{
    public partial class PlaylistDetailsView : System.Windows.Controls.UserControl
    {
        private readonly PlaylistService _playlistService = new PlaylistService();
        private Playlist _playlist;
        private readonly List<Track> _allTracks;
        private List<Track> _tracks;

        public event Action<Track?>? SelectedTrackChanged;
        public event Action? BackRequested;

        public PlaylistDetailsView(Playlist playlist, List<Track> allTracks)
        {
            InitializeComponent();

            _playlist = playlist;
            _allTracks = allTracks;

            _tracks = _allTracks
                .Where(t => _playlist.TrackPaths.Contains(t.FilePath))
                .ToList();

            RefreshView();
            var coverSource = CreateImage(playlist.CoverImage);

            if (coverSource != null)
            {
                PlaylistCoverImage.Source = coverSource;
                PlaylistCoverPlaceholderText.Visibility = System.Windows.Visibility.Collapsed;
            }
            else
            {
                PlaylistCoverImage.Source = null;
                PlaylistCoverPlaceholderText.Visibility = System.Windows.Visibility.Visible;
            }
        }

        public Track? getSelectedTrack()
        {
            return TracksListView.SelectedItem as Track;
        }

        private void TracksListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTrack = TracksListView.SelectedItem as Track;
            SelectedTrackChanged?.Invoke(selectedTrack);
        }

        private void RefreshView()
        {
            PlaylistNameTextBlock.Text = _playlist.Name;
            PlaylistInfoTextBlock.Text = $"Треков: {_tracks.Count}";
            TracksListView.ItemsSource = null;
            TracksListView.ItemsSource = _tracks;
        }

        private void RemoveTrackButton_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            if (sender is not FrameworkElement element || element.DataContext is not Track track)
            {
                return;
            }

            var result = System.Windows.MessageBox.Show(
                $"Удалить трек \"{track.Title}\" из плейлиста?",
                "Удаление трека",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            _playlist.TrackPaths.Remove(track.FilePath);

            var playlists = _playlistService.LoadPlaylists();
            var savedPlaylist = playlists.FirstOrDefault(p => p.Name == _playlist.Name);

            if (savedPlaylist != null)
            {
                savedPlaylist.TrackPaths = new List<string>(_playlist.TrackPaths);
                _playlistService.SavePlaylists(playlists);
            }

            _tracks = _allTracks
                .Where(t => _playlist.TrackPaths.Contains(t.FilePath))
                .ToList();

            RefreshView();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }
        public void SelectNextTrack()
        {
            if (_tracks.Count == 0)
            {
                return;
            }

            var currentTrack = TracksListView.SelectedItem as Track;

            if (currentTrack == null)
            {
                TracksListView.SelectedItem = _tracks[0];
                return;
            }

            int currentIndex = _tracks.FindIndex(t => t.FilePath == currentTrack.FilePath);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _tracks[0];
                return;
            }

            int nextIndex = currentIndex + 1;

            if (nextIndex >= _tracks.Count)
            {
                nextIndex = 0;
            }

            TracksListView.SelectedItem = _tracks[nextIndex];
        }

        public void SelectPreviousTrack()
        {
            if (_tracks.Count == 0)
            {
                return;
            }

            var currentTrack = TracksListView.SelectedItem as Track;

            if (currentTrack == null)
            {
                TracksListView.SelectedItem = _tracks[0];
                return;
            }

            int currentIndex = _tracks.FindIndex(t => t.FilePath == currentTrack.FilePath);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _tracks[0];
                return;
            }

            int previousIndex = currentIndex - 1;

            if (previousIndex < 0)
            {
                previousIndex = _tracks.Count - 1;
            }

            TracksListView.SelectedItem = _tracks[previousIndex];
        }
        private ImageSource? CreateImage(byte[]? imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                return null;
            }
            using var stream = new MemoryStream(imageData);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }
        private void RemoveSelectedTracksButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTracks = TracksListView.SelectedItems
         .OfType<Track>()
         .ToList();
            if (selectedTracks.Count == 0) { 
            System.Windows.MessageBox.Show(
                "Выберите один или несколько треков для удаления."
                );
                return;
            }
            var result = System.Windows.MessageBox.Show(
                $"Удалить {selectedTracks.Count} треков из плейлиста?",
                "Удаление треков",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) {
                return;
            }
            foreach(var track in selectedTracks)
            {
                _playlist.TrackPaths.Remove(track.FilePath);
            }
            var playlists = _playlistService.LoadPlaylists();
            var savedPlaylist = playlists.FirstOrDefault(p => p.Name == _playlist.Name);
            if (savedPlaylist != null) 
            {
            savedPlaylist.TrackPaths = new List<string>(_playlist.TrackPaths);
                _playlistService.SavePlaylists(playlists);
            }
           _tracks = _allTracks
                .Where(t => _playlist.TrackPaths.Contains(t.FilePath))
                .ToList();
            RefreshView();
        }
        private void AddTracksButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddTracksToPlaylistDialog(_allTracks)
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = dialog.ShowDialog();

            if (result != true)
            {
                return;
            }

            int added = 0;

            foreach (var track in dialog.SelectedTracks)
            {
                if (!_playlist.TrackPaths.Contains(track.FilePath))
                {
                    _playlist.TrackPaths.Add(track.FilePath);
                    added++;
                }
            }

            var playlists = _playlistService.LoadPlaylists();
            var savedPlaylist = playlists.FirstOrDefault(p => p.Name == _playlist.Name);

            if (savedPlaylist != null)
            {
                savedPlaylist.TrackPaths = new List<string>(_playlist.TrackPaths);
                _playlistService.SavePlaylists(playlists);
            }

            _tracks = _allTracks
                .Where(t => _playlist.TrackPaths.Contains(t.FilePath))
                .ToList();

            RefreshView();

            System.Windows.MessageBox.Show($"Добавлено треков: {added}");
        }
    }
}

