using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace LocalMusic.Client.Views
{
    public partial class PlaylistDetailsView : System.Windows.Controls.UserControl
    {
        private readonly PlaylistService _playlistService = new PlaylistService();
        private Playlist _playlist;
        private readonly List<Track> _allTracks;
        private List<PlaylistTrackItem> _tracks = new();

        public event Action? BackRequested;
        public event Action<Track?>? SelectedTrackChanged;

        public PlaylistDetailsView(Playlist playlist, List<Track> allTracks)
        {
            InitializeComponent();

            _playlist = playlist;
            _allTracks = allTracks;

            BuildTrackItems();
            RefreshView();
        }

        public Track? GetSelectedTrack()
        {
            var selectedItem = TracksListView.SelectedItem as PlaylistTrackItem;

            if (selectedItem == null || selectedItem.IsOnline)
            {
                return null;
            }

            return _allTracks.FirstOrDefault(t => t.FilePath == selectedItem.FilePathOrUrl);
        }

        public OnlineTrack? GetSelectedOnlineTrack()
        {
            var selectedItem = TracksListView.SelectedItem as PlaylistTrackItem;

            if (selectedItem == null || !selectedItem.IsOnline)
            {
                return null;
            }

            return _playlist.OnlineTracks.FirstOrDefault(t => t.PlaybackUrl == selectedItem.PlaybackUrl);
        }

        private void TracksListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTrack = GetSelectedTrack();
            SelectedTrackChanged?.Invoke(selectedTrack);
        }

        private void RefreshView()
        {
            PlaylistNameTextBlock.Text = _playlist.Name;
            PlaylistInfoTextBlock.Text = $"Треков: {_tracks.Count}";

            var coverSource = CreatePlaylistImage(_playlist.CoverImage);

            if (coverSource != null)
            {
                PlaylistCoverImage.Source = coverSource;
                PlaylistCoverPlaceholderText.Visibility = Visibility.Collapsed;
            }
            else
            {
                PlaylistCoverImage.Source = null;
                PlaylistCoverPlaceholderText.Visibility = Visibility.Visible;
            }

            TracksListView.ItemsSource = null;
            TracksListView.ItemsSource = _tracks;
        }

        private void BuildTrackItems()
        {
            _tracks = new List<PlaylistTrackItem>();

            var localTracks = _allTracks
                .Where(t => _playlist.TrackPaths.Contains(t.FilePath))
                .Select(t => new PlaylistTrackItem
                {
                    Title = t.Title,
                    Artist = t.Artist,
                    Album = t.Album,
                    DurationSeconds = t.DurationSeconds,
                    CoverImage = t.CoverImage,
                    IsOnline = false,
                    FilePathOrUrl = t.FilePath
                });

            _tracks.AddRange(localTracks);

            var onlineTracks = _playlist.OnlineTracks
                .Select(t => new PlaylistTrackItem
                {
                    Title = t.Title,
                    Artist = t.Artist,
                    Album = "Jamendo",
                    DurationSeconds = t.DurationsMs / 1000,
                    CoverUrl = t.CoverUrl,
                    IsOnline = true,
                    FilePathOrUrl = t.PlaybackUrl,
                    PlaybackUrl = t.PlaybackUrl
                });

            _tracks.AddRange(onlineTracks);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }

        private void RemoveSelectedTracksButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = TracksListView.SelectedItems
                .OfType<PlaylistTrackItem>()
                .ToList();

            if (selectedItems.Count == 0)
            {
                System.Windows.MessageBox.Show("Сначала выберите один или несколько треков.");
                return;
            }

            var result = System.Windows.MessageBox.Show(
                $"Удалить выбранных треков: {selectedItems.Count}?",
                "Удаление треков",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            foreach (var item in selectedItems)
            {
                if (item.IsOnline)
                {
                    var onlineTrack = _playlist.OnlineTracks
                        .FirstOrDefault(t => t.PlaybackUrl == item.PlaybackUrl);

                    if (onlineTrack != null)
                    {
                        _playlist.OnlineTracks.Remove(onlineTrack);
                    }
                }
                else
                {
                    _playlist.TrackPaths.Remove(item.FilePathOrUrl);
                }
            }

            var playlists = _playlistService.LoadPlaylists();
            var savedPlaylist = playlists.FirstOrDefault(p => p.Name == _playlist.Name);

            if (savedPlaylist != null)
            {
                savedPlaylist.TrackPaths = new List<string>(_playlist.TrackPaths);
                savedPlaylist.OnlineTracks = new List<OnlineTrack>(_playlist.OnlineTracks);
                _playlistService.SavePlaylists(playlists);
            }

            BuildTrackItems();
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
                savedPlaylist.OnlineTracks = new List<OnlineTrack>(_playlist.OnlineTracks);
                _playlistService.SavePlaylists(playlists);
            }

            BuildTrackItems();
            RefreshView();

            System.Windows.MessageBox.Show($"Добавлено треков: {added}");
        }
        public void SelectNextTrack()
        {
            if (_tracks.Count == 0)
            {
                return;
            }

            var currentItem = TracksListView.SelectedItem as PlaylistTrackItem;

            if (currentItem == null)
            {
                TracksListView.SelectedItem = _tracks[0];
                TracksListView.ScrollIntoView(_tracks[0]);
                return;
            }

            int currentIndex = _tracks.FindIndex(t => t.FilePathOrUrl == currentItem.FilePathOrUrl);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _tracks[0];
                TracksListView.ScrollIntoView(_tracks[0]);
                return;
            }

            int nextIndex = currentIndex + 1;

            if (nextIndex >= _tracks.Count)
            {
                nextIndex = 0;
            }

            TracksListView.SelectedItem = _tracks[nextIndex];
            TracksListView.ScrollIntoView(_tracks[nextIndex]);
            TracksListView.UpdateLayout();
        }

        public void SelectPreviousTrack()
        {
            if (_tracks.Count == 0)
            {
                return;
            }

            var currentItem = TracksListView.SelectedItem as PlaylistTrackItem;

            if (currentItem == null)
            {
                TracksListView.SelectedItem = _tracks[0];
                TracksListView.ScrollIntoView(_tracks[0]);
                return;
            }

            int currentIndex = _tracks.FindIndex(t => t.FilePathOrUrl == currentItem.FilePathOrUrl);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _tracks[0];
                TracksListView.ScrollIntoView(_tracks[0]);
                return;
            }

            int previousIndex = currentIndex - 1;

            if (previousIndex < 0)
            {
                previousIndex = _tracks.Count - 1;
            }

            TracksListView.SelectedItem = _tracks[previousIndex];
            TracksListView.ScrollIntoView(_tracks[previousIndex]);
            TracksListView.UpdateLayout();
        }
        private void RemoveTrackButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element || element.DataContext is not PlaylistTrackItem item)
            {
                return;
            }

            if (item.IsOnline)
            {
                var onlineTrack = _playlist.OnlineTracks.FirstOrDefault(t => t.PlaybackUrl == item.PlaybackUrl);
                if (onlineTrack != null)
                {
                    _playlist.OnlineTracks.Remove(onlineTrack);
                }
            }
            else
            {
                _playlist.TrackPaths.Remove(item.FilePathOrUrl);
            }

            var playlists = _playlistService.LoadPlaylists();
            var savedPlaylist = playlists.FirstOrDefault(p => p.Name == _playlist.Name);

            if (savedPlaylist != null)
            {
                savedPlaylist.TrackPaths = new List<string>(_playlist.TrackPaths);
                savedPlaylist.OnlineTracks = new List<OnlineTrack>(_playlist.OnlineTracks);
                _playlistService.SavePlaylists(playlists);
            }

            BuildTrackItems();
            RefreshView();
        }
        private ImageSource? CreatePlaylistImage(byte[]? imageData)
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
    }
}

