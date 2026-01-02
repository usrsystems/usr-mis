using BoldReports.Models.ReportViewer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace USR.Web.Services
{
    public static class Static
    {
        public static ExportSettings GetExportOptions()
        {
            var exportSettings = new ExportSettings
            {
                ExportOptions = BoldReports.ReportViewerEnums.ExportOptions.All /*& ~BoldReports.ReportViewerEnums.ExportOptions.Pdf */
                                & ~BoldReports.ReportViewerEnums.ExportOptions.Html
                                & ~BoldReports.ReportViewerEnums.ExportOptions.PPT
                                //  & ~BoldReports.ReportViewerEnums.ExportOptions.Word
                                & ~BoldReports.ReportViewerEnums.ExportOptions.XML
                                & ~BoldReports.ReportViewerEnums.ExportOptions.Pdf
            };
            return exportSettings;
        }
    }
}