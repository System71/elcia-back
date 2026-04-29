using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace PdfApi.Services
{
    public class PdfService
    {
        public async Task<byte[]> GeneratePdfAsync(string html, string css)
{
    await new BrowserFetcher().DownloadAsync();

    var browser = await Puppeteer.LaunchAsync(new LaunchOptions
    {
        Headless = true
    });

    var page = await browser.NewPageAsync();

    var fullHtml = $@"
<html>
<head>
<style>

/* ---- CSS de mise en page PDF ---- */
@page {{
    size: A4;
    margin: 20mm;
}}

body {{
    margin: 0;
    font-family: Arial;
}}

.no-break {{
    break-inside: avoid;
    page-break-inside: avoid;
}}

table {{
    width: 100%;
    border-collapse: collapse;
}}

tr {{
    break-inside: avoid;
    page-break-inside: avoid;
}}

thead {{
    display: table-header-group;
}}

/* ---- CSS venant de GrapesJS ---- */
{css}

</style>
</head>
<body>
{html}
</body>
</html>";

    await page.SetContentAsync(fullHtml);
    await page.EmulateMediaTypeAsync(MediaType.Print);

var pdf = await page.PdfDataAsync(new PdfOptions
{
    Format = PuppeteerSharp.Media.PaperFormat.A4,
    PrintBackground = true,
    DisplayHeaderFooter = true,
    HeaderTemplate = "<span></span>", // vide mais obligatoire si footer actif
    FooterTemplate = @"
        <div style='width:100%; text-align:center; font-size:9px; color:#888; font-family:Arial;'>
            <span class='pageNumber'></span> / <span class='totalPages'></span>
        </div>",
    MarginOptions = new MarginOptions
    {
        Top = "20mm",
        Bottom = "25mm", // un peu plus grand pour loger le footer
        Left = "20mm",
        Right = "20mm"
    }
});
    await browser.CloseAsync();

    return pdf;
}
    }
}