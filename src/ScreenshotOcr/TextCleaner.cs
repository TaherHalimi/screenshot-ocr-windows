namespace ScreenshotOcr;

public static class TextCleaner
{
    /// <summary>Uses \n line endings, drops trailing spaces on each line, trims the whole text.</summary>
    public static string Clean(string text)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').Select(line => line.TrimEnd());
        return string.Join("\n", lines).Trim();
    }
}
