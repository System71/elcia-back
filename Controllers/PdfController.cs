using Microsoft.AspNetCore.Mvc;
using PdfApi.Models;
using PdfApi.Services;

namespace PdfApi.Controllers
{
[ApiController]
[Route("api/pdf")]
public class PdfController : ControllerBase
{
    private readonly PdfService _pdfService;

    public PdfController(PdfService pdfService)
    {
        _pdfService = pdfService;
    }

    [HttpPost]
    public async Task<IActionResult> Generate([FromBody] PdfRequest request)
    {
        Console.WriteLine("🔥 PDF endpoint hit");
        Console.WriteLine(request.Html?.Substring(0, Math.Min(100, request.Html.Length)));

        var pdf = await _pdfService.GeneratePdfAsync(request.Html);

    Console.WriteLine("✅ PDF generated");

    return File(pdf, "application/pdf", "document.pdf");
    }
}
}