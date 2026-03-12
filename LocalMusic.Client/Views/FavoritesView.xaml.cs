using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;

namespace LocalMusic.Client.Views
{
    /// <summary>
    /// Логика взаимодействия для FavoritesView.xaml
    /// </summary>
    public partial class FavoritesView : System.Windows.Controls.UserControl
    {
        private readonly LibraryStateService _libraryStateService;
        private readonly LikedTracksService _likedTracksService = new LikedTracksService();
        private List<Track> _favoriteTracks = new List<Track>();

        public event Action<Track?>? SelectedTrackChanged;
        public FavoritesView(LibraryStateService libraryStateService)
        {
            InitializeComponent();

            _libraryStateService = libraryStateService;
            _libraryStateService.TracksChanged += RefreshFavorites;
            RefreshFavorites();
        }
        public void RefreshFavorites()
        {
            var likedTrackPaths = _likedTracksService.LoadLikedTrackPath();

            _favoriteTracks = _libraryStateService.Tracks.Where(t => likedTrackPaths.Contains(t.FilePath)).ToList();
            TracksListView.ItemsSource = null;
            TracksListView.ItemsSource = _favoriteTracks;
        }
        public Track? GetSelectedTracl()
        {
            return TracksListView.SelectedItem as Track;
        }
        private void TracksListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTrack = TracksListView.SelectedItem as Track;
            SelectedTrackChanged?.Invoke(selectedTrack);
        }
        public void SelectNextTrack()
        {
            if (_favoriteTracks.Count == 0)
            {
                return;
            }

            var currentTrack = TracksListView.SelectedItem as Track;

            if (currentTrack == null)
            {
                TracksListView.SelectedItem = _favoriteTracks[0];
                TracksListView.ScrollIntoView(_favoriteTracks[0]);
                return;
            }

            int currentIndex = _favoriteTracks.FindIndex(t => t.FilePath == currentTrack.FilePath);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _favoriteTracks[0];
                TracksListView.ScrollIntoView(_favoriteTracks[0]);
                return;
            }

            int nextIndex = currentIndex + 1;

            if (nextIndex >= _favoriteTracks.Count)
            {
                nextIndex = 0;
            }

            var nextTrack = _favoriteTracks[nextIndex];

            TracksListView.SelectedItem = nextTrack;
            TracksListView.ScrollIntoView(nextTrack);
            TracksListView.UpdateLayout();
        }
        public void SelectPreviousTrack()
        {
            if (_favoriteTracks.Count == 0)
            {
                return;
            }

            var currentTrack = TracksListView.SelectedItem as Track;

            if (currentTrack == null)
            {
                TracksListView.SelectedItem = _favoriteTracks[0];
                TracksListView.ScrollIntoView(_favoriteTracks[0]);
                return;
            }

            int currentIndex = _favoriteTracks.FindIndex(t => t.FilePath == currentTrack.FilePath);

            if (currentIndex == -1)
            {
                TracksListView.SelectedItem = _favoriteTracks[0];
                TracksListView.ScrollIntoView(_favoriteTracks[0]);
                return;
            }

            int previousIndex = currentIndex - 1;

            if (previousIndex < 0)
            {
                previousIndex = _favoriteTracks.Count - 1;
            }

            var previousTrack = _favoriteTracks[previousIndex];

            TracksListView.SelectedItem = previousTrack;
            TracksListView.ScrollIntoView(previousTrack);
            TracksListView.UpdateLayout();
        }
    }
}
