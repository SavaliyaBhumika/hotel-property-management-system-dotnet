using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HiQPdf;
using LOCL.HIQ.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LOCL.HIQ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneratePdfController : ControllerBase
    {
        #region Convert HTML to Pdf 
        [HttpPost]
        [Route("ConverthtmltoPDF")]
        public async Task<ActionResult<ApiResult>> ConverthtmltoPDF(HtmlContentModel htmlString)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = "PDF not Convert Try Again."
                };

                byte[] pdfBuffer = null;

                HtmlToPdf htmlToPdfConverter = new HtmlToPdf();
                htmlToPdfConverter.BrowserWidth = 1200;
                //htmlToPdfConverter.SerialNumber = "OXFQaGld-X3VQW0tY-S0AAFwkZ-CBkLGQ0B-CwgZCggX-CAsXAAAA-AA==";
                htmlToPdfConverter.SerialNumber = "QQkoEBEl-Jw0oIzMg-Mzhwc29x-YXBhc2F4-eHZzYXJw-b3Bzb3h4-eHg=";
                htmlToPdfConverter.HtmlLoadedTimeout = 120;
                htmlToPdfConverter.Document.PageSize = PdfPageSize.A4;
                htmlToPdfConverter.Document.PageOrientation = PdfPageOrientation.Portrait;
                htmlToPdfConverter.Document.PdfStandard = PdfStandard.Pdf;
                htmlToPdfConverter.Document.Margins = new PdfMargins(10);
                htmlToPdfConverter.TriggerMode = ConversionTriggerMode.WaitTime;
                //htmlToPdfConverter.WaitBeforeConvert = 60;
                htmlToPdfConverter.Document.Header.Enabled = true;
                htmlToPdfConverter.Document.Header.Height = 25;
                htmlToPdfConverter.Document.Footer.Enabled = true;
                htmlToPdfConverter.Document.Footer.Height = 20;
                //htmlToPdfConverter.Document.Security.OpenPassword = Password;
                htmlToPdfConverter.Document.Security.AllowPrinting = true;
                htmlToPdfConverter.Document.Security.AllowCopyContent = true;
                //htmlToPdfConverter.Document.FontEmbedding = true;
                htmlToPdfConverter.ForceResourcesDownload = true;
                htmlToPdfConverter.RunJavaScript = true;

                float pdfPageWidth = 0;
                if (htmlToPdfConverter.Document.PageOrientation.ToString() == "Portrait")
                {
                    pdfPageWidth =
                    htmlToPdfConverter.Document.PageOrientation == PdfPageOrientation.Portrait ?
                    htmlToPdfConverter.Document.PageSize.Width : htmlToPdfConverter.Document.PageSize.Height;
                }
                else if (htmlToPdfConverter.Document.PageOrientation.ToString() == "Landscape")
                {
                    pdfPageWidth =
                    htmlToPdfConverter.Document.PageOrientation == PdfPageOrientation.Landscape ?
                    htmlToPdfConverter.Document.PageSize.Width : htmlToPdfConverter.Document.PageSize.Height;
                }

                float footerWidth = pdfPageWidth - htmlToPdfConverter.Document.Margins.Right;
                float footerHeight = htmlToPdfConverter.Document.Footer.Height;

                float HeaderWidth = pdfPageWidth;

                //Font pageNumberingFont = new Font(new FontFamily("Verdana"), 8, GraphicsUnit.Point);
                //PdfText pageNumberingText = new PdfText(5, footerHeight - 12, "Page {CrtPage} of {PageCount}", pageNumberingFont);
                //pageNumberingText.HorizontalAlign = PdfTextHAlign.Center;
                //htmlToPdfConverter.Document.Footer.Layout(pageNumberingText);

                htmlToPdfConverter.Document.FontEmbedding = true;

                pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlString.HtmlContent, "");

                //System.IO.File.WriteAllBytes(@"D:/hiq.pdf", pdfBuffer);
                if (pdfBuffer != null) {
                    result.Data = pdfBuffer;
                    result.Success = true;
                    result.Message = "PDF Generate Successfully";
                }

                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", "Internal Server Error", ex.Message));
            }
        }
        #endregion

    }
}