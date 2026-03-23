using PdfBundleApp.Infrastructure.Data;
using PdfBundleApp.Core.Entities;
using Spire.Doc;

namespace PdfBundleApp.Services;

public class FileService
{
    private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
    private readonly AppDbContext _context;

    public FileService(AppDbContext context)
    {
        _context = context;
        if (!Directory.Exists(_uploadPath)) Directory.CreateDirectory(_uploadPath);
    }

    public async Task<DocumentFile> UploadFileAsync(IFormFile file, Guid sectionId)
    {
        var extension = Path.GetExtension(file.FileName).ToLower();
        var uniqueFileName = Guid.NewGuid().ToString();

        var finalPdfName = uniqueFileName + ".pdf";
        var finalPdfPath = Path.Combine(_uploadPath, finalPdfName);

        if (extension == ".pdf")
        {
            using (var stream = new FileStream(finalPdfPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
        else if (extension == ".doc" || extension == ".docx")
        {
            var tempWordPath = Path.Combine(_uploadPath, uniqueFileName + extension);
            using (var stream = new FileStream(tempWordPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            Document document = new Document();
            document.LoadFromFile(tempWordPath);
            document.SaveToFile(finalPdfPath, FileFormat.PDF);

            if (File.Exists(tempWordPath)) File.Delete(tempWordPath);
        }
        else
        {
            throw new Exception("Faqat PDF va Word (.doc, .docx) fayllar ruxsat etilgan!");
        }

        var doc = new DocumentFile
        {
            OriginalFileName = file.FileName,
            Extension = ".pdf",
            SavedFilePath = "/uploads/" + finalPdfName,
            SectionId = sectionId,
            OrderIndex = _context.DocumentFiles.Count(f => f.SectionId == sectionId)
        };

        _context.DocumentFiles.Add(doc);
        await _context.SaveChangesAsync();
        return doc;
    }
}