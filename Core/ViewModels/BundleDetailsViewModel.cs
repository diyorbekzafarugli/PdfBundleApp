using PdfBundleApp.Core.Entities;

namespace PdfBundleApp.Core.ViewModels;

public class BundleDetailsViewModel
{
    public Bundle Bundle { get; set; } = null!;
    public List<BundleSection> RootSections { get; set; } = new();
}
