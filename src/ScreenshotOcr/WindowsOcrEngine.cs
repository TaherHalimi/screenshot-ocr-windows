using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage;
using Windows.Storage.Streams;

namespace ScreenshotOcr;

/// <summary>Built-in Windows OCR (Windows.Media.Ocr). Needs an OCR language pack for the user's profile languages.</summary>
public sealed class WindowsOcrEngine : IOcrEngine
{
    public async Task<string> RecognizeAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        var engine = OcrEngine.TryCreateFromUserProfileLanguages()
            ?? throw new InvalidOperationException("No OCR language is installed for your Windows profile languages.");

        var file = await StorageFile.GetFileFromPathAsync(Path.GetFullPath(imagePath)).AsTask(cancellationToken);
        using IRandomAccessStream stream = await file.OpenAsync(FileAccessMode.Read).AsTask(cancellationToken);
        var decoder = await BitmapDecoder.CreateAsync(stream).AsTask(cancellationToken);

        // OCR needs Bgra8 premultiplied (or Gray8) pixels; the decoder may return another format.
        using SoftwareBitmap decoded = await decoder.GetSoftwareBitmapAsync().AsTask(cancellationToken);
        using SoftwareBitmap bitmap = decoded.BitmapPixelFormat == BitmapPixelFormat.Bgra8 && decoded.BitmapAlphaMode == BitmapAlphaMode.Premultiplied
            ? decoded
            : SoftwareBitmap.Convert(decoded, BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);

        OcrResult result = await engine.RecognizeAsync(bitmap).AsTask(cancellationToken);
        return string.Join("\n", result.Lines.Select(line => line.Text));
    }
}
