namespace PdfBundleApp.DTOs;

public class PdfToWordRequestDto
{
    public IFormFile File { get; set; } = null!;
    public bool KeepOriginal { get; set; } = true;
    public string? FontFamily { get; set; } 
    public string? TextColorHex { get; set; }
    public float? HeadingFontSize { get; set; }
}
