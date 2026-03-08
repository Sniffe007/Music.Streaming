using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace LocalMusic.Client.Converters
{
    class ByteArrayToImageConverter : IValueConverter
    {
        public object? Convert(object value,Type tagetType,object parameter,CultureInfo culture)
        {
            if (value is not byte[] bytes|| bytes.Length ==0)
            {
                return null;
            }
            using var stream = new MemoryStream(bytes);
            
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();

            return image;

        }
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
