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
public async Task<IActionResult> GeneratePdf([FromBody] PdfRequest request)
{
    var pdf = await _pdfService.GeneratePdfAsync(request.Html, request.Css);
    return File(pdf, "application/pdf");
}
}
}