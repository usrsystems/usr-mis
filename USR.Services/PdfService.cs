

using DinkToPdf;
using DinkToPdf.Contracts;

namespace USR.Services
{
    public interface IPdfService
    {
        byte[] Convert(string htmlContent, Orientation? orientation = Orientation.Landscape, PaperKind? pk = PaperKind.A3);
    }

    public class PdfService : IPdfService
    {
        private readonly IConverter _converter;

        public PdfService(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] Convert(string htmlContent, Orientation? orientation = Orientation.Landscape, PaperKind? pk = PaperKind.A4)
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                     ColorMode = ColorMode.Color,
                     Orientation =orientation ?? Orientation.Landscape,
                     PageOffset = 0,
                     PaperSize = pk ?? PaperKind.A3,
                     Margins = new MarginSettings()
                     {
                         Top = 1.0,
                         Bottom = 1.0,
                         Left = 0.75,
                         Right = 0.75,
                         Unit = Unit.Centimeters
                     }
                 },
                Objects = {
                     new ObjectSettings {
                         HtmlContent = htmlContent,
                         PagesCount = true,
                         WebSettings = { DefaultEncoding = "utf-8" },
                         //  HeaderSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Line = false,  },
                         FooterSettings = { FontSize = 7, Right = "Page [page] of [toPage]",   Line = true, Spacing = 0.3},
                     },
                 }
            };

            byte[] pdf = _converter.Convert(doc);
            return pdf;


        }

    }
}
