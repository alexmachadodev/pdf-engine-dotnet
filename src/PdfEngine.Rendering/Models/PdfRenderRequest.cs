namespace PdfEngine.Rendering.Models;


public sealed record PdfRenderRequest
{
    public required Uri Url { get; init; }
    public PdfRenderOptions Options { get; init; } = new();
}
