using Microsoft.AspNetCore.Hosting;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using USR.ViewModels.ApiModels;

namespace USR.Services
{
    public interface ILogService
    {
        void DBLog(string type, string exc, string category, string item, string UserId);

        void FileLog(string dataType, string data);

        void FileLog(string dataType, string data, bool addDate);

        Task FileLogAsync(string dataType, string data);

        void FileLog(string dataType, string dataType2, string data);

        void LogWrite(string type, string exc, string category, string item, string UserId);

        void AuditTrail(AuditTrailVm model);

        Task AuditTrailAsync(AuditTrailVm model);
        
        void FPLog(string data, string enrolmentNo);
    }

    public class LogService : ILogService
    {
        private string path = "";
        private readonly IWebHostEnvironment _hostingEnvironment;

        private string dBPath = "";
        private readonly IGenericService GenericService;

        private readonly IConfiguration _config;

        public LogService(IWebHostEnvironment hostingEnvironment, IConfiguration configuration, GenericService genericService)
        {
            GenericService = genericService;
            _hostingEnvironment = hostingEnvironment;
            string webRootPath = _hostingEnvironment.WebRootPath;
            path = webRootPath + "/Logs/";
            dBPath = webRootPath + "/DATABASE/";
            _config = configuration;
        }

        public void DBLog(string type, string exc, string category, string item, string UserId)
        {
        }

        public void FileLog(string dataType, string data)
        {
            string t;
            int seconds;
            string todaydate, hour;
            var dt = DateTime.Now;
            seconds = dt.Second;
            todaydate = dt.Date.ToString("yyyy-MM-dd");
            var minute = dt.Date.ToString("mm");
            hour = dt.TimeOfDay.Hours.ToString();
            if (!Equals(seconds, dt.Second))
            {
                seconds = dt.Second;
            }
            t = dt.ToString("T");
            var fs = new FileStream($"{this.path}{dataType}-{todaydate}-{hour}-00.txt", FileMode.OpenOrCreate, FileAccess.Write);
            using (var mStreamWriter = new StreamWriter(fs))
            {
                mStreamWriter.BaseStream.Seek(0, SeekOrigin.End);
                mStreamWriter.WriteLine("||            Date: {0}   Time : {1}", todaydate, t);

                // mStreamWriter.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                mStreamWriter.WriteLine(
                    " ****************************************************************************************************************************");
                mStreamWriter.WriteLine(" POSTED DATA   " + data);
                mStreamWriter.WriteLine(
                    " ****************************************************************************************************************************");

                mStreamWriter.Flush();
                mStreamWriter.Close();
            }
        }

        public async Task FileLogAsync(string path, string data)
        {
            path = _config["DirectorySettings:LogsFolder"];

            IList<FileStream> sourceStreams = new List<FileStream>();
            try
            {


                path = Path.Combine(path);
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                string fileName =  Guid.NewGuid() + "_" + "REGISTRATIONDATA_" + DateTime.UtcNow.ToString("yyMMddHHmmssfff");
                fileName += ".txt";

                var filePath = Path.Combine(path, fileName);


                string t;
                int seconds;
                string todaydate;
                var dt = DateTime.Now;
                seconds = dt.Second;
                todaydate = dt.ToString("yyyyMMddHH");
                if (!Equals(seconds, dt.Second)) seconds = dt.Second;
                t = dt.ToString("O");
                 //var fs = new FileStream($"{path}{dataType}-{todaydate}.txt", FileMode.OpenOrCreate, FileAccess.Write);
                IList<Task> writeTaskList = new List<Task>();
                byte[] encodedText = Encoding.Unicode.GetBytes(data);

                var sourceStream =
                    new FileStream(filePath,
                        FileMode.Create, FileAccess.Write, FileShare.None,
                        bufferSize: 4096, useAsync: true);
                Task writeTask = sourceStream.WriteAsync(encodedText, 0, encodedText.Length);
                sourceStreams.Add(sourceStream);
                await Task.WhenAll(writeTaskList);
            }
            catch (Exception ee)
            {
                Console.WriteLine(ee.Message);
            }
            finally
            {
                foreach (FileStream sourceStream in sourceStreams)
                {
                    sourceStream.Close();
                }
            }
        }
        public void FileLog(string dataType, string data, bool addDate)
        {
            string t;
            int seconds;
            string todaydate, hour;
            var dt = DateTime.Now;
            seconds = dt.Second;
            todaydate = dt.Date.ToString("yyyy-MM-dd");
            var minute = dt.Date.ToString("mm");
            hour = dt.TimeOfDay.Hours.ToString();
            if (!Equals(seconds, dt.Second))
            {
                seconds = dt.Second;
            }
            t = dt.ToString("T");
            var fileName = "";
            fileName = addDate ? $"{this.path}{dataType}-{todaydate}-{hour}-00.txt" : $"{this.path}{dataType}.txt";
            var fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write);
            using (var mStreamWriter = new StreamWriter(fs))
            {
                mStreamWriter.BaseStream.Seek(0, SeekOrigin.End);
                mStreamWriter.WriteLine("||            Date: {0}   Time : {1}", todaydate, t);

                // mStreamWriter.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                mStreamWriter.WriteLine(
                    " ****************************************************************************************************************************");
                mStreamWriter.WriteLine(" POSTED DATA   " + data);
                mStreamWriter.WriteLine(
                    " ****************************************************************************************************************************");

                mStreamWriter.Flush();
                mStreamWriter.Close();
            }
        }

        public void FileLog(string dataType, string dataType2, string data)
        {
            string t;
            int seconds;
            string todaydate, hour;
            var dt = DateTime.Now;
            seconds = dt.Second;
            todaydate = dt.Date.ToString("yyyy-MM-dd");
            var minute = dt.Date.ToString("mm");
            hour = dt.TimeOfDay.Hours.ToString();
            if (!Equals(seconds, dt.Second))
            {
                seconds = dt.Second;
            }
            t = dt.ToString("T");
            var fs = new FileStream($"{this.path}{dataType}-{todaydate}-{hour}-00.txt", FileMode.OpenOrCreate, FileAccess.Write);
            using (var mStreamWriter = new StreamWriter(fs))
            {
                mStreamWriter.BaseStream.Seek(0, SeekOrigin.End);
                mStreamWriter.WriteLine("||            Date: {0}   Time : {1}", todaydate, t);

                mStreamWriter.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                mStreamWriter.WriteLine(" POSTED DATA   " + dataType2);
                mStreamWriter.WriteLine(
                   " ****************************************************************************************************************************");
                mStreamWriter.WriteLine(" POSTED DATA   " + data);
                mStreamWriter.WriteLine(
                    " ****************************************************************************************************************************");

                mStreamWriter.Flush();
                mStreamWriter.Close();
            }
        }

        public void LogWrite(string type, string exc, string category, string item, string UserId)
        {
            string t;
            int seconds;
            string todaydate, hour;
            var dt = DateTime.Now;
            seconds = dt.Second;
            todaydate = dt.Date.ToString("yyyy-MM-dd");
            var minute = dt.Date.ToString("mm");
            hour = dt.TimeOfDay.Hours.ToString();
            if (!Equals(seconds, dt.Second))
            {
                seconds = dt.Second;
            }

            t = dt.ToString("T");
            var fs = new FileStream(
                $"{this.path}-{todaydate}-{hour}-00.txt",
                FileMode.OpenOrCreate,
                FileAccess.Write);
            using (var mStreamWriter = new StreamWriter(fs))
            {
                mStreamWriter.BaseStream.Seek(0, SeekOrigin.End);

                mStreamWriter.WriteLine("");
                mStreamWriter.WriteLine(exc);

                mStreamWriter.WriteLine("");
                mStreamWriter.WriteLine(exc);

                mStreamWriter.Flush();
                mStreamWriter.Close();
            }
        }

        public void AuditTrail(AuditTrailVm model)
        {
            var UserAgent = "";
            //HttpContext context = HttpContext.Current;

            //if (context != null && context.Request.Browser != null)
            //{
            //    var objBrwInfo = HttpContext.Current.Request.Browser;
            //    UserAgent = objBrwInfo.Browser + " " + objBrwInfo.Version + " " + objBrwInfo.Platform;
            //}
            var ip = GetExternalIP();
            var spName = "AddAuditTrail";
            var inputParameters = new
            {
                IPAddress = ip ?? "",
                MACAddress = GetMacAddress(ip) ?? "",
                IMEI = model.IMEI,
                ModuleRightCode = model.ModuleRightCode,
                Description = model.Description,
                TableName = model.TableName,
                UserAgent = UserAgent,
                Key1 = model.Key1,
                Key2 = model.Key2,
                Key3 = model.Key3,
                Key4 = model.Key4,
                Key5 = model.Key5,
                Record = model.Record,
                WasSuccessful = model.WasSuccessful,
                UserId = model.UserId,
            };

            try
            {
                var test = GenericService.QuerySingleOrDefault<ApiStatus>(spName, inputParameters);
            }
            catch
            {
                throw;
            }
        }

        public async Task AuditTrailAsync(AuditTrailVm model)
        {
            var UserAgent = "";
            //HttpContext context = HttpContext.Current;

            //if (context != null && context.Request.Browser != null)
            //{
            //    var objBrwInfo = HttpContext.Current.Request.Browser;
            //    UserAgent = objBrwInfo.Browser + " " + objBrwInfo.Version + " " + objBrwInfo.Platform;
            //}
            var ip = GetExternalIP();
            var spName = "AddAuditTrail";
            var inputParameters = new
            {
                IPAddress = ip ?? "",
                MACAddress = GetMacAddress(ip) ?? "",
                IMEI = model.IMEI,
                ModuleRightCode = model.ModuleRightCode,
                Description = model.Description,
                TableName = model.TableName,
                UserAgent = UserAgent,
                Key1 = model.Key1,
                Key2 = model.Key2,
                Key3 = model.Key3,
                Key4 = model.Key4,
                Key5 = model.Key5,
                Record = model.Record,
                WasSuccessful = model.WasSuccessful,
                UserId = model.UserId,
            };

            try
            {
                var test = await GenericService.QuerySingleOrDefaultAsync<ApiStatus>(spName, inputParameters);
            }
            catch
            {
                throw;
            }
        }

        public void FPLog(string data, string enrolmentNo)
        {
            var fs = new FileStream($"{dBPath}{enrolmentNo}.json", FileMode.OpenOrCreate, FileAccess.Write);
            using (var mStreamWriter = new StreamWriter(fs))
            {
                mStreamWriter.BaseStream.Seek(0, SeekOrigin.End);
                mStreamWriter.WriteLine(data);
                mStreamWriter.Flush();
                mStreamWriter.Close();
            }
        }

        public void MailLog(string type, string exc, string category, string item, string UserId)
        {
        }

        public string GetMacAddress(string ipAddress)
        {
            string macAddress;
            System.Diagnostics.Process pProcess = new System.Diagnostics.Process
            {
                StartInfo =
                {
                    FileName = "arp",
                    Arguments = "-a " + ipAddress,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };
            pProcess.Start();
            string strOutput = pProcess.StandardOutput.ReadToEnd();
            string[] substrings = strOutput.Split('-');
            if (substrings.Length >= 8)
            {
                macAddress = substrings[3].Substring(Math.Max(0, substrings[3].Length - 2))
                             + "-" + substrings[4] + "-" + substrings[5] + "-" + substrings[6]
                             + "-" + substrings[7] + "-"
                             + substrings[8].Substring(0, 2);
                return macAddress;
            }
            else
            {
                return "";
            }
        }

        private string GetMacAddress()
        {
            string MacAddress = string.Empty;

            try
            {
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();

                MacAddress = Convert.ToString(nics[0].GetPhysicalAddress());

                return MacAddress;
            }
            catch (ArgumentNullException)
            {
                //  lblErrorMsg.Text = "Application Error : " + Exc.Message;
                return MacAddress;
            }
            catch (InvalidCastException)
            {
                return MacAddress;
            }
            catch (InvalidOperationException)
            {
                return MacAddress;
            }
            catch (NullReferenceException)
            {
                return MacAddress;
            }
            catch (Exception)
            {
                return MacAddress;
            }
        }

        private string GetComputerName(string clientIP)
        {
            try
            {
                var hostEntry = Dns.GetHostEntry(clientIP);
                return hostEntry.HostName;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static string GetExternalIP()
        {
            try
            {
                string externalIP;
                externalIP = (new WebClient()).DownloadString("http://checkip.dyndns.org/");
                externalIP = (new Regex(@"\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}"))
                    .Matches(externalIP)[0].ToString();
                return externalIP;
            }
            catch { return null; }
        }
    }
}