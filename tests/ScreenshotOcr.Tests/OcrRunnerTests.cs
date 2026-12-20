using ScreenshotOcr;

namespace ScreenshotOcr.Tests;

public class OcrRunnerTests
{
    private sealed class FakeOcr(string text) : IOcrEngine
    {
        public List<string> SeenPaths { get; } = [];

        public Task<string> RecognizeAsync(string imagePath, CancellationToken cancellationToken = default)
        {
            SeenPaths.Add(imagePath);
            return Task.FromResult(text);
        }
    }

    private static string TempImage()
    {
        var path = Path.GetTempFileName();
        File.WriteAllBytes(path, [0x89, 0x50, 0x4E, 0x47]);
        return path;
    }

    [Fact]
    public async Task ImagePathGiven_OcrsThatFileWithoutCapturing()
    {
        var image = TempImage();
        try
        {
            var ocr = new FakeOcr("hello  \r\nworld");
            var runner = new OcrRunner(ocr, () => throw new InvalidOperationException("must not capture"));

            var text = await runner.RunAsync(new Options(image, false, null));

            Assert.Equal("hello\nworld", text);
            Assert.Equal([image], ocr.SeenPaths);
        }
        finally
        {
            File.Delete(image);
        }
    }

    [Fact]
    public async Task NoPath_CapturesScreenAndDeletesTheCapture()
    {
        var captured = TempImage();
        var ocr = new FakeOcr("screen text");
        var runner = new OcrRunner(ocr, () => captured);

        var text = await runner.RunAsync(new Options(null, false, null));

        Assert.Equal("screen text", text);
        Assert.Equal([captured], ocr.SeenPaths);
        Assert.False(File.Exists(captured));
    }

    [Fact]
    public async Task MissingImage_ThrowsFileNotFound()
    {
        var missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");
        var runner = new OcrRunner(new FakeOcr("unused"), () => throw new InvalidOperationException());

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            runner.RunAsync(new Options(missing, false, null)));
    }
}
