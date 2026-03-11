using System.Collections.Generic;
using System.Windows;
using LocalMusic.Client.Models;

namespace LocalMusic.Client.Views
{
    public partial class PlaylistPickerDialog : Window
    {
        public Playlist? SelectedPlaylist { get; private set; }

        public PlaylistPickerDialog(List<Playlist> playlists)
        {
            InitializeComponent();
            PlaylistsListBox.ItemsSource = playlists;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (PlaylistsListBox.SelectedItem is not Playlist playlist)
            {
                System.Windows.MessageBox.Show("Выберите плейлист.");
                return;
            }

            SelectedPlaylist = playlist;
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
