using ScreenshotOcr;

namespace ScreenshotOcr.Tests;

public class TextCleanerTests
{
    [Fact]
    public void ConvertsWindowsLineEndings()
    {
        Assert.Equal("one\ntwo", TextCleaner.Clean("one\r\ntwo"));
    }

    [Fact]
    public void RemovesTrailingSpacesOnEachLine()
    {
        Assert.Equal("one\ntwo", TextCleaner.Clean("one   \ntwo\t"));
    }

    [Fact]
    public void TrimsWholeTextButKeepsIndentation()
    {
        Assert.Equal("first\n    indented", TextCleaner.Clean("\n\n  first\n    indented  \n\n"));
    }

    [Fact]
    public void EmptyInput_StaysEmpty()
    {
        Assert.Equal("", TextCleaner.Clean("   \r\n  "));
    }
}
