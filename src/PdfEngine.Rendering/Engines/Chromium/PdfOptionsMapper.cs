using PdfEngine.Rendering.Models;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace PdfEngine.Rendering.Engines.Chromium;

internal static class PdfOptionsMapper
{
    public static PdfOptions Map(PdfRenderOptions options)
        => new()
        {
            Format = ParsePaperFormat(options.Format),
            PrintBackground = options.PrintBackground,
            MarginOptions = new PuppeteerSharp.Media.MarginOptions
            {
                Top = options.Margins.Top,
                Bottom = options.Margins.Bottom,
                Left = options.Margins.Left,
                Right = options.Margins.Right
            }
        };

    private static PaperFormat ParsePaperFormat(string format)
        => format.ToUpperInvariant() switch
        {
            "A4" => PaperFormat.A4,
            "A3" => PaperFormat.A3,
            "A5" => PaperFormat.A5,
            "LETTER" => PaperFormat.Letter,
            "LEGAL" => PaperFormat.Legal,
            _ => throw new ArgumentException($"Unsupported paper format: {format}")
        };
}