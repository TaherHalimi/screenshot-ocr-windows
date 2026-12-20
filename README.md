# screenshot-ocr-windows

A small Windows command-line tool that reads text from a screenshot. It uses the OCR built into Windows (`Windows.Media.Ocr`), so there is no paid API and no network call.

- Give it an image file path, or run it with no argument to capture the primary screen.
- It prints the recognized text and copies it to the clipboard.

## Requirements

- Windows 10 version 1809 (build 17763) or later, Windows 11 included.
- .NET 10 SDK to build.
- An OCR language pack for one of your Windows profile languages (Settings > Time & language > Language). English is the usual choice.

## How to run

```powershell
dotnet run --project src\ScreenshotOcr -- C:\path\to\image.png
```

With no argument, the primary screen is captured:

```powershell
dotnet run --project src\ScreenshotOcr
```

Help: `dotnet run --project src\ScreenshotOcr -- --help`

Supported image formats are whatever the Windows imaging decoders read, such as PNG, JPEG, BMP and TIFF.

Exit codes: `0` success, `1` error or the clipboard could not be set (the text is still printed), `2` bad arguments.

## Design choices

- **Screen capture** saves a PNG to the temp folder, runs OCR on it and deletes it afterwards. The simplest route; no in-app selection tool.
- **OCR** sits behind `IOcrEngine`. `WindowsOcrEngine` is the only real implementation. Tests use a fake.
- **Text cleanup** converts line endings to `\n`, removes trailing spaces on each line and trims the whole text. Indentation is kept.
- Only the primary monitor is captured.
- Output is plain text. No layout, bounding boxes or language selection options.

## How to test

```powershell
dotnet test
```

The tests cover argument parsing, text cleanup and the OCR runner, all with a fake OCR engine, so they run without an OCR language pack. The Windows OCR call and screen capture are not covered by the tests. Check them by running the tool on a screenshot.

## Project layout

```
src/ScreenshotOcr/      console app (Program, Options, OcrRunner, WindowsOcrEngine, ScreenCapture, TextCleaner)
tests/ScreenshotOcr.Tests/  xUnit tests
ScreenshotOcr.slnx
```

## License

No license is set yet.
