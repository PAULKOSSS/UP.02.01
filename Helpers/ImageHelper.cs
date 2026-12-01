using System;
using System.IO;
using System.Windows;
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

        public static string? SaveResizedProductImage(string sourceFilePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sourceFilePath))
                {
                    return null;
                }

                if (!File.Exists(sourceFilePath))
                {
                    return null;
                }

                BitmapImage srcBitmap = new BitmapImage();
                srcBitmap.BeginInit();
                srcBitmap.CacheOption = BitmapCacheOption.OnLoad;
                srcBitmap.UriSource = new Uri(sourceFilePath, UriKind.Absolute);
                srcBitmap.EndInit();
                srcBitmap.Freeze();

                int originalWidth = srcBitmap.PixelWidth;
                int originalHeight = srcBitmap.PixelHeight;

                double scaleX = 1.0;
                double scaleY = 1.0;
                bool needsResize = false;

                if (originalWidth > 300 || originalHeight > 200)
                {
                    needsResize = true;
                    double ratioX = 300.0 / originalWidth;
                    double ratioY = 200.0 / originalHeight;
                    double ratio = Math.Min(ratioX, ratioY);
                    scaleX = ratio;
                    scaleY = ratio;
                }

                BitmapSource finalBitmap = srcBitmap;

                if (needsResize)
                {
                    TransformedBitmap transformed = new TransformedBitmap();
                    transformed.BeginInit();
                    transformed.Source = srcBitmap;
                    transformed.Transform = new ScaleTransform(scaleX, scaleY);
                    transformed.EndInit();
                    transformed.Freeze();
                    finalBitmap = transformed;
                }

                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string imagesFolder = Path.Combine(basePath, "images");

                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string destPath = Path.Combine(imagesFolder, fileName);

                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(finalBitmap));
                using (FileStream fs = new FileStream(destPath, FileMode.Create))
                {
                    encoder.Save(fs);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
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

                string trimmedName = fileName.Trim();
                string lowerName = trimmedName.ToLower();

                if (lowerName == "picture.png" || lowerName == "icon.ico" || lowerName == "icon.png" || lowerName == "icon.jpg")
                {
                    return;
                }

                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string imagesFolder = Path.Combine(basePath, "images");
                string filePath = Path.Combine(imagesFolder, trimmedName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception)
            {
                // Silent catch or log
            }
        }
    }
}
