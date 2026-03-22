using System;
using System.Windows;
using LocalMusic.Client.Models;
using LocalMusic.Client.Views;
using System.IO;
using System.Windows.Media.Imaging;
using LocalMusic.Client.Services;
using System.Linq;


namespace LocalMusic.Client
{
    public partial class MainWindow : Window
    {
        private readonly LibraryView _libraryView;

        private readonly PlaylistsView _playlistsView = new PlaylistsView();
        private readonly TopMonthView _topMonthView;
        private readonly SearchView _searchView;
        private readonly OnlineView _onlineView = new OnlineView();
        private readonly LibraryStateService _libraryStateService = new LibraryStateService();

        private readonly PlaylistService _playlistService = new PlaylistService();

        private PlaylistDetailsView? _currentPlaylistDetailsView;

        private readonly FavoritesView _favoritesView;
        public MainWindow()
        {
            InitializeComponent();

            MainContentControl.Content = _libraryView;

            _libraryView = new LibraryView(_libraryStateService);
            _searchView = new SearchView(_libraryStateService);
            _favoritesView = new FavoritesView(_libraryStateService);
            _favoritesView.SelectedTrackChanged += OnFavoritesTrackSelected;

            _libraryView.SelectedTrackChanged += OnSelectedTrackChanged;
            _libraryView.PlaybackInfoChanged += OnPlaybackInfoChanged;
            _libraryView.ProgressChanged += OnProgressChanged;

            _playlistsView.PlaylistOpened += OnPlaylistOpend;
            _topMonthView = new TopMonthView(_libraryStateService);
            MainContentControl.Content = _libraryView;
            SetActiveSidebarButton(LibraryButton);
            _libraryView.OnlineTrackEnded += HandleOnlineTrackEnded;
            _onlineView.AddToPlaylistRequested += HandleAddOnlineTrackToPlaylist;
        }

        private void OnSelectedTrackChanged(Track? track)
        {
            if (track == null)
            {
                CurrentTrackTitleTextBlock.Text = "Сейчас ничего не играет";
                CurrentTrackArtistTextBlock.Text = "Исполнитель: —";
                return;
            }

            CurrentTrackTitleTextBlock.Text = track.Title;
            CurrentTrackArtistTextBlock.Text = $"Исполнитель: {track.Artist}";
            CurrentTrackCoverImage.Source = CreateImage(track.CoverImage);

        }

        private void OnPlaybackInfoChanged(string title, string artist)
        {
            CurrentTrackTitleTextBlock.Text = title;
            CurrentTrackArtistTextBlock.Text = artist;
        }

        private void OnProgressChanged(double currentSeconds, double totalSeconds)
        {
            ProgressSlider.Maximum = totalSeconds <= 0 ? 1 : totalSeconds;
            ProgressSlider.Value = currentSeconds;

            CurrentPositionTextBlock.Text = FormatTime(currentSeconds);
            TotalDurationTextBlock.Text = FormatTime(totalSeconds);
        }

        private string FormatTime(double seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return $"{(int)time.TotalMinutes}:{time.Seconds:D2}";
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl.Content is OnlineView onlineView)
            {
                var selectedTrack = onlineView.GetSelectedTrack();

                if (selectedTrack == null)
                {
                    System.Windows.MessageBox.Show("Сначала выберите онлайн-трек.");
                    return;
                }



                _libraryView.PlayOnlineTrack(
    selectedTrack.PlaybackUrl,
    selectedTrack.Title,
    selectedTrack.Artist,
    selectedTrack.DurationsMs);

                CurrentTrackTitleTextBlock.Text = selectedTrack.Title;
                CurrentTrackArtistTextBlock.Text = $"Исполнитель: {selectedTrack.Artist}";
                CurrentTrackCoverImage.Source = CreateOnlineImage(selectedTrack.CoverUrl);

                return;
            }
            if (MainContentControl.Content is FavoritesView favoritesView)
            {
                var selectedTrack = favoritesView.GetSelectedTracl();

                if (selectedTrack == null)
                {
                    System.Windows.MessageBox.Show("Сначала выберите трек в разделе Любимые.");
                    return;
                }

                _libraryView.PlayTrack(selectedTrack);
                return;
            }

            if (MainContentControl.Content is PlaylistDetailsView playlistView)
            {
                var selectedTrack = playlistView.GetSelectedTrack();

                if (selectedTrack != null)
                {
                    _libraryView.PlayTrack(selectedTrack);
                    return;
                }

                var selectedOnlineTrack = playlistView.GetSelectedOnlineTrack();

                if (selectedOnlineTrack != null)
                {
                    _libraryView.PlayOnlineTrack(
                        selectedOnlineTrack.PlaybackUrl,
                        selectedOnlineTrack.Title,
                        selectedOnlineTrack.Artist,
                        selectedOnlineTrack.DurationsMs);

                    CurrentTrackTitleTextBlock.Text = selectedOnlineTrack.Title;
                    CurrentTrackArtistTextBlock.Text = $"Исполнитель: {selectedOnlineTrack.Artist}";
                    CurrentTrackCoverImage.Source = null;

                    return;
                }

                System.Windows.MessageBox.Show("Сначала выберите трек в плейлисте.");
                return;
            }

            if (MainContentControl.Content is LibraryView)
            {
                var selectedTrack = _libraryView.GetSelectedTrack();

                if (selectedTrack == null)
                {
                    System.Windows.MessageBox.Show("Сначала выберите трек в библиотеке.");
                    return;
                }

                _libraryView.PlayTrack(selectedTrack);
            }

        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _libraryView.Pause();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _libraryView.Stop();
        }
        private void ProgressSlider_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            _libraryView.EndSeek(ProgressSlider.Value);
        }
        private void LibraryButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPlaylistDetailsView = null;
            MainContentControl.Content = _libraryView;
            SetActiveSidebarButton(LibraryButton);
        }
        private void PlayListsButton_Click(object sender, RoutedEventArgs e)
        {
            _playlistsView.RefreshPlaylists();
            MainContentControl.Content = _playlistsView;
            SetActiveSidebarButton(PlayListsButton);
        }
        private void TopMonthButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPlaylistDetailsView = null;
            _topMonthView.RefreshTopTracks();
            MainContentControl.Content = _topMonthView;
            SetActiveSidebarButton(TopMonthButton);
        }
        private void ProgressSlider_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            _libraryView.BeginSeek();
        }
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _searchView;
            SetActiveSidebarButton(SearchButton);
        }
        private void OnlineButton_Click(object sender, RoutedEventArgs e)
        {
            MainContentControl.Content = _onlineView;
            SetActiveSidebarButton(OnlineButton);
        }
        private void ResetSidebarButtons()
        {
            LibraryButton.Background = System.Windows.Media.Brushes.Transparent;
            PlayListsButton.Background = System.Windows.Media.Brushes.Transparent;
            TopMonthButton.Background = System.Windows.Media.Brushes.Transparent;
            SearchButton.Background = System.Windows.Media.Brushes.Transparent;
            OnlineButton.Background = System.Windows.Media.Brushes.Transparent;
            FavoritesButton.Background = System.Windows.Media.Brushes.Transparent;
        }
        private void SetActiveSidebarButton(System.Windows.Controls.Button button)
        {
            ResetSidebarButtons();

            button.Background = (System.Windows.Media.Brush)FindResource("SidebarActiveBrush");
        }
        private BitmapImage? CreateImage(byte[]? imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
            {
                return null;
            }

            using var stream = new MemoryStream(imageBytes);

            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }

        private void PreviousTrackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl.Content is OnlineView onlineView)
            {
                onlineView.SelectPreviousTrack();

                var selectedTrack = onlineView.GetSelectedTrack();
                if (selectedTrack != null)
                {
                    _libraryView.PlayOnlineTrack(
                        selectedTrack.PlaybackUrl,
                        selectedTrack.Title,
                        selectedTrack.Artist,
                        selectedTrack.DurationsMs);

                    CurrentTrackTitleTextBlock.Text = selectedTrack.Title;
                    CurrentTrackArtistTextBlock.Text = $"Исполнитель: {selectedTrack.Artist}";
                    CurrentTrackCoverImage.Source = CreateOnlineImage(selectedTrack.CoverUrl);
                }

                return;
            }

            if (MainContentControl.Content is PlaylistDetailsView playlistView)
            {
                playlistView.SelectPreviousTrack();

                var selectedTrack = playlistView.GetSelectedTrack();
                if (selectedTrack != null)
                {
                    _libraryView.PlayTrack(selectedTrack);
                    return;
                }

                var selectedOnlineTrack = playlistView.GetSelectedOnlineTrack();
                if (selectedOnlineTrack != null)
                {
                    _libraryView.PlayOnlineTrack(
                        selectedOnlineTrack.PlaybackUrl,
                        selectedOnlineTrack.Title,
                        selectedOnlineTrack.Artist,
                        selectedOnlineTrack.DurationsMs);

                    CurrentTrackTitleTextBlock.Text = selectedOnlineTrack.Title;
                    CurrentTrackArtistTextBlock.Text = $"Исполнитель: {selectedOnlineTrack.Artist}";
                    CurrentTrackCoverImage.Source = null;

                    return;
                }

                return;
            }

            if (MainContentControl.Content is FavoritesView favoritesView)
            {
                favoritesView.SelectPreviousTrack();

                var selectedTrack = favoritesView.GetSelectedTracl();
                if (selectedTrack != null)
                {
                    _libraryView.PlayTrack(selectedTrack);
                }

                return;
            }

            _libraryView.PreviousTrack();
        }
        private void NextTrackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl.Content is OnlineView onlineView)
            {
                onlineView.SelectNextTrack();

                var selectedTrack = onlineView.GetSelectedTrack();
                if (selectedTrack != null)
                {
                    _libraryView.PlayOnlineTrack(
                        selectedTrack.PlaybackUrl,
                        selectedTrack.Title,
                        selectedTrack.Artist,
                        selectedTrack.DurationsMs);

                    CurrentTrackTitleTextBlock.Text = selectedTrack.Title;
                    CurrentTrackArtistTextBlock.Text = $"Исполнитель: {selectedTrack.Artist}";
                    CurrentTrackCoverImage.Source = CreateOnlineImage(selectedTrack.CoverUrl);
                }

                return;
            }

            if (MainContentControl.Content is PlaylistDetailsView playlistView)
            {
                playlistView.SelectNextTrack();

                var selectedTrack = playlistView.GetSelectedTrack();
                if (selectedTrack != null)
                {
                    _libraryView.PlayTrack(selectedTrack);
                }

                return;
            }

            if (MainContentControl.Content is FavoritesView favoritesView)
            {
                favoritesView.SelectNextTrack();

                var selectedTrack = favoritesView.GetSelectedTracl();
                if (selectedTrack != null)
                {
                    _libraryView.PlayTrack(selectedTrack);
                }

                return;
            }

            _libraryView.NextTrack();
        }
        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_libraryView == null)
            {
                return;
            }
            _libraryView.SetVolume(e.NewValue);
        }
        private void ShuffleButton_Click(object sender, RoutedEventArgs e) {
            bool isEnabled = _libraryView.ToggleShuffle();
            if (isEnabled) {
                ShuffleButon.Background = (System.Windows.Media.Brush)FindResource("SidebarActiveBrush");
            }
            else
            {
                ShuffleButon.Background = System.Windows.Media.Brushes.Transparent;
            }
        }
        private void RepeatButton_Click(Object sender, RoutedEventArgs e)
        {
            bool isEnabled = _libraryView.ToggleRepeat();
            if (isEnabled) {
                RepeatButton.Background = (System.Windows.Media.Brush)FindResource("SidebarActiveBrush");
            }
            else
            {
                RepeatButton.Background = System.Windows.Media.Brushes.Transparent;
            }
        }
        private void OnPlaylistOpend(Playlist playlist)
        {
            var playlists = _playlistService.LoadPlaylists();
            var freshPlaylist = playlists.FirstOrDefault(p => p.Name == playlist.Name);

            if (freshPlaylist == null)
            {
                System.Windows.MessageBox.Show("Плейлист не найден.");
                return;
            }

            var allTracks = _libraryStateService.Tracks.ToList();

            _currentPlaylistDetailsView = new PlaylistDetailsView(freshPlaylist, allTracks);
            _currentPlaylistDetailsView.SelectedTrackChanged += OnPlaylistTrackSelected;
            _currentPlaylistDetailsView.BackRequested += OnPlaylistBackRequested;
            MainContentControl.Content = _currentPlaylistDetailsView;

        }
        private void OnPlaylistBackRequested()
        {
            _currentPlaylistDetailsView = null;
            _playlistsView.RefreshPlaylists();
            MainContentControl.Content = _playlistsView;
        }
        private void OnPlaylistTrackSelected(Track? track)
        {
            if (track == null)
            {
                CurrentTrackTitleTextBlock.Text = "Сейчас ничего не играет";
                CurrentTrackArtistTextBlock.Text = "Исполнитель: —";
                CurrentTrackCoverImage.Source = null;
                return;
            }
            CurrentTrackTitleTextBlock.Text = track.Title;
            CurrentTrackArtistTextBlock.Text = $"Исполнитель: {track.Artist}";
            CurrentTrackCoverImage.Source = CreateImage(track.CoverImage);
        }
        private void HandleOnlineTrackEnded()
        {
            if (MainContentControl.Content is OnlineView onlineView)
            {
                onlineView.SelectNextTrack();

                var track = onlineView.GetSelectedTrack();

                if (track != null)
                {
                    _libraryView.PlayOnlineTrack(
                        track.PlaybackUrl,
                        track.Title,
                        track.Artist,
                        track.DurationsMs);

                    CurrentTrackTitleTextBlock.Text = track.Title;
                    CurrentTrackArtistTextBlock.Text = $"Исполнитель: {track.Artist}";
                    CurrentTrackCoverImage.Source = CreateOnlineImage(track.CoverUrl);
                }
            }
        }
        private void OnFavoritesTrackSelected(Track? track)
        {
            if (track == null)
            {
                CurrentTrackTitleTextBlock.Text = "Сейчас ничего не играет";
                CurrentTrackArtistTextBlock.Text = "Исполнитель: —";
                CurrentTrackCoverImage.Source = null;
                return;
            }

            CurrentTrackTitleTextBlock.Text = track.Title;
            CurrentTrackArtistTextBlock.Text = $"Исполнитель: {track.Artist}";
            CurrentTrackCoverImage.Source = CreateImage(track.CoverImage);
        }
        private void FavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPlaylistDetailsView = null;
            _favoritesView.RefreshFavorites();
            MainContentControl.Content = _favoritesView;
            SetActiveSidebarButton(FavoritesButton);
        }
        private void OnOnlineTrackSelected(OnlineTrack? track)
        {
            if (track == null)
            {

                return;
            }
            CurrentTrackTitleTextBlock.Text = track.Title;

            CurrentTrackArtistTextBlock.Text = $"Исполнитель: {track.Artist}";
            CurrentTrackCoverImage.Source = CreateOnlineImage(track.CoverUrl);

        }
        private BitmapImage? CreateOnlineImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return null;
            }

            try
            {
                var uri = new Uri(imageUrl, UriKind.Absolute);

                var image = new BitmapImage();
                image.BeginInit();
                image.UriSource = uri;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                image.EndInit();
                image.Freeze();

                return image;
            }
            catch
            {

                return null;
            }
        }
        private void HandleAddOnlineTrackToPlaylist(OnlineTrack onlineTrack)
        {
            var playlists = _playlistService.LoadPlaylists();

            if (playlists.Count == 0)
            {
                System.Windows.MessageBox.Show("Нет плейлистов. Сначала создайте плейлист.");
                return;
            }

            var dialog = new PlaylistPickerDialog(playlists)
            {
                Owner = this
            };

            bool? result = dialog.ShowDialog();

            if (result != true || dialog.SelectedPlaylist == null)
            {
                return;
            }

            var selectedPlaylist = dialog.SelectedPlaylist;

            bool alreadyExists = selectedPlaylist.OnlineTracks.Exists(t =>
                t.PlaybackUrl == onlineTrack.PlaybackUrl);

            if (alreadyExists)
            {
                System.Windows.MessageBox.Show("Этот онлайн-трек уже есть в выбранном плейлисте.");
                return;
            }

            selectedPlaylist.OnlineTracks.Add(new OnlineTrack
            {
                Id = onlineTrack.Id,
                Title = onlineTrack.Title,
                Artist = onlineTrack.Artist,
                StreamUrl = onlineTrack.StreamUrl,
                PlaybackUrl = onlineTrack.PlaybackUrl,
                CoverUrl = onlineTrack.CoverUrl,
                DurationsMs = onlineTrack.DurationsMs
            });

            _playlistService.SavePlaylists(playlists);

            System.Windows.MessageBox.Show($"Трек добавлен в плейлист \"{selectedPlaylist.Name}\"");
        }

    }
}