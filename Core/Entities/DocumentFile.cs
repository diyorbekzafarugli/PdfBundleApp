namespace PdfBundleApp.Core.Entities;

public class DocumentFile : BaseEntity
{
    public string OriginalFileName { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;

    public string SavedFilePath { get; set; } = string.Empty;
    public string? ConvertedPdfPath { get; set; }

    public int OrderIndex { get; set; }

    public Guid SectionId { get; set; }
    public BundleSection Section { get; set; } = null!;
}