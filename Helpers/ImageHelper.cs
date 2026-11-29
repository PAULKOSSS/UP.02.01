using System;
using System.IO;
using System.Windows.Media;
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

        public static string SaveProductImage(string sourceFilePath)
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
                srcBitmap.Freeze();

                int targetWidth = 300;
                int targetHeight = 200;
                double scaleX = (double)targetWidth / srcBitmap.PixelWidth;
                double scaleY = (double)targetHeight / srcBitmap.PixelHeight;
                double scale = Math.Min(scaleX, scaleY);
                if (scale > 1.0)
                {
                    scale = 1.0;
                }

                BitmapSource processedBitmap = srcBitmap;
                if (srcBitmap.PixelWidth > targetWidth || srcBitmap.PixelHeight > targetHeight)
                {
                    TransformedBitmap transformed = new TransformedBitmap();
                    transformed.BeginInit();
                    transformed.Source = srcBitmap;
                    transformed.Transform = new ScaleTransform(scale, scale);
                    transformed.EndInit();
                    transformed.Freeze();
                    processedBitmap = transformed;
                }

                string uniqueName = Guid.NewGuid().ToString("N") + ".jpg";
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagesDir = Path.Combine(baseDir, "images");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }

                string destPath = Path.Combine(imagesDir, uniqueName);
                JpegBitmapEncoder encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(processedBitmap));
                using (FileStream fs = new FileStream(destPath, FileMode.Create))
                {
                    encoder.Save(fs);
                }

                return uniqueName;
            }
            catch (Exception)
            {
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

                string trimmed = fileName.Trim().ToLower();
                if (trimmed == "picture.png")
                {
                    return;
                }
                if (trimmed == "icon.png")
                {
                    return;
                }
                if (trimmed == "icon.ico")
                {
                    return;
                }
                if (trimmed == "icon.jpg")
                {
                    return;
                }

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(baseDir, "images", fileName.Trim());
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }
            catch (Exception)
            {
                // Ignore
            }
        }
    }
}
