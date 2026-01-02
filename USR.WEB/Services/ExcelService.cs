using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Runtime.InteropServices;

namespace USR.Services
{
    public interface IExcelService
    {
        DataTable ToDataTable<T>(IEnumerable<T> data);

        StateViewModel<DataTable> ImportToDataTable(string filePath, int? startRow = 1);

        StateViewModel<List<string>> GetExcelColumns(string filePath, int? startRow = 1);
        StateViewModel<List<string>> GetExcelColumns(string filePath, int? worksheetId = 0, int? startRow = 1);

        StateViewModel<List<string>> GetExcelColumnsv8(string filePath, int? worksheetId = 0, int? startRow = 1);

        StateViewModel<List<string>> GetExcelColumnsv8(string filePath, int? startRow = 1);
        StateViewModel<DataTable> ExcelToDataTable(string filePath, int? startRow = 1);
        StateViewModel<DataTable> ExcelToDataTable(string filePath, string worksheet, int? startRow = 1);

        StateViewModel<DataTable> ExcelToDataTablev8(string filePath, string worksheet, int? startRow = 1);


        StateViewModel<List<string>> GetExcelWorksheets(string filePath);
        StateViewModel<List<string>> GetExcelWorksheetsv8(string filePath);
        


        DataTable ConvertCsVtoDataTable(string strFilePath);

        string Shuffle();

        string GetPath(string directoryName = "");

        DataTable ToDataTable2<T>(List<T> items);

        int?[] StripEmptyValues(int?[] input);

        StateViewModel<byte[]> DataTableToExcel(DataTable dsResults, string workBookName);

        DataTable ToDataTable<T>(List<T> items);

        StateViewModel<DataTable> ConvertListToDataTable(List<string[]> list);
    }

    public class ExcelService : IExcelService
    {
        public readonly IConfiguration _config;
        // Fix for CS0200: Property or indexer 'ExcelPackage.License' cannot be assigned to -- it is read only
        // The `ExcelPackage.License` property is read-only and cannot be assigned directly. Instead, use the `SetNonCommercialPersonal` or other appropriate methods provided by the `EPPlusLicense` class.

        public ExcelService(IConfiguration config)
        {
            ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            _config = config;
        }

        public int?[] StripEmptyValues(int?[] input)
        {
            try
            {
                if (input == null || input?.Length == 0)
                    return null;
                var first = input[0];
                if (first < 1 || first == null)
                    return null;

                return input;
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                return null;
            }
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        public StateViewModel<List<string>> GetExcelWorksheetsv8(string filePath)
        {
            var state = new StateViewModel<List<string>>();
            List<string> sheets = new List<string>();

            var fi = new FileInfo(filePath);
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                var worksheets = xlPackage.Workbook.Worksheets;
                foreach (var worksheet in worksheets)
                {
                    sheets.Add(worksheet.Name);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = sheets;
            }

            return state;
        }

        public StateViewModel<List<string>> GetExcelColumnsv8(string filePath, int? startRow = 1)
        {
            var state = new StateViewModel<List<string>>();
            List<string> columns = new List<string>();
            var fi = new FileInfo(filePath);
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[0];
                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }

                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    columns.Add(firstRowCell.Text);
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = columns;
            }
            return state;
        }

        public StateViewModel<DataTable> ConvertListToDataTable(List<string[]> list)
        {
            StateViewModel<DataTable> _state = new StateViewModel<DataTable>();
            DataTable table = new DataTable();
            try
            {// New table.
             // Get max columns.
                int columns = 0;
                foreach (var array in list)
                {
                    if (array.Length > columns)
                    {
                        columns = array.Length;
                    }
                }

                // Add columns.
                for (int i = 0; i < columns; i++)
                {
                    table.Columns.Add();
                }

                // Add rows.
                foreach (var array in list)
                {
                    table.Rows.Add(array);
                }

                _state.Data = table;
            }
            catch (Exception ee)
            {
                _state.Code = 500;
                _state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return _state;
            }

            return _state;
        }

        public StateViewModel<byte[]> DataTableToExcel(DataTable dsResults, string workBookName)
        {
            ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
            StateViewModel<byte[]> _state = new StateViewModel<byte[]>();
            try
            {
                byte[] fileContents;
                try
                {

                    ExcelPackage excel = new ExcelPackage();
                    var ws = excel.Workbook.Worksheets.Add(workBookName);
                    excel.Workbook.Protection.LockStructure = false;
                    ws.Protection.IsProtected = false;
                    ws.Cells["A1"].LoadFromDataTable(dsResults, true);
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#E5E3E3");
                    using (var range = ws.Cells[2, 1, dsResults.Rows.Count + 1, dsResults.Columns.Count])  //Address "A1:A5"
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(colFromHex);

                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    using (var range = ws.Cells[1, 1, 1, dsResults.Columns.Count])  //Address "A1:A5"
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.Black);
                        range.Style.Font.Color.SetColor(Color.White);
                    }

                    for (int col = 1; col <= dsResults.Columns.Count; col++)
                    {
                        ws.Column(col).AutoFit(0);
                    }

                    fileContents = excel.GetAsByteArray();

                    if (fileContents == null || fileContents.Length == 0)
                    {
                        _state.Code = 500;
                        _state.Msg = "Nothing to show!";

                        return _state;
                    }
                }
                catch (SEHException ee)
                {
                    _state.Code = 500;
                    _state.Msg = ee.Message;
                    ElmahExtensions.RaiseError(ee);
                    return _state;
                }
                catch (Exception ee)
                {
                    _state.Code = 500;
                    _state.Msg = ee.Message;
                    ElmahExtensions.RaiseError(ee);
                    return _state;
                }

                if (dsResults != null)
                {
                    _state.Code = 200;
                    _state.Msg = "Success";
                    _state.Data = fileContents;
                }
                else
                {
                    _state.Code = 300;
                    _state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                _state.Code = 500;
                _state.Msg = msg.Message;
                ElmahExtensions.RaiseError(msg);
            }

            return _state;
        }

        public DataTable ToDataTable<T>(IEnumerable<T> data)
        {
            var propertyInfos = typeof(T).GetProperties();
            var table = new DataTable();

            foreach (var property in propertyInfos)
            {
                table.Columns.Add(property.Name);
            }

            foreach (var item in data)
            {
                var newRow = table.NewRow();
                var column = 0;

                foreach (var property in propertyInfos)
                {
                    var value = property.PropertyType.IsEnum
                                    ? Convert.ChangeType(property.GetValue(item, null),
                                        Enum.GetUnderlyingType(property.PropertyType))
                                    : property.GetValue(item, null);

                    newRow[column] = value;

                    column++;
                }

                table.Rows.Add(newRow);
            }

            return table;
        }

        public StateViewModel<DataTable> ImportToDataTable(string filePath, int? startRow = 1)
        {
            var state = new StateViewModel<DataTable>();
            var dt = new DataTable();
            var fi = new FileInfo(filePath);
            // Check if the file exists
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");

                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                if (xlPackage == null) throw new ArgumentNullException(nameof(xlPackage));
                var worksheet = xlPackage.Workbook.Worksheets[0];

                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    dt.Columns.Add(firstRowCell.Text);

                startRow = startRow + 1;
                // place all the data into DataTable
                for (var row = startRow ?? 1; row <= endCell.Row; row++)
                {
                    var dr = dt.NewRow();
                    var x = 0;
                    for (var col = startCell.Column; col <= endCell.Column; col++)
                    {
                        dr[x++] = worksheet.Cells[row, col].Value;
                    }

                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;

                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            state.Code = 200;

            state.Msg = "Success";

            state.Data = dt;

            return state;
        }

        public StateViewModel<DataTable> ImportToDataTable(int uniqueId, string filePath, int? startRow = 1)
        {
            var state = new StateViewModel<DataTable>();
            var dt = new DataTable();
            var fi = new FileInfo(filePath);
            // Check if the file exists
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using (var xlPackage = new ExcelPackage(fi))
                {
                    // get the first worksheet in the workbook
                    var worksheet = xlPackage.Workbook.Worksheets[0];

                    // Fetch the WorkSheet size
                    var startCell = worksheet.Dimension.Start;
                    var endCell = worksheet.Dimension.End;

                    foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                        dt.Columns.Add(firstRowCell.Text);

                    startRow = startRow + 1;
                    // place all the data into DataTable
                    for (var row = startRow ?? 1; row <= endCell.Row; row++)
                    {
                        var dr = dt.NewRow();
                        var x = 0;
                        for (var col = startCell.Column; col <= endCell.Column; col++)
                        {
                            dr[x++] = worksheet.Cells[row, col].Value;
                        }

                        dt.Rows.Add(dr);
                    }
                }

                //  var headerId = new DataColumn("HeaderID", typeof(Int16)) { DefaultValue = uniqueId };
                //  dt.Columns.Add(headerId);
            }
            catch (Exception ee)
            {
                state.Code = 500;

                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            //return dt;
            state.Code = 200;

            state.Msg = "Success";

            state.Data = dt;

            return state;
        }

        public StateViewModel<List<string>> GetExcelColumns(string filePath, int? startRow = 1)
        {
            var state = new StateViewModel<List<string>>();
            List<string> columns = new List<string>();
            var fi = new FileInfo(filePath);
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);

                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[0];
                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }

                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    columns.Add(firstRowCell.Text);
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = columns;
            }
            return state;

        }

        
        public StateViewModel<List<string>> GetExcelColumns(string filePath, int? workSheetId = 0, int? startRow = 1)
        {
            var state = new StateViewModel<List<string>>();
            List<string> columns = new List<string>();
            var fi = new FileInfo(filePath);
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);

                //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[workSheetId.Value];
                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }

                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    columns.Add(firstRowCell.Text);
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = columns;
            }
            return state;
        }



        public StateViewModel<List<string>> GetExcelColumnsv8(string filePath, int? workSheetId = 0, int? startRow = 1)
        {
            var state = new StateViewModel<List<string>>();
            List<string> columns = new List<string>();
            var fi = new FileInfo(filePath);
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);

                //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[workSheetId.Value];
                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }

                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    columns.Add(firstRowCell.Text);
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = columns;
            }
            return state;
        }



        public StateViewModel<DataTable> ExcelToDataTable(string filePath, string worksheetName, int? startRow = 1)
        {
            var state = new StateViewModel<DataTable>();
            var dt = new DataTable();
            var fi = new FileInfo(filePath);
            // Check if the file exists
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);

                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[worksheetName];

                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }


                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    dt.Columns.Add(firstRowCell.Text);

                startRow = startRow + 1;
                // place all the data into DataTable
                for (var row = startRow ?? 1; row <= endCell.Row; row++)
                {
                    var cellRange = worksheet.Cells[row, startCell.Column, row, startCell.Column];
                    if (cellRange.All(c => c.Value == null || c.Value == ""))
                        continue;
                    var dr = dt.NewRow();
                    var x = 0;
                    for (var col = startCell.Column; col <= endCell.Column; col++)
                    {
                        dr[x++] = worksheet.Cells[row, col].Value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = dt;
            }

            return state;
        }


        public StateViewModel<DataTable> ExcelToDataTablev8(string filePath, string worksheetName, int? startRow = 1)
        {
            var state = new StateViewModel<DataTable>();
            var dt = new DataTable();
            var fi = new FileInfo(filePath);
            // Check if the file exists
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[worksheetName];

                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }


                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    dt.Columns.Add(firstRowCell.Text);

                startRow = startRow + 1;
                // place all the data into DataTable
                for (var row = startRow ?? 1; row <= endCell.Row; row++)
                {
                    var cellRange = worksheet.Cells[row, startCell.Column, row, startCell.Column];
                    if (cellRange.All(c => c.Value == null || c.Value == ""))
                        continue;
                    var dr = dt.NewRow();
                    var x = 0;
                    for (var col = startCell.Column; col <= endCell.Column; col++)
                    {
                        dr[x++] = worksheet.Cells[row, col].Value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = dt;
            }

            return state;
        }

        // Fix for CS0246: The type or namespace name 'EPPlusLicenseContext' could not be found (are you missing a using directive or an assembly reference?)
        // The type `EPPlusLicenseContext` does not exist. This line is unnecessary and should be removed.

        [Obsolete]
        public StateViewModel<List<string>> GetExcelWorksheets(string filePath)
        {
            var state = new StateViewModel<List<string>>();
            List<string> sheets = new List<string>();

            var fi = new FileInfo(filePath);
            try
            {
                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                var worksheets = xlPackage.Workbook.Worksheets;
                foreach (var worksheet in worksheets)
                {
                    sheets.Add(worksheet.Name);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = sheets;
            }

            return state;
        }

   

        public StateViewModel<DataTable> ExcelToDataTable(string filePath, int? startRow = 1)
        {
            var state = new StateViewModel<DataTable>();
            var dt = new DataTable();
            var fi = new FileInfo(filePath);
            // Check if the file exists
            try
            {
                if (!fi.Exists)
                    throw new Exception("File " + filePath + " Does Not Exists");
                //dt = ConvertCSVtoDataTable(FilePath);

                ExcelPackage.License.SetNonCommercialPersonal("SystemsDeveloper");
                using var xlPackage = new ExcelPackage(fi);
                // get the first worksheet in the workbook
                var worksheet = xlPackage.Workbook.Worksheets[0];
                if (worksheet.Protection.IsProtected)
                {
                    // You can unprotect the worksheet if you have the password
                    worksheet.Protection.SetPassword(_config["RegistrationSettings:TemplatePassword"]);
                    worksheet.Protection.IsProtected = false;
                }
                // Fetch the WorkSheet size
                var startCell = worksheet.Dimension.Start;
                var endCell = worksheet.Dimension.End;

                foreach (var firstRowCell in worksheet.Cells[startRow ?? 1, 1, 1, worksheet.Dimension.End.Column])
                    dt.Columns.Add(firstRowCell.Text);

                startRow = startRow + 1;
                // place all the data into DataTable

                for (var row = startRow ?? 1; row <= endCell.Row; row++)
                {
                    var cellRange = worksheet.Cells[row, startCell.Column, row, startCell.Column];
                    if (cellRange.All(c => c.Value == null || c.Value == ""))
                        continue;
                    var dr = dt.NewRow();
                    var x = 0;
                    for (var col = startCell.Column; col <= endCell.Column; col++)
                    {
                        dr[x++] = worksheet.Cells[row, col].Value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ee)
            {
                state.Code = 500;
                state.Msg = ee.Message;
                ElmahExtensions.RaiseError(ee);
                return state;
            }

            if (true)
            {
                state.Code = 200;
                state.Msg = "Success";
                state.Data = dt;
            }

            return state;
        }

        public DataTable ConvertCsVtoDataTable(string strFilePath)
        {
            var dt = new DataTable();
            using (var sr = new StreamReader(strFilePath))
            {
                var headers = sr.ReadLine()?.Split(',');
                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        dt.Columns.Add(header);
                    }

                    while (!sr.EndOfStream)
                    {
                        var rows = sr.ReadLine()?.Split(',');
                        var dr = dt.NewRow();
                        for (var i = 0; i < headers.Length; i++)
                        {
                            if (rows != null) dr[i] = rows[i];
                        }

                        dt.Rows.Add(dr);
                    }
                }
            }

            return dt;
        }

        public string Shuffle()
        {
            var tempFilename = Guid.NewGuid().ToString() + DateTime.Now.ToFileTime().ToString();

            var array = tempFilename.ToCharArray();
            var rng = new Random();
            var n = array.Length;
            while (n > 1)
            {
                n--;
                var k = rng.Next(n + 1);
                var value = array[k];
                array[k] = array[n];
                array[n] = value;
            }

            return new string(array);
        }

        /// <summary>
        /// Convert a List{T} to a DataTable.
        /// </summary>
        public DataTable ToDataTable2<T>(List<T> items)
        {
            var tb = new DataTable(typeof(T).Name);

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                var t = GetCoreType(prop.PropertyType);
                tb.Columns.Add(prop.Name, t);
            }

            foreach (var item in items)
            {
                var values = new object[props.Length];

                for (var i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null);
                }

                tb.Rows.Add(values);
            }

            return tb;
        }

        /// <summary>
        /// Determine of specified type is nullable
        /// </summary>
        private static bool IsNullable(Type t)
        {
            return !t.IsValueType || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Nullable<>));
        }

        /// <summary>
        /// Return underlying type if type is Nullable otherwise return the type
        /// </summary>
        private static Type GetCoreType(Type t)
        {
            if (t != null && IsNullable(t))
            {
                if (!t.IsValueType)
                {
                    return t;
                }
                else
                {
                    return Nullable.GetUnderlyingType(t);
                }
            }
            else
            {
                return t;
            }
        }

        public string GetPath(string directoryName = "")
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", directoryName);

            var exists = Directory.Exists(path);

            if (!exists)
                Directory.CreateDirectory(path);

            return path;
        }
    }
}
