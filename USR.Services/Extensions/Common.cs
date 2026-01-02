using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;

namespace USR.Services.Extensions
{
    public static class ControllerExtensions
    {
        public static FileResult DownloadFile(this Controller controller, string filePath, string fileName)
        {
            IFileProvider provider = new PhysicalFileProvider(filePath);
            IFileInfo fileInfo = provider.GetFileInfo(fileName);
            var readStream = fileInfo.CreateReadStream();
            var mimeType = "application/octet-stream";
            return controller.File(readStream, mimeType, fileName);
        }

        public static SelectList GetPager(this Controller controller, int? pageSize)
        {
            return new SelectList(new List<FilterParameter> {
                new FilterParameter { Id = 10, Name = "10" },
                new FilterParameter { Id = 20, Name = "20" },
                new FilterParameter { Id = 50, Name = "50" },
                new FilterParameter { Id = 100, Name = "100"},
                new FilterParameter { Id = 1000, Name = "1000"},
            }, "Id", "Name", pageSize);
        }
        public static SelectList GetReportsPager(this Controller controller, int? pageSize)
        {
            return new SelectList(new List<FilterParameter> {
                  new FilterParameter { Id = 1000, Name = "100" },
                  new FilterParameter { Id = 1000, Name = "1,000" },
                  new FilterParameter { Id = 10000, Name = "10,000" },
                  new FilterParameter { Id = 100000, Name = "100,000"},
                  new FilterParameter { Id = 1000000, Name = "1,000,000"},
                  new FilterParameter { Id = 10000000, Name = "10,000,000"},
            }, "Id", "Name", pageSize);
        }
        public static SelectList GetReportsPages(this Controller controller, int? pageSize, int current)
        {
            var list = new List<FilterParameter>();
            for (int i = 1; i <= pageSize; i++)
            {
                list.Add(new FilterParameter { Id = i, Name = $"{i}" });
            }

            return new SelectList(list, "Id", "Name", current);
        }
        public static SelectList GetReportType(this Controller controller, int? reportTypeId)
        {
            return new SelectList(new List<FilterParameter>
            {
                new() { Id = 1, Name = "Detailed" },
                new() { Id = 2, Name = "Summary" }
            }, "Id", "Name", reportTypeId);
        }

        public static SelectList GetProductivityReportGroupType(this Controller controller, int? reportTypeId)
        {
            return new SelectList(new List<FilterParameter>
            {
                new() { Id = 1, Name = "Enumerator Level" },
                new() { Id = 2, Name = "Supervisor Level" }
            }, "Id", "Name", reportTypeId);
        }
        public static string GetErrorListFromModelState(this Controller controller, ModelStateDictionary modelState)
        {
            var query = from state in modelState.Values from error in state.Errors select error.ErrorMessage;
            var delimiter = " ";
            var errorList = query.ToList();
            return errorList.Aggregate((i, j) => i + delimiter + j);
        }

        public static string GetBaseUri(this Controller controller)
        {
            HttpContextAccessor http = new();
            UriBuilder uriBuilder = new(http?.HttpContext?.Request.Scheme, http?.HttpContext?.Request.Host.Host, http?.HttpContext?.Request.Host.Port ?? -1);
            if (uriBuilder.Uri.IsDefaultPort)
            {
                uriBuilder.Port = -1;
            }

            var folder = http?.HttpContext?.Request.PathBase.ToString();

            var urlpath = uriBuilder.Uri.AbsoluteUri.ToLower();

            if (string.IsNullOrEmpty(folder))
            {
                return urlpath;
            }
            return (urlpath + folder + "/");
        }
    }
    public class FilterParameter
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
