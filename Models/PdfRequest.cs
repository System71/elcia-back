namespace PdfApi.Models
{
    public class PdfRequest
    {
        public string Html { get; set; } = string.Empty;
        public string Css  { get; set; } = string.Empty;
    }
}