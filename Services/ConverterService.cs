using PdfBundleApp.DTOs;
using PdfBundleApp.Services.Interfaces;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using System.Drawing;

namespace PdfBundleApp.Services;

public class ConverterService : IConverterService
{
    private const long MaxFileSize = 100 * 1024 * 1024;

    public async Task<byte[]> ConvertPdfToWordAsync(ConversionRequestDto request)
    {
        ValidateFile(request.File);
        string tempPdfPath = Path.GetTempFileName();
        string tempWordPath = tempPdfPath + ".docx";

        try
        {
            using (var stream = new FileStream(tempPdfPath, FileMode.Create)) { await request.File.CopyToAsync(stream); }

            Spire.Pdf.PdfDocument pdfDoc = new Spire.Pdf.PdfDocument();
            pdfDoc.LoadFromFile(tempPdfPath);
            pdfDoc.SaveToFile(tempWordPath, Spire.Pdf.FileFormat.DOCX);

            if (!request.KeepOriginal)
            {
                Document doc = new Document();
                doc.LoadFromFile(tempWordPath);
                ApplyCustomFormatting(doc, request);
                doc.SaveToFile(tempWordPath, Spire.Doc.FileFormat.Docx);
            }

            return await File.ReadAllBytesAsync(tempWordPath);
        }
        finally
        {
            if (File.Exists(tempPdfPath)) File.Delete(tempPdfPath);
            if (File.Exists(tempWordPath)) File.Delete(tempWordPath);
        }
    }

    public async Task<byte[]> ConvertWordToPdfAsync(ConversionRequestDto request)
    {
        ValidateFile(request.File);
        string tempWordPath = Path.GetTempFileName() + ".docx";
        string tempPdfPath = tempWordPath + ".pdf";

        try
        {
            using (var stream = new FileStream(tempWordPath, FileMode.Create)) { await request.File.CopyToAsync(stream); }

            Document doc = new Document();
            doc.LoadFromFile(tempWordPath);

            if (!request.KeepOriginal)
            {
                ApplyCustomFormatting(doc, request);
            }

            doc.SaveToFile(tempPdfPath, Spire.Doc.FileFormat.PDF);
            return await File.ReadAllBytesAsync(tempPdfPath);
        }
        finally
        {
            if (File.Exists(tempWordPath)) File.Delete(tempWordPath);
            if (File.Exists(tempPdfPath)) File.Delete(tempPdfPath);
        }
    }

    private void ValidateFile(IFormFile file)
    {
        if (file == null || file.Length == 0) throw new ArgumentException("Iltimos, fayl yuklang.");
        if (file.Length > MaxFileSize) throw new ArgumentException("Fayl hajmi 100 MB dan oshmasligi kerak!");
    }

    private void ApplyCustomFormatting(Document doc, ConversionRequestDto request)
    {
        Color textColor = Color.Black;
        if (!string.IsNullOrEmpty(request.TextColorHex)) textColor = ColorTranslator.FromHtml(request.TextColorHex);

        foreach (Section section in doc.Sections)
        {
            foreach (Paragraph para in section.Paragraphs)
            {
                bool isHeading = para.StyleName.StartsWith("Heading") || para.StyleName.StartsWith("Sarlavha");
                foreach (DocumentObject obj in para.ChildObjects)
                {
                    if (obj is TextRange textRange)
                    {
                        if (!string.IsNullOrEmpty(request.FontFamily)) textRange.CharacterFormat.FontName = request.FontFamily;
                        if (!string.IsNullOrEmpty(request.TextColorHex)) textRange.CharacterFormat.TextColor = textColor;
                        if (isHeading && request.HeadingFontSize.HasValue) textRange.CharacterFormat.FontSize = request.HeadingFontSize.Value;
                    }
                }
            }
        }
    }
}