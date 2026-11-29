using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace UP._02._01.Helpers
{
    public static class ImageHelper
    {
        public static BitmapImage LoadProductImage(string? fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = string.Empty;

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    imagePath = Path.Combine(baseDir, "images", fileName.Trim());
                    if (!File.Exists(imagePath))
                    {
                        imagePath = string.Empty;
                    }
                }

                if (string.IsNullOrEmpty(imagePath))
                {
                    imagePath = Path.Combine(baseDir, "images", "picture.png");
                }
                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(baseDir, "images", "picture.png");
                }
                if (!File.Exists(imagePath))
                {
                    return new BitmapImage();
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch (Exception)
            {
                try
                {
                    string fallbackPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
                    if (File.Exists(fallbackPath))
                    {
                        BitmapImage fallbackBitmap = new BitmapImage();
                        fallbackBitmap.BeginInit();
                        fallbackBitmap.CacheOption = BitmapCacheOption.OnLoad;
                        fallbackBitmap.UriSource = new Uri(fallbackPath, UriKind.Absolute);
                        fallbackBitmap.EndInit();
                        fallbackBitmap.Freeze();
                        return fallbackBitmap;
                    }
                }
                catch (Exception)
                {
                    // Ignore
                }
                return new BitmapImage();
            }
        }

        public static BitmapImage LoadAppImage(string fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(baseDir, "images", fileName);

                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(baseDir, "images", "icon.png");
                }
                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(baseDir, "images", "picture.png");
                }
                if (!File.Exists(imagePath))
                {
                    return new BitmapImage();
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch (Exception)
            {
                return new BitmapImage();
            }
        }
    }
}
