namespace ScreenshotOcr;

/// <summary>Chooses the image (file or fresh screen capture), runs OCR and cleans the text. No UI or clipboard here.</summary>
public sealed class OcrRunner(IOcrEngine ocr, Func<string> captureScreen)
{
    public async Task<string> RunAsync(Options options, CancellationToken cancellationToken = default)
    {
        if (options.ImagePath is null)
        {
            var captured = captureScreen();
            try
            {
                return await RecognizeAsync(captured, cancellationToken);
            }
            finally
            {
                File.Delete(captured);
            }
        }

        if (!File.Exists(options.ImagePath))
            throw new FileNotFoundException("Image file not found.", options.ImagePath);

        return await RecognizeAsync(options.ImagePath, cancellationToken);
    }

    private async Task<string> RecognizeAsync(string path, CancellationToken cancellationToken) =>
        TextCleaner.Clean(await ocr.RecognizeAsync(path, cancellationToken));
}
