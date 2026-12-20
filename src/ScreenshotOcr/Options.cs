namespace ScreenshotOcr;

/// <summary>Parsed command line: an image path, or none to capture the primary screen.</summary>
public sealed record Options(string? ImagePath, bool ShowHelp, string? Error)
{
    public static Options Parse(IReadOnlyList<string> args)
    {
        if (args.Count == 0)
            return new Options(null, false, null);

        if (args.Count > 1)
            return new Options(null, false, "Pass at most one image path.");

        if (args[0] is "-h" or "--help" or "/?")
            return new Options(null, true, null);

        if (string.IsNullOrWhiteSpace(args[0]))
            return new Options(null, false, "Image path is empty.");

        return new Options(args[0], false, null);
    }
}
