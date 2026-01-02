using ICSharpCode.SharpZipLib.Zip;

namespace USR.Services;
public interface IExportService
{
    Task<byte[]> ExportToPDF(string url, string reportTitle, string paperKind = "A3", bool showFooter = true, Orientation or = Orientation.Portrait);
    Task<byte[]> ExportPageToPdf<T>(ReportGenerateViewModel<T> model);
    FileStreamResult ExportToExcel(IEnumerable<object> list, string fileName);
    FileStreamResult ExportToExcel(DataTable dataTable, string fileName);
    FileStreamResult ExportToExcel<T>(List<T> list, string fileName, List<DownloadTrack> downloader);
    Task<byte[]> ExportViewToPdf<T>(ReportGenerateViewModel<T> model, string path);
    string GetQueryString(object obj);
    void CreateZipFile(string sourceFilePath, string zipFilePath, string password = null, string entryName = null);
    Task<bool> CreateZipAsync(string sourceFilePath, string zipFilePath, string password, string entryName = null);
    Task ExportHtmlStringToPdf(string html, string path);
    Task<string> CreateRazorPageHtmlAsync<T>(T model, string path);
}

public class ExportService : IExportService
{
    private readonly IRazorViewRenderer _razorViewRenderer;
    private readonly IPdfService _pdfService;
    private readonly IFileService _fileService;
    public ExportService(IRazorViewRenderer razorViewRenderer, IPdfService pdfService, IFileService fileService)
    {
        _razorViewRenderer = razorViewRenderer;
        _pdfService = pdfService;
        _fileService = fileService;
    }

    public async Task<byte[]> ExportToPDF(string url, string reportTitle, string paperKind = "A3", bool showFooter = true, Orientation or = Orientation.Portrait)
    {
        try
        {
            PaperKind pk = GetPaperKind(paperKind);
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(url);
            var client = new RestClient(httpClient);
            var request = new RestRequest
            {
                Method = Method.Get,
                OnBeforeDeserialization = response =>
                {
                    Encoding encoding = Encoding.GetEncoding("UTF-8");
                    response.Content = encoding.GetString(response.RawBytes);
                }
            };
            var response = await client.ExecuteAsync(request);
            var htmlInput = response.Content.Replace(@"\n", "").Replace(@"\r", "");
            byte[] pdf = _pdfService.Convert(htmlContent: htmlInput, or, pk: pk);
            return pdf;
        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
            return null;
        }
    }
    public async Task<byte[]> ExportPageToPdf<T>(ReportGenerateViewModel<T> model)
    {
        byte[] pdf = null;
        try
        {
            model.Url = model.Url.Replace("//pdfexport", "/pdfexport");
            model.Url = model.Url.Replace("//export", "/export");

            if (model.Method == "POST" || string.IsNullOrEmpty(model.Method))
            {
                var client = new RestClient(model.Url);
                RestRequest request = new RestRequest(model.Url, Method.Post);
                request.AddBody(model);
                var restResponse = await client.PostAsync(request);

                pdf = _pdfService.Convert(restResponse.Content, pk: model.PaperKind, orientation: model.PageOrientation);
            }
            else if (model.Method == "GET")
            {
                var client = new RestClient(model.Url);
                RestRequest request = new RestRequest(model.Url);
                var restResponse = client.Get(request);
                pdf = _pdfService.Convert(restResponse.Content, pk: model.PaperKind,
                    orientation: model.PageOrientation);
            }
        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
        }

        return pdf;
    }

    public FileStreamResult ExportToExcel<T>(ReportGenerateViewModel<T> model, string fileName)
    {
        var wb = new XLWorkbook();
        var worksheetName = fileName;
        if (worksheetName.Length > 23)
            worksheetName = worksheetName.Substring(0, 25) + "...";
        var ws = wb.Worksheets.Add(worksheetName);
        fileName = fileName + ".xlsx";
        ws.Columns().AdjustToContents();
        var xlTable = ws.Tables.FirstOrDefault();
        if (xlTable != null) xlTable.ShowAutoFilter = false;
        // return wb.Deliver(fileName);
        return ReturnFile(wb, fileName);
    }

    private string EnsureFileExtension(string fileName)
    {
        return fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? fileName : fileName + ".xlsx";
    }


    private FileStreamResult ReturnFile(XLWorkbook wb, string fileName)
    {
        fileName = EnsureFileExtension(fileName);
        var stream = new MemoryStream();
        wb.SaveAs(stream);
        stream.Position = 0;
        return new FileStreamResult(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = fileName
        };
    }
    public FileStreamResult ExportToExcel(IEnumerable<object> list, string fileName)
    {
        var wb = new XLWorkbook();
        // Add all DataTables in the DataSet as a worksheets
        var ds = new DataSet();
        var worksheetName = fileName;
        if (worksheetName.Length > 23)
            worksheetName = worksheetName.Substring(0, 25) + "...";
        var ws = wb.Worksheets.Add(worksheetName);
        fileName = fileName + ".xlsx";
        ws.Cell(1, 1).InsertTable(list);
        ws.Columns().AdjustToContents();
        var xlTable = ws.Tables.FirstOrDefault();
        if (xlTable != null) xlTable.ShowAutoFilter = false;
        return ReturnFile(wb, fileName);
    }
    public FileStreamResult ExportToExcel<T>(List<T> list, string fileName, List<DownloadTrack> downloader)
    {
        var wb = new XLWorkbook();
        var worksheetName = fileName;
        if (worksheetName.Length > 23)
            worksheetName = worksheetName.Substring(0, 25) + "...";
        var ws = wb.Worksheets.Add(worksheetName);
        fileName = fileName + ".xlsx";
        ws.Cell(1, 1).InsertTable(list);

        ws.Columns().AdjustToContents();
        var xlTable = ws.Tables.FirstOrDefault();
        if (xlTable != null) xlTable.ShowAutoFilter = false;
        _ = ws.Cell(ws.LastRowUsed()!.RowNumber() + 2, 2).InsertTable(downloader);
        return ReturnFile(wb, fileName);
    }

    public FileStreamResult ExportToExcel(DataTable dataTable, string fileName)
    {
        var wb = new XLWorkbook();
        var worksheetName = fileName.Length > 31 ? fileName.Substring(0, 31) : fileName;
        var ws = wb.Worksheets.Add(worksheetName);
        ws.Cell(1, 1).InsertTable(dataTable);
        ws.Columns().AdjustToContents();
        var xlTable = ws.Tables.FirstOrDefault();
        if (xlTable != null)
        {
            xlTable.ShowAutoFilter = false;
        }
        var memoryStream = new MemoryStream();
        wb.SaveAs(memoryStream);
        memoryStream.Position = 0;
        return new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = fileName + ".xlsx"
        };
    }



    public string GetQueryString(object obj)
    {
        var properties = from p in obj.GetType().GetProperties()
                         where p.GetValue(obj, null) != null
                         select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

        return String.Join("&", properties.ToArray());
    }


    public async Task<string> CreateRazorPageHtmlAsync<T>(T model, string path)
    {
        var viewString = "";
        try
        {
            viewString = await _razorViewRenderer.RenderViewToStringAsync(path, model);
        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
        }
        return viewString;
    }

    public async Task ExportHtmlStringToPdf(string html, string path)
    {

        try
        {
            await _fileService.SaveFileAsync(html, path);

        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
        }
        return;
    }

    public async Task<byte[]> ExportViewToPdf<T>(ReportGenerateViewModel<T> model, string path)
    {
        byte[] pdf = null;
        try
        {
            var restResponse = await CreateRazorPageHtmlAsync(model, path);
            pdf = _pdfService.Convert(restResponse, pk: model.PaperKind, orientation: model.PageOrientation);
        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
        }
        return pdf;
    }

    private PaperKind GetPaperKind(string paperKind)
    {
        PaperKind pk = PaperKind.Custom;
        if (paperKind == "Custom") pk = PaperKind.Custom;
        if (paperKind == "Letter") pk = PaperKind.Letter;
        if (paperKind == "LetterSmall") pk = PaperKind.LetterSmall;
        if (paperKind == "Tabloid") pk = PaperKind.Tabloid;
        if (paperKind == "Ledger") pk = PaperKind.Ledger;
        if (paperKind == "Legal") pk = PaperKind.Legal;
        if (paperKind == "Statement") pk = PaperKind.Statement;
        if (paperKind == "Executive") pk = PaperKind.Executive;
        if (paperKind == "A3") pk = PaperKind.A3;
        if (paperKind == "A4") pk = PaperKind.A4;
        if (paperKind == "A4Small") pk = PaperKind.A4Small;
        if (paperKind == "A5") pk = PaperKind.A5;
        if (paperKind == "B4") pk = PaperKind.B4;
        if (paperKind == "B5") pk = PaperKind.B5;
        if (paperKind == "Folio") pk = PaperKind.Folio;
        if (paperKind == "Quarto") pk = PaperKind.Quarto;
        if (paperKind == "Standard10x14") pk = PaperKind.Standard10x14;
        if (paperKind == "Standard11x17") pk = PaperKind.Standard11x17;
        if (paperKind == "Note") pk = PaperKind.Note;
        if (paperKind == "Number9Envelope") pk = PaperKind.Number9Envelope;
        if (paperKind == "Number10Envelope") pk = PaperKind.Number10Envelope;
        if (paperKind == "Number11Envelope") pk = PaperKind.Number11Envelope;
        if (paperKind == "Number12Envelope") pk = PaperKind.Number12Envelope;
        if (paperKind == "Number14Envelope") pk = PaperKind.Number14Envelope;
        if (paperKind == "CSheet") pk = PaperKind.CSheet;
        if (paperKind == "DSheet") pk = PaperKind.DSheet;
        if (paperKind == "ESheet") pk = PaperKind.ESheet;
        if (paperKind == "DLEnvelope") pk = PaperKind.DLEnvelope;
        if (paperKind == "C5Envelope") pk = PaperKind.C5Envelope;
        if (paperKind == "C3Envelope") pk = PaperKind.C3Envelope;
        if (paperKind == "C4Envelope") pk = PaperKind.C4Envelope;
        if (paperKind == "C6Envelope") pk = PaperKind.C6Envelope;
        if (paperKind == "C65Envelope") pk = PaperKind.C65Envelope;
        if (paperKind == "B4Envelope") pk = PaperKind.B4Envelope;
        if (paperKind == "B5Envelope") pk = PaperKind.B5Envelope;
        if (paperKind == "B6Envelope") pk = PaperKind.B6Envelope;
        if (paperKind == "ItalyEnvelope") pk = PaperKind.ItalyEnvelope;
        if (paperKind == "MonarchEnvelope") pk = PaperKind.MonarchEnvelope;
        if (paperKind == "PersonalEnvelope") pk = PaperKind.PersonalEnvelope;
        if (paperKind == "USStandardFanfold") pk = PaperKind.USStandardFanfold;
        if (paperKind == "GermanStandardFanfold") pk = PaperKind.GermanStandardFanfold;
        if (paperKind == "GermanLegalFanfold") pk = PaperKind.GermanLegalFanfold;
        if (paperKind == "IsoB4") pk = PaperKind.IsoB4;
        if (paperKind == "JapanesePostcard") pk = PaperKind.JapanesePostcard;
        if (paperKind == "Standard9x11") pk = PaperKind.Standard9x11;
        if (paperKind == "Standard10x11") pk = PaperKind.Standard10x11;
        if (paperKind == "Standard15x11") pk = PaperKind.Standard15x11;
        if (paperKind == "InviteEnvelope") pk = PaperKind.InviteEnvelope;
        if (paperKind == "LetterExtra") pk = PaperKind.LetterExtra;
        if (paperKind == "LegalExtra") pk = PaperKind.LegalExtra;
        if (paperKind == "TabloidExtra") pk = PaperKind.TabloidExtra;
        if (paperKind == "A4Extra") pk = PaperKind.A4Extra;
        if (paperKind == "LetterTransverse") pk = PaperKind.LetterTransverse;
        if (paperKind == "A4Transverse") pk = PaperKind.A4Transverse;
        if (paperKind == "LetterExtraTransverse") pk = PaperKind.LetterExtraTransverse;
        if (paperKind == "APlus") pk = PaperKind.APlus;
        if (paperKind == "BPlus") pk = PaperKind.BPlus;
        if (paperKind == "LetterPlus") pk = PaperKind.LetterPlus;
        if (paperKind == "A4Plus") pk = PaperKind.A4Plus;
        if (paperKind == "A5Transverse") pk = PaperKind.A5Transverse;
        if (paperKind == "B5Transverse") pk = PaperKind.B5Transverse;
        if (paperKind == "A3Extra") pk = PaperKind.A3Extra;
        if (paperKind == "A5Extra") pk = PaperKind.A5Extra;
        if (paperKind == "B5Extra") pk = PaperKind.B5Extra;
        if (paperKind == "A2") pk = PaperKind.A2;
        if (paperKind == "A3Transverse") pk = PaperKind.A3Transverse;
        if (paperKind == "A3ExtraTransverse") pk = PaperKind.A3ExtraTransverse;
        if (paperKind == "JapaneseDoublePostcard") pk = PaperKind.JapaneseDoublePostcard;
        if (paperKind == "A6") pk = PaperKind.A6;
        if (paperKind == "JapaneseEnvelopeKakuNumber2") pk = PaperKind.JapaneseEnvelopeKakuNumber2;
        if (paperKind == "JapaneseEnvelopeKakuNumber3") pk = PaperKind.JapaneseEnvelopeKakuNumber3;
        if (paperKind == "JapaneseEnvelopeChouNumber3") pk = PaperKind.JapaneseEnvelopeChouNumber3;
        if (paperKind == "JapaneseEnvelopeChouNumber4") pk = PaperKind.JapaneseEnvelopeChouNumber4;
        if (paperKind == "LetterRotated") pk = PaperKind.LetterRotated;
        if (paperKind == "A3Rotated") pk = PaperKind.A3Rotated;
        if (paperKind == "A4Rotated") pk = PaperKind.A4Rotated;
        if (paperKind == "A5Rotated") pk = PaperKind.A5Rotated;
        if (paperKind == "B4JisRotated") pk = PaperKind.B4JisRotated;
        if (paperKind == "B5JisRotated") pk = PaperKind.B5JisRotated;
        if (paperKind == "JapanesePostcardRotated") pk = PaperKind.JapanesePostcardRotated;
        if (paperKind == "JapaneseDoublePostcardRotated") pk = PaperKind.JapaneseDoublePostcardRotated;
        if (paperKind == "A6Rotated") pk = PaperKind.A6Rotated;
        if (paperKind == "JapaneseEnvelopeKakuNumber2Rotated") pk = PaperKind.JapaneseEnvelopeKakuNumber2Rotated;
        if (paperKind == "JapaneseEnvelopeKakuNumber3Rotated") pk = PaperKind.JapaneseEnvelopeKakuNumber3Rotated;
        if (paperKind == "JapaneseEnvelopeChouNumber3Rotated") pk = PaperKind.JapaneseEnvelopeChouNumber3Rotated;
        if (paperKind == "JapaneseEnvelopeChouNumber4Rotated") pk = PaperKind.JapaneseEnvelopeChouNumber4Rotated;
        if (paperKind == "B6Jis") pk = PaperKind.B6Jis;
        if (paperKind == "B6JisRotated") pk = PaperKind.B6JisRotated;
        if (paperKind == "Standard12x11") pk = PaperKind.Standard12x11;
        if (paperKind == "JapaneseEnvelopeYouNumber4") pk = PaperKind.JapaneseEnvelopeYouNumber4;
        if (paperKind == "JapaneseEnvelopeYouNumber4Rotated") pk = PaperKind.JapaneseEnvelopeYouNumber4Rotated;
        if (paperKind == "Prc16K") pk = PaperKind.Prc16K;
        if (paperKind == "Prc32K") pk = PaperKind.Prc32K;
        if (paperKind == "Prc32KBig") pk = PaperKind.Prc32KBig;
        if (paperKind == "PrcEnvelopeNumber1") pk = PaperKind.PrcEnvelopeNumber1;
        if (paperKind == "PrcEnvelopeNumber2") pk = PaperKind.PrcEnvelopeNumber2;
        if (paperKind == "PrcEnvelopeNumber3") pk = PaperKind.PrcEnvelopeNumber3;
        if (paperKind == "PrcEnvelopeNumber4") pk = PaperKind.PrcEnvelopeNumber4;
        if (paperKind == "PrcEnvelopeNumber5") pk = PaperKind.PrcEnvelopeNumber5;
        if (paperKind == "PrcEnvelopeNumber6") pk = PaperKind.PrcEnvelopeNumber6;
        if (paperKind == "PrcEnvelopeNumber7") pk = PaperKind.PrcEnvelopeNumber7;
        if (paperKind == "PrcEnvelopeNumber8") pk = PaperKind.PrcEnvelopeNumber8;
        if (paperKind == "PrcEnvelopeNumber9") pk = PaperKind.PrcEnvelopeNumber9;
        if (paperKind == "PrcEnvelopeNumber10") pk = PaperKind.PrcEnvelopeNumber10;
        if (paperKind == "Prc16KRotated") pk = PaperKind.Prc16KRotated;
        if (paperKind == "Prc32KRotated") pk = PaperKind.Prc32KRotated;
        if (paperKind == "Prc32KBigRotated") pk = PaperKind.Prc32KBigRotated;
        if (paperKind == "PrcEnvelopeNumber1Rotated") pk = PaperKind.PrcEnvelopeNumber1Rotated;
        if (paperKind == "PrcEnvelopeNumber2Rotated") pk = PaperKind.PrcEnvelopeNumber2Rotated;
        if (paperKind == "PrcEnvelopeNumber3Rotated") pk = PaperKind.PrcEnvelopeNumber3Rotated;
        if (paperKind == "PrcEnvelopeNumber4Rotated") pk = PaperKind.PrcEnvelopeNumber4Rotated;
        if (paperKind == "PrcEnvelopeNumber5Rotated") pk = PaperKind.PrcEnvelopeNumber5Rotated;
        if (paperKind == "PrcEnvelopeNumber6Rotated") pk = PaperKind.PrcEnvelopeNumber6Rotated;
        if (paperKind == "PrcEnvelopeNumber7Rotated") pk = PaperKind.PrcEnvelopeNumber7Rotated;
        if (paperKind == "PrcEnvelopeNumber8Rotated") pk = PaperKind.PrcEnvelopeNumber8Rotated;
        if (paperKind == "PrcEnvelopeNumber9Rotated") pk = PaperKind.PrcEnvelopeNumber9Rotated;
        if (paperKind == "PrcEnvelopeNumber10Rotated") pk = PaperKind.PrcEnvelopeNumber10Rotated;
        return pk;
    }


    /// <summary>
    /// Creates a password-protected ZIP file containing a single file.
    /// </summary>
    /// <param name="sourceFilePath">Path to the file to be zipped.</param>
    /// <param name="zipFilePath">Path to the output ZIP file.</param>
    /// <param name="password">Password to secure the ZIP file.</param>
    /// <param name="entryName">Optional name for the file inside the ZIP. If null, uses the source file name.</param>
    public void CreateZipFile(string sourceFilePath, string zipFilePath, string password = null, string entryName = null)
    {
        if (!File.Exists(sourceFilePath))
            throw new FileNotFoundException("Source file not found.", sourceFilePath);

        entryName ??= Path.GetFileName(sourceFilePath);

        using (FileStream fsOut = File.Create(zipFilePath))
        using (ZipOutputStream zipStream = new ZipOutputStream(fsOut))
        {
            zipStream.SetLevel(3); // Compression level (0-9)
            if (!string.IsNullOrEmpty(password))
                zipStream.Password = password;

            ZipEntry newEntry = new ZipEntry(entryName)
            {
                DateTime = File.GetLastWriteTime(sourceFilePath),
                Size = new FileInfo(sourceFilePath).Length
            };

            zipStream.PutNextEntry(newEntry);

            byte[] buffer = new byte[4096];
            using (FileStream fsInput = File.OpenRead(sourceFilePath))
            {
                int sourceBytes;
                do
                {
                    sourceBytes = fsInput.Read(buffer, 0, buffer.Length);
                    zipStream.Write(buffer, 0, sourceBytes);
                } while (sourceBytes > 0);
            }

            zipStream.CloseEntry();
        }
    }

    public async Task<bool> CreateZipAsync(string sourceFilePath, string zipFilePath, string password, string entryName = null)
    {
        try
        {
            if (!File.Exists(sourceFilePath))
                return false;

            entryName ??= Path.GetFileName(sourceFilePath);

            using (FileStream fsOut = File.Create(zipFilePath))
            using (ZipOutputStream zipStream = new ZipOutputStream(fsOut))
            {
                zipStream.SetLevel(3); // Compression level (0-9)
                zipStream.Password = password;

                ZipEntry newEntry = new ZipEntry(entryName)
                {
                    DateTime = File.GetLastWriteTime(sourceFilePath),
                    Size = new FileInfo(sourceFilePath).Length
                };

                zipStream.PutNextEntry(newEntry);

                byte[] buffer = new byte[8192];
                using (FileStream fsInput = new FileStream(
                           sourceFilePath,
                           FileMode.Open,
                           FileAccess.Read,
                           FileShare.Read,
                           bufferSize: 8192,
                           useAsync: true))
                {
                    int bytesRead;
                    while ((bytesRead = await fsInput.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        // SharpZipLib's Write is still synchronous.
                        zipStream.Write(buffer, 0, bytesRead);
                    }
                }

                zipStream.CloseEntry();
            }

            return true;
        }
        catch (Exception)
        {
            // You can log the exception here if needed
            return false;
        }
    }

}