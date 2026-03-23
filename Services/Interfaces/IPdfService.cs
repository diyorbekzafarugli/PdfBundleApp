namespace PdfBundleApp.Services.Interfaces;

public interface IPdfService
{
    Task<string> GenerateBundlePdfAsync(Guid bundleId);
}
