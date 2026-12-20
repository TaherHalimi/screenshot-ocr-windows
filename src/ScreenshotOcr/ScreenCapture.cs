using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ScreenshotOcr;

public static class ScreenCapture
{
    /// <summary>Saves the primary screen as a PNG in the temp folder and returns its path. The caller deletes it.</summary>
    public static string CapturePrimaryScreenToPng()
    {
        var bounds = Screen.PrimaryScreen?.Bounds ?? throw new InvalidOperationException("No primary screen found.");
        var path = Path.Combine(Path.GetTempPath(), $"screenshot-ocr-{Guid.NewGuid():N}.png");

        using var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
        }
        bitmap.Save(path, ImageFormat.Png);
        return path;
    }
}
