using LocalMusic.Client.Models;
using System.Windows;
using LocalMusic.Client.Services;
using System.Collections.Generic;

namespace LocalMusic.Client.Views
{
    public partial class PlaylistsView : System.Windows.Controls.UserControl
    {
        private readonly PlaylistService _playlistService = new PlaylistService();
        private List<Playlist> _playlists = new List<Playlist>();

        public PlaylistsView()
        {
            InitializeComponent();

            LoadPlaylists();
        }
        private void LoadPlaylists()
        {
            _playlists = _playlistService.LoadPlaylists();
            PlaylistsListBox.ItemsSource = null;
            PlaylistsListBox.ItemsSource = _playlists;
        }

        private void CraetePlaylistButton_Click(object sender,RoutedEventArgs e)
        {
            string playlistName = $"Новый плейлист{_playlists.Count + 1}";

            var playlist = new Playlist
            {
                Name = playlistName
            };

            _playlists.Add(playlist);
            _playlistService.SavePlaylists(_playlists);
            LoadPlaylists();
        }
    }
}
