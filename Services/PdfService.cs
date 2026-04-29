using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace PdfApi.Services
{
    public class PdfService
    {
        public async Task<byte[]> GeneratePdfAsync(string html)
        {
            await new BrowserFetcher().DownloadAsync();

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true
            });

            var page = await browser.NewPageAsync();

            // 🔥 ICI on injecte le HTML + CSS PRINT
var fullHtml = $@"
<html>
<head>
<style>
@page {{
    size: A4;
    margin: 20mm;
}}

body {{
    margin: 0;
    font-family: Arial;
}}

.page {{
    width: 210mm;
    min-height: 297mm;
    padding: 20mm;
    box-sizing: border-box;
    page-break-after: always;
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

</style>
</head>
<body>

<div class='page'>
{html}
</div>

</body>
</html>";

            await page.SetContentAsync(fullHtml);

            // 🔥 important pour rendu PDF correct
            await page.EmulateMediaTypeAsync(MediaType.Print);

            var pdf = await page.PdfDataAsync(new PdfOptions
            {
                Format = PuppeteerSharp.Media.PaperFormat.A4,
                PrintBackground = true
            });

            await browser.CloseAsync();

            return pdf;
        }
    }
}