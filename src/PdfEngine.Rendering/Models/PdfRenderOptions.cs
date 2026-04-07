namespace PdfEngine.Rendering.Models;


public sealed record PdfRenderOptions
{
    public string Format { get; init; } = "A4";
    public bool PrintBackground { get; init; } = true;
    public MarginOptions Margins { get; init; } = new();
}