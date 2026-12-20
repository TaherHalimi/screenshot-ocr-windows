using ScreenshotOcr;

namespace ScreenshotOcr.Tests;

public class OptionsTests
{
    [Fact]
    public void NoArguments_MeansCaptureScreen()
    {
        var options = Options.Parse([]);

        Assert.Null(options.ImagePath);
        Assert.False(options.ShowHelp);
        Assert.Null(options.Error);
    }

    [Fact]
    public void OnePath_IsImagePath()
    {
        var options = Options.Parse(["shot.png"]);

        Assert.Equal("shot.png", options.ImagePath);
        Assert.Null(options.Error);
    }

    [Theory]
    [InlineData("-h")]
    [InlineData("--help")]
    [InlineData("/?")]
    public void HelpFlags_ShowHelp(string flag)
    {
        Assert.True(Options.Parse([flag]).ShowHelp);
    }

    [Fact]
    public void TwoPaths_AreAnError()
    {
        Assert.NotNull(Options.Parse(["a.png", "b.png"]).Error);
    }

    [Fact]
    public void BlankPath_IsAnError()
    {
        Assert.NotNull(Options.Parse(["   "]).Error);
    }
}
