using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LocalMusic.Client.Views
{
    public partial class PlaylistNameDialog : Window
    {
        public string PlaylistName { get; private set; } = string.Empty;

        public PlaylistNameDialog()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            var name = PlaylistNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                System.Windows.MessageBox.Show("Введите название плейлиста.");
                return;
            }

            PlaylistName = name;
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
