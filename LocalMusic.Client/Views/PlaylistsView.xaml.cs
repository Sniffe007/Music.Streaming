using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LocalMusic.Client.Models;
using LocalMusic.Client.Services;
using Microsoft.Win32;

namespace LocalMusic.Client.Views
{
    public partial class PlaylistsView : System.Windows.Controls.UserControl
    {
        private readonly PlaylistService _playlistService = new PlaylistService();
        private List<Playlist> _playlists = new List<Playlist>();
        public event System.Action<Playlist>? PlaylistOpened;

        private readonly LibraryService _libraryService = new LibraryService();

        public PlaylistsView()
        {
            InitializeComponent();
            LoadPlaylists();
        }

        private void LoadPlaylists()
        {
            _playlists = _playlistService.LoadPlaylists();

            PlaylistsWrapPanel.Children.Clear();
            AddCreatePlaylistCard();

            foreach (var playlist in _playlists)
            {
                PlaylistsWrapPanel.Children.Add(CreatePlaylistCard(playlist));
            }
        }

        private void AddCreatePlaylistCard()
        {
            var button = new System.Windows.Controls.Button
            {
                Width = 170,
                Height = 210,
                Margin = new Thickness(0, 0, 20, 20),
                Background = (System.Windows.Media.Brush)FindResource("SurfaceBrush"),
                BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrushColor"),
                BorderThickness = new Thickness(1),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += CreatePlaylistButton_Click;

            var stack = new StackPanel();

            var coverBorder = new Border
            {
                Width = 170,
                Height = 170,
                CornerRadius = new CornerRadius(10),
                Background = (System.Windows.Media.Brush)FindResource("SurfaceSecondaryBrush")
            };

            var plusText = new TextBlock
            {
                Text = "+",
                FontSize = 36,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Foreground = (System.Windows.Media.Brush)FindResource("SecondaryTextBrush")
            };

            coverBorder.Child = plusText;

            var titleText = new TextBlock
            {
                Text = "Новый плейлист",
                Margin = new Thickness(0, 10, 0, 0),
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = (System.Windows.Media.Brush)FindResource("PrimaryTextBrush")
            };

            stack.Children.Add(coverBorder);
            stack.Children.Add(titleText);

            button.Content = stack;
            PlaylistsWrapPanel.Children.Add(button);
        }

        private UIElement CreatePlaylistCard(Playlist playlist)
        {
            var libraryTracks = _libraryService.GetTracks();
            var button = new System.Windows.Controls.Button
            {
                Width = 170,
                Height = 210,
                Margin = new Thickness(0, 0, 20, 20),
                Background = System.Windows.Media.Brushes.Transparent,
                BorderBrush = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = playlist
            };

            button.Click += PlaylistCard_Click;

            var contextMenu = new ContextMenu();

            var renameMenuItem = new MenuItem
            {
                Header = "Переименовать",
                Tag = playlist
            };
            renameMenuItem.Click += RenamePlaylist_Click;

            var coverMenuItem = new MenuItem
            {
                Header = "Изменить обложку",
                Tag = playlist
            };
            coverMenuItem.Click += ChangePlaylistCover_Click;

            contextMenu.Items.Add(renameMenuItem);
            contextMenu.Items.Add(coverMenuItem);

            button.ContextMenu = contextMenu;

            var coverBorder = new Border
            {
                Width = 170,
                Height = 170,
                CornerRadius = new CornerRadius(10),
                Background = (System.Windows.Media.Brush)FindResource("SurfaceBrush"),
                BorderBrush = (System.Windows.Media.Brush)FindResource("BorderBrushColor"),
                BorderThickness = new Thickness(1)
            };
            byte[]? coverBytes = null;

            if (playlist.CoverImage != null && playlist.CoverImage.Length > 0)
            {
                coverBytes = playlist.CoverImage;
            }
            else if (playlist.TrackPaths.Count > 0)
            {
                var firstTrackPath = playlist.TrackPaths[0];

                var firstTrack = libraryTracks.FirstOrDefault(t => t.FilePath == firstTrackPath);

                if (firstTrack?.CoverImage != null && firstTrack.CoverImage.Length > 0)
                {
                    coverBytes = firstTrack.CoverImage;
                }
            }

            if (coverBytes != null)
            {
                var image = new System.Windows.Controls.Image
                {
                    Source = CreateImage(coverBytes),
                    Stretch = Stretch.UniformToFill
                };

                coverBorder.Child = image;
            }
            else
            {
                var musicIcon = new TextBlock
                {
                    Text = "♫",
                    FontSize = 42,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    Foreground = (System.Windows.Media.Brush)FindResource("SecondaryTextBrush")
                };

                coverBorder.Child = musicIcon;
            }

            var deleteButton = new System.Windows.Controls.Button
            {
                Content = "🗑",
                Width = 28,
                Height = 28,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
                VerticalAlignment = System.Windows.VerticalAlignment.Top,
                Margin = new Thickness(0, 6, 6, 0),
                Tag = playlist
            };

            deleteButton.Click += DeletePlaylist_Click;

            var coverGrid = new Grid();
            coverGrid.Children.Add(coverBorder);
            coverGrid.Children.Add(deleteButton);

            var stack = new StackPanel();

            var titleText = new TextBlock
            {
                Text = playlist.Name,
                Margin = new Thickness(0, 10, 0, 0),
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = (System.Windows.Media.Brush)FindResource("PrimaryTextBrush"),
                TextTrimming = TextTrimming.CharacterEllipsis
            };

            stack.Children.Add(coverGrid);
            stack.Children.Add(titleText);

            button.Content = stack;
            return button;
        }

        private void CreatePlaylistButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PlaylistNameDialog
            {
                Owner = Window.GetWindow(this)
            };

            bool? result = dialog.ShowDialog();

            if (result != true)
            {
                return;
            }

            string playlistName = dialog.PlaylistName;

            bool alreadyExists = _playlists.Exists(p =>
                p.Name.Equals(playlistName, System.StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                System.Windows.MessageBox.Show("Плейлист с таким названием уже существует.");
                return;
            }

            var playlist = new Playlist
            {
                Name = playlistName
            };

            _playlists.Add(playlist);
            _playlistService.SavePlaylists(_playlists);
            LoadPlaylists();
        }
        private void PlaylistCard_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var playlist = button?.Tag as Playlist;

            if (playlist == null)
                return;

            PlaylistOpened?.Invoke(playlist);
        }
        public void RefreshPlaylists()
        {
            LoadPlaylists();
        }
        private void DeletePlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button button)
            {
                return;
            }
            if (button.Tag is not Playlist playlist)
            {
                return;
            }
            var result = System.Windows.MessageBox.Show($"Вы уверены, что хотите удалить плейлист \"{playlist.Name}\"?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.No)
            {
                return;
            }
            _playlists.Remove(playlist);
            _playlistService.SavePlaylists(_playlists);
            LoadPlaylists();
        }
        private void RenamePlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem menuItem)
                return;

            if (menuItem.Tag is not Playlist playlist)
                return;

            var dialog = new PlaylistNameDialog
            {
                Owner = Window.GetWindow(this)
            };

            dialog.PlaylistNameTextBox.Text = playlist.Name;

            bool? result = dialog.ShowDialog();

            if (result != true)
                return;

            string newName = dialog.PlaylistName;

            if (string.IsNullOrWhiteSpace(newName))
                return;

            var playlists = _playlistService.LoadPlaylists();

            var playlistToRename = playlists.FirstOrDefault(p => p.Name == playlist.Name);

            if (playlistToRename == null)
                return;

            playlistToRename.Name = newName;

            _playlistService.SavePlaylists(playlists);

            // ПЕРЕЗАГРУЖАЕМ ПЛЕЙЛИСТЫ ИЗ ФАЙЛА
            _playlists = _playlistService.LoadPlaylists();

            LoadPlaylists();
        }
        private void ChangePlaylistCover_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem menuItem)
                return;
            if (menuItem.Tag is not Playlist playlist)
                return;

            var dialog = new Microsoft.Win32.OpenFileDialog();


            dialog.Title = "Выберите изображение для обложки плейлиста";
            dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() != true)
                return;

            byte[] imageBytes = File.ReadAllBytes(dialog.FileName);

            var playlists = _playlistService.LoadPlaylists();

            var playlistToUpdate = playlists.FirstOrDefault(p => p.Name == playlist.Name);

            if (playlistToUpdate == null)
                return;

            playlistToUpdate.CoverImage = imageBytes;

            _playlistService.SavePlaylists(playlists);

            _playlists = _playlistService.LoadPlaylists();

            LoadPlaylists();
        }
        private ImageSource CreateImage(byte[] imageData)
        {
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
