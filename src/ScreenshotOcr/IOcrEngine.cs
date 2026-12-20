namespace ScreenshotOcr;

/// <summary>Turns an image file into text. The Windows implementation is <see cref="WindowsOcrEngine"/>.</summary>
public interface IOcrEngine
{
    Task<string> RecognizeAsync(string imagePath, CancellationToken cancellationToken = default);
}
