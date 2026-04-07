namespace PdfEngine.Rendering.Models;


public sealed record MarginOptions
{
    public string Top { get; init; } = "10mm";
    public string Bottom { get; init; } = "10mm";
    public string Left { get; init; } = "10mm";
    public string Right { get; init; } = "10mm";
}
