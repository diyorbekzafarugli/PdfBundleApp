using PdfBundleApp.DTOs;

namespace PdfBundleApp.Services.Interfaces;

public interface IConverterService
{
    Task<byte[]> ConvertPdfToWordAsync(ConversionRequestDto request);
    Task<byte[]> ConvertWordToPdfAsync(ConversionRequestDto request);
}
