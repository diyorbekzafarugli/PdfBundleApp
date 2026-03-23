using Microsoft.AspNetCore.Mvc;
using PdfBundleApp.DTOs;
using PdfBundleApp.Services.Interfaces;

namespace PdfBundleApp.Controllers
{
    public class ConverterController : Controller
    {
        private readonly IConverterService _converterService;

        public ConverterController(IConverterService converterService)
        {
            _converterService = converterService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToWord([FromForm] ConversionRequestDto request)
        {
            try
            {
                var fileBytes = await _converterService.ConvertPdfToWordAsync(request);
                string fileName = $"Converted_{Path.GetFileNameWithoutExtension(request.File.FileName)}.docx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> ConvertWordToPdf([FromForm] ConversionRequestDto request)
        {
            try
            {
                var fileBytes = await _converterService.ConvertWordToPdfAsync(request);
                string fileName = $"Converted_{Path.GetFileNameWithoutExtension(request.File.FileName)}.pdf";
                return File(fileBytes, "application/pdf", fileName);
            }
            catch (Exception ex) { return BadRequest(new { success = false, message = ex.Message }); }
        }
    }
}