using SkiaSharp;

namespace ImgScaler.Core;

public static class ImageScaler
{
    private const int JpegQuality = 90;

    public static SKBitmap Load(string path)
    {
        SKBitmap? bitmap = SKBitmap.Decode(path);
        return bitmap ?? throw new InvalidOperationException($"Failed to decode image '{path}'.");
    }

    public static bool NeedsResize(int width, int height, int maxWidth, int maxHeight)
        => width > maxWidth || height > maxHeight;

    public static double ComputeScaleFactor(int width, int height, int maxWidth, int maxHeight)
    {
        double kWidth = (double)maxWidth / width;
        double kHeight = (double)maxHeight / height;
        return Math.Min(kWidth, kHeight);
    }

    public static (int Width, int Height) ComputeScaledSize(int width, int height, int maxWidth, int maxHeight)
    {
        double k = ComputeScaleFactor(width, height, maxWidth, maxHeight);
        int newWidth = Math.Max(1, (int)Math.Round(width * k));
        int newHeight = Math.Max(1, (int)Math.Round(height * k));
        return (newWidth, newHeight);
    }

    public static string BuildDefaultOutputPath(string inputPath)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(inputPath)) ?? string.Empty;
        string name = Path.GetFileNameWithoutExtension(inputPath);
        string extension = Path.GetExtension(inputPath);
        return Path.Combine(directory, name + "_scaled" + extension);
    }

    public static SKEncodedImageFormat ResolveFormat(string outputPath, string inputPath)
    {
        SKEncodedImageFormat? fromOutput = GetFormat(Path.GetExtension(outputPath));
        if (fromOutput is not null)
        {
            return fromOutput.Value;
        }

        SKEncodedImageFormat? fromInput = GetFormat(Path.GetExtension(inputPath));
        return fromInput ?? SKEncodedImageFormat.Png;
    }

    public static void CopyAsIs(string inputPath, string outputPath)
    {
        EnsureOutputDirectory(outputPath);
        File.Copy(inputPath, outputPath, overwrite: true);
    }

    public static void ResizeAndSave(SKBitmap source, int width, int height, SKEncodedImageFormat format, string outputPath)
    {
        using SKBitmap destination = new(width, height);
        using (SKCanvas canvas = new(destination))
        {
            SKPaint paint = new()
            {
                FilterQuality = SKFilterQuality.High,
                IsAntialias = true,
            };

            canvas.DrawBitmap(
                source,
                SKRect.Create(0, 0, source.Width, source.Height),
                SKRect.Create(0, 0, width, height),
                paint);
        }

        using SKImage image = SKImage.FromBitmap(destination);
        using SKData data = image.Encode(format, JpegQuality);

        EnsureOutputDirectory(outputPath);
        using FileStream stream = File.Create(outputPath);
        data.SaveTo(stream);
    }

    private static SKEncodedImageFormat? GetFormat(string? extension)
    {
        return extension?.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => SKEncodedImageFormat.Jpeg,
            ".png" => SKEncodedImageFormat.Png,
            ".bmp" => SKEncodedImageFormat.Bmp,
            ".gif" => SKEncodedImageFormat.Gif,
            ".webp" => SKEncodedImageFormat.Webp,
            _ => null,
        };
    }

    private static void EnsureOutputDirectory(string outputPath)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
