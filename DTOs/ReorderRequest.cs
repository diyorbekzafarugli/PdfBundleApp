namespace PdfBundleApp.DTOs;

public class ReorderRequest
{
    public List<Guid> SectionIds { get; set; } = new();
    public Guid? NewParentId { get; set; }
}
