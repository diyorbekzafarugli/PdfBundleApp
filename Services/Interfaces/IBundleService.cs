using PdfBundleApp.Core.Entities;

namespace PdfBundleApp.Services.Interfaces;

public interface IBundleService
{
    Task<Bundle> CreateBundleAsync(string title, string description);
    Task<BundleSection> AddSectionAsync(Guid bundleId, Guid? parentSectionId, string title);
    Task<bool> ReorderSectionsAsync(List<Guid> sectionIds);
    Task<bool> MoveSectionAsync(Guid sectionId, Guid? newParentId);
}
