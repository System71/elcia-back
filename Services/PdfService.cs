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

            // Viewport calé sur la largeur exacte d'une A4 à 96dpi
            // 210mm × (96px/25.4mm) = 794px
            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = 794,
                Height = 1123, // 297mm en px à 96dpi
                DeviceScaleFactor = 1
            });

            var fullHtml = $@"
<html>
<head>
<style>

/* ---- CSS de mise en page PDF (base) ---- */
@page {{
    size: A4;
    margin: 20mm;
}}

html, body {{
    margin: 0;
    padding: 0;
    width: 794px;
    font-family: Arial;
}}

* {{
    box-sizing: border-box;
    max-width: 100%;
}}

.page-a4,
.document-wrapper {{
    width: 100% !important;
    min-height: unset !important;
    box-shadow: none !important;
    margin: 0 !important;
    padding: 0 !important;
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

/* ---- OVERRIDES PDF : appliqués APRÈS le CSS du template ---- */
* {{
    box-sizing: border-box !important;
}}

html, body {{
    width: 100% !important;
    max-width: 100% !important;
    overflow-x: hidden !important;
    padding: 0 !important;
    margin: 0 !important;
}}

.page-a4,
.document-wrapper,
.devis-page {{
    width: 100% !important;
    max-width: 100% !important;
    min-width: unset !important;
    padding: 0 !important;
    margin: 0 !important;
    box-shadow: none !important;
}}

/* Force la table à ne pas dépasser */
table {{
    width: 100% !important;
    max-width: 100% !important;
    min-width: unset !important;
    table-layout: auto !important;
}}

/* Empêche les cellules de forcer une largeur fixe */
td, th {{
    max-width: 100% !important;
    word-break: break-word !important;
    white-space: normal !important;
}}

/* Supprime les scrolls internes qui deviennent des coupures en PDF */
.table-scroll,
.items-table-wrapper {{
    overflow: visible !important;
    max-width: 100% !important;
    width: 100% !important;
}}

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
                HeaderTemplate = "<span></span>",
                FooterTemplate = @"
                    <div style='width:100%; text-align:center; font-size:9px; color:#888; font-family:Arial;'>
                        <span class='pageNumber'></span> / <span class='totalPages'></span>
                    </div>",
                MarginOptions = new MarginOptions
                {
                    Top = "20mm",
                    Bottom = "25mm",
                    Left = "20mm",
                    Right = "20mm"
                }
            });

            await browser.CloseAsync();

            return pdf;
        }
    }
}