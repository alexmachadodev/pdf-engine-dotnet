using PdfEngine.Rendering.Models;

namespace PdfEngine.Rendering.Abstractions;

public interface IPdfRenderer
{
    Task<byte[]> RenderFromUrlAsync(PdfRenderRequest request, CancellationToken cancellationToken = default);

}