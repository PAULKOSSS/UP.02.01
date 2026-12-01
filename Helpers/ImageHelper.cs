using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP._02._01.Helpers
{
    public static class ImageHelper
    {
        public static BitmapImage GetProductImage(string? photoFileName)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string imagesFolder = Path.Combine(basePath, "images");
                string filePath = string.Empty;

                if (!string.IsNullOrWhiteSpace(photoFileName))
                {
                    filePath = Path.Combine(imagesFolder, photoFileName.Trim());
                }

                if (string.IsNullOrWhiteSpace(filePath))
                {
                    filePath = Path.Combine(imagesFolder, "picture.png");
                }

                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine(imagesFolder, "picture.png");
                }

                if (!File.Exists(filePath))
                {
                    return new BitmapImage();
                }

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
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
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.UriSource = new Uri(fallbackPath, UriKind.Absolute);
                        bitmap.EndInit();
                        bitmap.Freeze();
                        return bitmap;
                    }
                }
                catch (Exception)
                {
                    // Ignore nested exception
                }

                return new BitmapImage();
            }
        }

        public static BitmapImage GetLogoImage()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "icon.png");
                if (File.Exists(filePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    return bitmap;
                }
            }
            catch (Exception)
            {
                // Ignore
            }

            return new BitmapImage();
        }

        public static ImageSource? LoadWindowIcon()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "icon.ico");
                if (File.Exists(filePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    return bitmap;
                }
            }
            catch (Exception)
            {
                // Ignore
            }

            return null;
        }
    }
}
