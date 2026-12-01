using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP._02._01.Helpers
{
    public static class ImageHelper
    {
        public static ImageSource? LoadImage(string? fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = string.Empty;

                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fullPath = Path.Combine(baseDir, "Images", "picture.png");
                }
                else
                {
                    fullPath = Path.Combine(baseDir, "Images", fileName);
                    if (!File.Exists(fullPath))
                    {
                        fullPath = Path.Combine(baseDir, "Images", "picture.png");
                    }
                }

                if (!File.Exists(fullPath))
                {
                    return null;
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return null;
            }
        }

        public static ImageSource? LoadLogo()
        {
            return LoadImageFromRelativePath("Images\\icon.png");
        }

        public static ImageSource? LoadWindowIcon()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(baseDir, "Images", "icon.ico");

                if (!File.Exists(fullPath))
                {
                    return null;
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки иконки окна: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return null;
            }
        }

        private static ImageSource? LoadImageFromRelativePath(string relativePath)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(baseDir, relativePath);

                if (!File.Exists(fullPath))
                {
                    fullPath = Path.Combine(baseDir, "Images", "picture.png");
                }

                if (!File.Exists(fullPath))
                {
                    return null;
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();

                return bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return null;
            }
        }
    }
}
