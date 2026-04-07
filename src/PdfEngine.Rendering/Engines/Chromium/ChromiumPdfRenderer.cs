using Microsoft.Extensions.Logging;
using PdfEngine.Rendering.Abstractions;
using PdfEngine.Rendering.Models;
using PuppeteerSharp;

namespace PdfEngine.Rendering.Engines.Chromium;

public sealed class ChromiumPdfRenderer(ILogger<ChromiumPdfRenderer> logger) : IPdfRenderer
{
    public async Task<byte[]> RenderFromUrlAsync(PdfRenderRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var browserFetcher = new BrowserFetcher();
        await browserFetcher.DownloadAsync();

        cancellationToken.ThrowIfCancellationRequested();

        var launchOptions = new LaunchOptions
        {
            Headless = true,
            Args =
            [
                "--no-sandbox",
                "--disable-setuid-sandbox",
                "--disable-dev-shm-usage",
                "--disable-gpu"
            ]
        };

        await using var browser = await Puppeteer.LaunchAsync(launchOptions);
        await using var page = await browser.NewPageAsync();

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            await page.GoToAsync(request.Url.AbsoluteUri, new NavigationOptions
            {
                WaitUntil = [WaitUntilNavigation.Networkidle0],
                Timeout = 30000
            });

            cancellationToken.ThrowIfCancellationRequested();

            await page.WaitForExpressionAsync(@"document.querySelectorAll('.spinner-grow').length === 0 && 
                                                Array.from(document.images).every(img => img.complete)");

            cancellationToken.ThrowIfCancellationRequested();

            var pdfOptions = PdfOptionsMapper.Map(request.Options);

            var pdfBytes = await page.PdfDataAsync(pdfOptions);

            return pdfBytes;
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("[Aviso] Geração de PDF cancelada para a URL: {url}", request.Url);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao gerar PDF da URL: {url}", request.Url);
            throw new ApplicationException($"Erro ao gerar PDF da URL: {request.Url}", ex);
        }
        finally
        {
            if (!page.IsClosed)
                await page.CloseAsync();

            if (!browser.IsClosed)
                await browser.CloseAsync();
        }
    }
}