namespace PdfBundleApp.Core.Entities;

public class Bundle : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }


    public string FontType { get; set; } = "Arial";
    public int FontSize { get; set; } = 12;
    public bool IncludeWatermark { get; set; }
    public string? WatermarkText { get; set; }
    public bool IncludeSectionDividers { get; set; } 
    public string PageNumberingStyle { get; set; } = "BottomRight";

 
    public ICollection<BundleSection> Sections { get; set; } = [];
}
