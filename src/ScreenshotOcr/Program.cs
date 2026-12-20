using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ScreenshotOcr;

internal static class Program
{
    private const string Usage = """
        Usage: ScreenshotOcr [image-path]

          With no argument, captures the primary screen.
          Prints the recognized text and copies it to the clipboard.
        """;

    // STAThread is required for the clipboard.
    [STAThread]
    private static int Main(string[] args)
    {
        var options = Options.Parse(args);
        if (options.Error is not null)
        {
            Console.Error.WriteLine(options.Error);
            return 2;
        }

        if (options.ShowHelp)
        {
            Console.WriteLine(Usage);
            return 0;
        }

        try
        {
            var runner = new OcrRunner(new WindowsOcrEngine(), ScreenCapture.CapturePrimaryScreenToPng);
            // Blocking here keeps the clipboard call on this STA thread.
            var text = runner.RunAsync(options).GetAwaiter().GetResult();

            if (text.Length == 0)
            {
                Console.Error.WriteLine("No text recognized. Clipboard unchanged.");
                return 1;
            }

            Console.WriteLine(text);
            return TrySetClipboard(text) ? 0 : Fail("Could not copy to the clipboard (another app may be holding it). Text is printed above.");
        }
        catch (Exception ex)
        {
            return Fail(ex.Message);
        }
    }

    // The clipboard is often briefly locked by another app, so retry a few times.
    private static bool TrySetClipboard(string text)
    {
        for (var attempt = 1; attempt <= 5; attempt++)
        {
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (ExternalException)
            {
                Thread.Sleep(100);
            }
        }
        return false;
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine($"Error: {message}");
        return 1;
    }
}
