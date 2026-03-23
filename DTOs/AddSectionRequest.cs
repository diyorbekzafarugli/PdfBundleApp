namespace PdfBundleApp.DTOs;

public class AddSectionRequest
{
    public Guid BundleId { get; set; }
    public Guid? ParentId { get; set; }
    public string Title { get; set; } = string.Empty;
}