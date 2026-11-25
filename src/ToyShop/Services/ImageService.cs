using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ShopApp.Services;

/// <summary>Работа с изображениями товаров: заглушка, хранение в папке приложения, сжатие до 300×200.</summary>
public static class ImageService
{
    private const int MaxWidth = 300;
    private const int MaxHeight = 200;

    public static string ImagesRoot => Path.Combine(AppContext.BaseDirectory, "images");
    public static string ProductImagesDirectory => Path.Combine(ImagesRoot, "products");
    public static string PlaceholderPath => Path.Combine(ImagesRoot, "picture.png");

    public static string GetProductImagePath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return PlaceholderPath;
        }

        var fullPath = Path.Combine(AppContext.BaseDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
        return File.Exists(fullPath) ? fullPath : PlaceholderPath;
    }

    public static BitmapImage LoadBitmap(string path)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(path, UriKind.Absolute);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    /// <summary>
    /// Сохраняет выбранное изображение в папку images/products, уменьшая его до 300×200.
    /// Возвращает относительный путь для хранения в БД. Старое изображение удаляется.
    /// </summary>
    public static string SaveProductImage(string sourcePath, string? oldRelativePath = null)
    {
        Directory.CreateDirectory(ProductImagesDirectory);

        var decoder = BitmapDecoder.Create(
            new Uri(sourcePath, UriKind.Absolute),
            BitmapCreateOptions.PreservePixelFormat,
            BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];

        BitmapSource result = frame;
        var scale = Math.Min(1d, Math.Min((double)MaxWidth / frame.PixelWidth, (double)MaxHeight / frame.PixelHeight));
        if (scale < 1d)
        {
            result = new TransformedBitmap(frame, new ScaleTransform(scale, scale));
        }

        var fileName = Guid.NewGuid().ToString("N") + ".jpg";
        var fullPath = Path.Combine(ProductImagesDirectory, fileName);
        var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
        encoder.Frames.Add(BitmapFrame.Create(result));
        using (var stream = File.Create(fullPath))
        {
            encoder.Save(stream);
        }

        DeleteManagedImage(oldRelativePath);
        return "images/products/" + fileName;
    }

    public static void DeleteManagedImage(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var normalized = relativePath.Replace('\\', '/');
        if (!normalized.StartsWith("images/products/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fullPath = Path.Combine(AppContext.BaseDirectory, normalized.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
            }
            catch (IOException)
            {
                // Файл может быть занят просмотром — не прерываем сохранение товара.
            }
        }
    }
}
