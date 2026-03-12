using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;
using System.Linq;

namespace LocalMusic.Client.Views
{
    public partial class LibraryView : System.Windows.Controls.UserControl
    {
        private Track? _selectedTrack;
        private Track? _currentTrack;
        private bool _isPaused;
        private bool _isDraggingSlider;

        private readonly LibraryService _libraryService = new LibraryService();
        private readonly MediaPlayer _player = new MediaPlayer();
        private readonly DispatcherTimer _playbackTimer = new DispatcherTimer();
        private readonly LibraryStateService _libraryStateService;
        private readonly LikedTracksService _likedTracksService = new LikedTracksService();

        public event Action<Track?>? SelectedTrackChanged;
        public event Action<string, string>? PlaybackInfoChanged;
        public event Action<double, double>? ProgressChanged;

        private bool _isShuffleEnabled;
        private readonly Random _random = new Random();

        private bool _isReapeatEnabled;

        private readonly PlaylistService _playlistService = new PlaylistService();
        private readonly AppSettingsService _appSettingsService = new AppSettingsService();

        private readonly TrackStatsService _trackStatsService = new TrackStatsService();

        public LibraryView(LibraryStateService libraryStateService)
        {
            InitializeComponent();

            _libraryStateService = libraryStateService;

            var settings = _appSettingsService.LoadSettings();

            if (!string.IsNullOrWhiteSpace(settings.MusicFolderPath) &&
                Directory.Exists(settings.MusicFolderPath))
            {
                var tracks = _libraryService.LoadTracksFromFolder(settings.MusicFolderPath);

                var stats = _trackStatsService.LoadStats();
                foreach(var track in tracks)
                {
                    if (stats.ContainsKey(track.FilePath))
                    {
                        track.PlayCount = stats[track.FilePath];
                    }
                }

                var likedTrackPaths = _likedTracksService.LoadLikedTrackPath();

                foreach (var track in tracks)
                {
                    track.IsLiked = likedTrackPaths.Contains(track.FilePath);
                }

                TracksListView.ItemsSource = tracks;
                _libraryStateService.SetTracks(tracks);
            }
            else
            {
                var tracks = _libraryService.GetTracks();
                var stats = _trackStatsService.LoadStats();
                foreach (var track in tracks)
                {
                    if (stats.ContainsKey(track.FilePath))
                    {
                        track.PlayCount = stats[track.FilePath];
                    }
                }
                var likedTrackPaths = _likedTracksService.LoadLikedTrackPath();

                foreach (var track in tracks)
                {
                    track.IsLiked = likedTrackPaths.Contains(track.FilePath);
                }

                TracksListView.ItemsSource = tracks;
                _libraryStateService.SetTracks(tracks);
            }

            _playbackTimer.Interval = TimeSpan.FromMilliseconds(500);
            _playbackTimer.Tick += PlaybackTimer_Tick;
            _player.MediaEnded += Player_MediaEnded;

            _playbackTimer.Interval = TimeSpan.FromMilliseconds(500);
            _playbackTimer.Tick += PlaybackTimer_Tick;
            _player.MediaEnded += Player_MediaEnded;

           
        }

        private void TracksListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTrack = TracksListView.SelectedItem as Track;
            SelectedTrackChanged?.Invoke(_selectedTrack);
        }

        private void SelectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new Forms.FolderBrowserDialog();

            dialog.Description = "Выберите папку с музыкой";

            var result = dialog.ShowDialog();

            if (result != Forms.DialogResult.OK || string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                return;
            }
            _appSettingsService.SaveSettings(new AppSettings
            {
                MusicFolderPath = dialog.SelectedPath,
            });

            var tracks = _libraryService.LoadTracksFromFolder(dialog.SelectedPath);
            var likedTrackPaths = _likedTracksService.LoadLikedTrackPath();

            foreach (var track in tracks) 
            {
             track.IsLiked = likedTrackPaths.Contains(track.FilePath);
            }

            TracksListView.ItemsSource = tracks;
            _libraryStateService.SetTracks(tracks);

            if (tracks.Count == 0)
            {
                System.Windows.MessageBox.Show("В выбранной папке не найдено mp3 файлов.");
            }
        }

        public void Play()
        {
            foreach (var track in TracksListView.ItemsSource)
            {
                if (track is Track t)
                {
                    t.IsPlaying = false;
                }
            }
            _selectedTrack.IsPlaying = true;
            TracksListView.Items.Refresh();
            if (_selectedTrack == null)
            {
                System.Windows.MessageBox.Show("Сначала выберите трек из списка.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedTrack.FilePath))
            {
                System.Windows.MessageBox.Show("У трека не указан путь к файлу.");
                return;
            }

            if (!File.Exists(_selectedTrack.FilePath))
            {
                System.Windows.MessageBox.Show("Файл трека не найден.");
                return;
            }

            if (_currentTrack != null &&
                _selectedTrack.FilePath == _currentTrack.FilePath &&
                _isPaused)
            {
                _player.Play();
                _playbackTimer.Start();
                _isPaused = false;

                PlaybackInfoChanged?.Invoke(
                    $"Сейчас играет: {_currentTrack.Title}",
                    $"Исполнитель: {_currentTrack.Artist}");

                return;
            }

            _player.Open(new Uri(_selectedTrack.FilePath));
            _player.Play();

            _trackStatsService.IncrementPlayCount(_selectedTrack.FilePath);

            _playbackTimer.Start();

            _currentTrack = _selectedTrack;
            _isPaused = false;

            PlaybackInfoChanged?.Invoke(
                $"Сейчас играет: {_selectedTrack.Title}",
                $"Исполнитель: {_selectedTrack.Artist}");
        }

        public void Pause()
        {
            if (_currentTrack == null)
            {
                return;
            }

            _player.Pause();
            _playbackTimer.Stop();
            _isPaused = true;

            PlaybackInfoChanged?.Invoke(
                $"На паузе: {_currentTrack.Title}",
                $"Исполнитель: {_currentTrack.Artist}");
        }

        public void Stop()
        {
            _player.Stop();
            _playbackTimer.Stop();
            _isPaused = false;
            _currentTrack = null;

            PlaybackInfoChanged?.Invoke("Сейчас ничего не играет", "Исполнитель: —");
            ProgressChanged?.Invoke(0, 0);
        }

        public void Seek(double seconds)
        {
            if (_currentTrack == null)
            {
                return;
            }

            _player.Position = TimeSpan.FromSeconds(seconds);
        }

        private void PlaybackTimer_Tick(object? sender, EventArgs e)
        {
            if (_currentTrack == null || _isDraggingSlider)
            {
                return;
            }

            if (_player.NaturalDuration.HasTimeSpan)
            {
                var current = _player.Position;
                var total = _player.NaturalDuration.TimeSpan;

                ProgressChanged?.Invoke(current.TotalSeconds, total.TotalSeconds);
            }
        }
        private void Player_MediaEnded(object sender, EventArgs e)
        {
            if (_isReapeatEnabled && _currentTrack != null)
            {
                _selectedTrack = _currentTrack;
                TracksListView.SelectedItem = _currentTrack;
                Play();
                return;
            }
            PlayNextTrack();
        }
        private void PlayNextTrack()
        {
            if (_currentTrack == null || TracksListView.Items.Count == 0)
            {
                return;
            }

            var tracks = TracksListView.Items
                .OfType<Track>()
                .ToList();

            if (tracks.Count == 0)
            {
                return;
            }

            if (_isShuffleEnabled)
            {
                if (tracks.Count == 1)
                {
                    return;
                }

                Track? nextRandomTrack;

                do
                {
                    nextRandomTrack = tracks[_random.Next(tracks.Count)];
                }
                while (nextRandomTrack.FilePath == _currentTrack.FilePath);

                _selectedTrack = nextRandomTrack;
                TracksListView.SelectedItem = nextRandomTrack;
                Play();
                return;
            }

            int currentIndex = tracks.FindIndex(t => t.FilePath == _currentTrack.FilePath);

            if (currentIndex == -1)
            {
                return;
            }

            int nextIndex = currentIndex + 1;

            if (nextIndex >= tracks.Count)
            {
                nextIndex = 0;
            }

            var nextTrack = tracks[nextIndex];
            _selectedTrack = nextTrack;
            TracksListView.SelectedItem = nextTrack;
            Play();
        }

        private void PlayPreviousTrack()
        {
            if (_currentTrack == null || TracksListView.Items.Count == 0)
            {
                return;
            }

            if (_isShuffleEnabled)
            {
                if (TracksListView.Items.Count == 1)
                {
                    return;
                }

                int randomIndex;
                do
                {
                    randomIndex = _random.Next(0, TracksListView.Items.Count);
                }
                while (TracksListView.Items[randomIndex] is Track randomTrack &&
                randomTrack.FilePath == _currentTrack.FilePath);

                if (TracksListView.Items[randomIndex] is Track shuffledTrack)
                {
                    _selectedTrack = shuffledTrack;
                    TracksListView.SelectedItem = shuffledTrack;
                    Play();
                }
                return;
            }


            int currentIndex = -1;

            for (int i = 0; i < TracksListView.Items.Count; i++)
            {
                if (TracksListView.Items[i] is Track track &&
                    track.FilePath == _currentTrack.FilePath)
                {
                    currentIndex = i;
                    break;
                }
            }

            if (currentIndex == -1)
            {
                return;
            }

            int previousIndex = currentIndex - 1;

            if (previousIndex < 0)
            {
                previousIndex = TracksListView.Items.Count - 1;
            }

            if (TracksListView.Items[previousIndex] is Track previousTrack)
            {
                _selectedTrack = previousTrack;
                TracksListView.SelectedItem = previousTrack;
                Play();
            }
        }

        public void NextTrack()
        {
            PlayNextTrack();
        }

        public void PreviousTrack()
        {
            PlayPreviousTrack();
        }
        public void SetVolume(double volume)
        {
            _player.Volume = volume;
        }
        public bool ToggleShuffle()
        {
            _isShuffleEnabled = !_isShuffleEnabled;
            return _isShuffleEnabled;
        }
        public bool ToggleRepeat()
        {
            _isReapeatEnabled = !_isReapeatEnabled;
            return _isReapeatEnabled;
        }
        private void AddToPlaylistButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element || element.DataContext is not Track track)
            {
                return;
            }

            var playlists = _playlistService.LoadPlaylists();

            if (playlists.Count == 0)
            {
                System.Windows.MessageBox.Show("Сначала создайте плейлист.");
                return;
            }

            var dialog = new PlaylistPickerDialog(playlists)
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = dialog.ShowDialog();

            if (result != true || dialog.SelectedPlaylist == null)
            {
                return;
            }

            var selectedPlaylist = dialog.SelectedPlaylist;

            if (!selectedPlaylist.TrackPaths.Contains(track.FilePath))
            {
                selectedPlaylist.TrackPaths.Add(track.FilePath);
                _playlistService.SavePlaylists(playlists);
                System.Windows.MessageBox.Show($"Трек добавлен в плейлист \"{selectedPlaylist.Name}\"");
            }
            else
            {
                System.Windows.MessageBox.Show("Этот трек уже есть в выбранном плейлисте.");
            }
        }
        public void PlayTrack(Track track)
        {
            _selectedTrack = track;
            Play();
        }
        public Track? GetSelectedTrack()
        {
            return TracksListView.SelectedItem as Track;
        }
        private void AddSelectedToPlaylistButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedTracks = TracksListView.SelectedItems
                .OfType<Track>()
                .ToList();

            if (selectedTracks.Count == 0)
            {
                System.Windows.MessageBox.Show("Сначала выберите один или несколько треков.");
                return;
            }

            var playlists = _playlistService.LoadPlaylists();

            if (playlists.Count == 0)
            {
                System.Windows.MessageBox.Show("Сначала создайте плейлист.");
                return;
            }

            var dialog = new PlaylistPickerDialog(playlists)
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = dialog.ShowDialog();

            if (result != true || dialog.SelectedPlaylist == null)
            {
                return;
            }

            var selectedPlaylist = dialog.SelectedPlaylist;
            int addedCount = 0;

            foreach (var track in selectedTracks)
            {
                if (!selectedPlaylist.TrackPaths.Contains(track.FilePath))
                {
                    selectedPlaylist.TrackPaths.Add(track.FilePath);
                    addedCount++;
                }
            }

            _playlistService.SavePlaylists(playlists);

            System.Windows.MessageBox.Show($"Добавлено треков: {addedCount}");
        }
        private void LikeTrackButton_Click(object sender, RoutedEventArgs e) 
        {
        e.Handled = true;
            if(sender is not FrameworkElement element || element.DataContext is not Track track)
            {
                return;
            }
            var likedTrackPaths = _likedTracksService.LoadLikedTrackPath();
            if(track.IsLiked)
            {
                track.IsLiked = false;
                likedTrackPaths.Remove(track.FilePath);
            }
            else
            {
                track.IsLiked=true;
                if(!likedTrackPaths.Contains(track.FilePath))
                {
                    likedTrackPaths.Add(track.FilePath) ;
                }
            }
            _likedTracksService.SaveLikedTrackPaths(likedTrackPaths);
            TracksListView.Items.Refresh();
        }
    }
}
