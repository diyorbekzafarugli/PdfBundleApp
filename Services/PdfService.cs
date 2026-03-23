using Microsoft.EntityFrameworkCore;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using PdfBundleApp.Infrastructure.Data;
using PdfBundleApp.Services.Interfaces;
using PdfBundleApp.Core.Entities;

namespace PdfBundleApp.Services;

public class PdfService : IPdfService
{
    private readonly AppDbContext _context;
    private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
    private readonly string _outputPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/bundles");

    public PdfService(AppDbContext context)
    {
        _context = context;
        if (!Directory.Exists(_outputPath)) Directory.CreateDirectory(_outputPath);
    }

    public async Task<string> GenerateBundlePdfAsync(Guid bundleId)
    {
        var bundle = await _context.Bundles.FindAsync(bundleId);
        if (bundle == null) throw new Exception("Loyiha topilmadi!");

        string finalPdfName = $"{bundle.Title.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
        string finalPdfPath = Path.Combine(_outputPath, finalPdfName);

        var rootSections = await _context.BundleSections
            .Include(s => s.SubSections)
            .Include(s => s.Documents)
            .Where(s => s.BundleId == bundleId && s.ParentSectionId == null)
            .OrderBy(s => s.OrderIndex)
            .ToListAsync();

        using (PdfDocument pdfDoc = new PdfDocument(new PdfWriter(finalPdfPath)))
        {
            pdfDoc.InitializeOutlines();
            PdfOutline rootOutline = pdfDoc.GetOutlines(false);

            PdfMerger merger = new PdfMerger(pdfDoc);

            foreach (var section in rootSections)
            {
                await ProcessSectionAsync(section, merger, pdfDoc, rootOutline);
            }

            merger.Close();
        }

        return $"/bundles/{finalPdfName}";
    }

    private async Task ProcessSectionAsync(BundleSection section, PdfMerger merger, PdfDocument pdfDoc, PdfOutline parentOutline)
    {
        PdfOutline currentOutline = parentOutline.AddOutline(section.Title);
        var documents = await _context.DocumentFiles
            .Where(d => d.SectionId == section.Id)
            .OrderBy(d => d.OrderIndex)
            .ToListAsync();

        foreach (var doc in documents)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", doc.SavedFilePath.TrimStart('/'));

            if (File.Exists(filePath) && doc.Extension == ".pdf")
            {
                using (PdfDocument sourcePdf = new PdfDocument(new PdfReader(filePath)))
                {
                    int n = sourcePdf.GetNumberOfPages();
                    merger.Merge(sourcePdf, 1, n);
                    currentOutline.AddOutline(doc.OriginalFileName);
                }
            }
        }

        var subSections = await _context.BundleSections
            .Include(s => s.Documents)
            .Where(s => s.ParentSectionId == section.Id)
            .OrderBy(s => s.OrderIndex)
            .ToListAsync();

        foreach (var sub in subSections)
        {
            await ProcessSectionAsync(sub, merger, pdfDoc, currentOutline);
        }
    }
}