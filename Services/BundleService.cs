using Microsoft.EntityFrameworkCore;
using PdfBundleApp.Core.Entities;
using PdfBundleApp.Infrastructure.Data;
using PdfBundleApp.Services.Interfaces;

namespace PdfBundleApp.Services;

public class BundleService : IBundleService
{
    private readonly AppDbContext _context;

    public BundleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Bundle> CreateBundleAsync(string title, string description)
    {
        var bundle = new Bundle { Title = title, Description = description };
        _context.Bundles.Add(bundle);
        await _context.SaveChangesAsync();
        return bundle;
    }

    public async Task<BundleSection> AddSectionAsync(Guid bundleId, Guid? parentSectionId, string title)
    {
        if (parentSectionId.HasValue)
        {
            int depth = await GetSectionDepthAsync(parentSectionId.Value);
            if (depth >= 5)
            {
                throw new Exception("Maksimal papka chuqurligi 5 darajadan oshmasligi kerak!");
            }
        }

        var section = new BundleSection
        {
            BundleId = bundleId,
            ParentSectionId = parentSectionId,
            Title = title,
            OrderIndex = await _context.BundleSections
                .Where(s => s.ParentSectionId == parentSectionId && s.BundleId == bundleId)
                .CountAsync()
        };

        _context.BundleSections.Add(section);
        await _context.SaveChangesAsync();
        return section;
    }

    private async Task<int> GetSectionDepthAsync(Guid sectionId)
    {
        int depth = 1;
        var current = await _context.BundleSections.FindAsync(sectionId);

        while (current?.ParentSectionId != null)
        {
            depth++;
            current = await _context.BundleSections.FindAsync(current.ParentSectionId);
        }
        return depth;
    }

    public async Task<bool> ReorderSectionsAsync(List<Guid> sectionIds)
    {
        for (int i = 0; i < sectionIds.Count; i++)
        {
            var section = await _context.BundleSections.FindAsync(sectionIds[i]);
            if (section != null) section.OrderIndex = i;
        }
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> MoveSectionAsync(Guid sectionId, Guid? newParentId)
    {
        var section = await _context.BundleSections.FindAsync(sectionId);
        if (section == null) return false;

        if (newParentId.HasValue)
        {
            int newDepth = await GetSectionDepthAsync(newParentId.Value);
            if (newDepth >= 5) throw new Exception("Bu yerga ko'chirib bo'lmaydi: 5 darajali cheklov!");
        }

        section.ParentSectionId = newParentId;
        await _context.SaveChangesAsync();
        return true;
    }
}