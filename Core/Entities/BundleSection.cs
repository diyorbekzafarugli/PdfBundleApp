namespace PdfBundleApp.Core.Entities;

public class BundleSection : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public int OrderIndex { get; set; }
    public Guid BundleId { get; set; }
    public Bundle Bundle { get; set; } = null!;

    public Guid? ParentSectionId { get; set; }
    public BundleSection? ParentSection { get; set; }

    
    public ICollection<BundleSection> SubSections { get; set; } = new List<BundleSection>();
    public ICollection<DocumentFile> Documents { get; set; } = new List<DocumentFile>();
}