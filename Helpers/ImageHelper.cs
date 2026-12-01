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

        public static string SaveResizedProductImage(string sourceFilePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sourceFilePath))
                {
                    return string.Empty;
                }

                if (!File.Exists(sourceFilePath))
                {
                    return string.Empty;
                }

                BitmapImage srcBitmap = new BitmapImage();
                srcBitmap.BeginInit();
                srcBitmap.CacheOption = BitmapCacheOption.OnLoad;
                srcBitmap.UriSource = new Uri(sourceFilePath, UriKind.Absolute);
                srcBitmap.EndInit();

                int originalWidth = srcBitmap.PixelWidth;
                int originalHeight = srcBitmap.PixelHeight;

                double scaleX = 1.0;
                double scaleY = 1.0;
                bool needResize = false;

                if (originalWidth > 300)
                {
                    needResize = true;
                }
                else
                {
                    if (originalHeight > 200)
                    {
                        needResize = true;
                    }
                }

                if (needResize)
                {
                    double ratioX = 300.0 / originalWidth;
                    double ratioY = 200.0 / originalHeight;
                    double ratio = Math.Min(ratioX, ratioY);
                    scaleX = ratio;
                    scaleY = ratio;
                }

                BitmapSource sourceToEncode = srcBitmap;
                if (needResize)
                {
                    TransformedBitmap transformedBitmap = new TransformedBitmap();
                    transformedBitmap.BeginInit();
                    transformedBitmap.Source = srcBitmap;
                    transformedBitmap.Transform = new ScaleTransform(scaleX, scaleY);
                    transformedBitmap.EndInit();
                    sourceToEncode = transformedBitmap;
                }

                string fileName = Guid.NewGuid().ToString("N").ToUpper() + ".jpg";
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagesDir = Path.Combine(baseDir, "Images");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }

                string targetPath = Path.Combine(imagesDir, fileName);

                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(sourceToEncode));
                using (FileStream fs = new FileStream(targetPath, FileMode.Create))
                {
                    encoder.Save(fs);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return string.Empty;
            }
        }

        public static void DeleteProductImage(string? fileName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    return;
                }

                string lowerName = fileName.Trim().ToLower();
                if (lowerName == "picture.png")
                {
                    return;
                }

                if (lowerName == "icon.ico")
                {
                    return;
                }

                if (lowerName == "icon.png")
                {
                    return;
                }

                if (lowerName == "icon.jpg")
                {
                    return;
                }

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(baseDir, "Images", fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка удаления изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
