using PuppeteerSharp;
using QRCoder;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace USRMIS.BackgroundService.Services
{
    internal class BackgroundLoopProcessingService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly ILogger<BackgroundLoopProcessingService> _logger;
        private readonly IGenericService _dbService;
        private readonly AppSettings _settings;
        private LoginResponseVm? _loginResponseVm;
        private readonly TimeOnly _blockStartTime;
        private readonly TimeOnly _blockEndTime;

        public BackgroundLoopProcessingService(ILogger<BackgroundLoopProcessingService> logger, IGenericService dbService, IConfiguration config)
        {
            _logger = logger;
            _dbService = dbService;
            _settings = config.GetSection("AppSettings").Get<AppSettings>() ?? throw new ArgumentNullException("AppSettings");
            _blockStartTime = TimeOnly.Parse(_settings.BlockStartTime);
            _blockEndTime = TimeOnly.Parse(_settings.BlockEndTime);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ControlSleepAsync(stoppingToken);
                try
                {
                    await RunEnabledTasks(stoppingToken);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, e.Message);
                    await Task.Delay(_settings.DelayMinutes * 60000, stoppingToken);
                }
            }
        }
        private async Task RunEnabledTasks(CancellationToken stoppingToken)
        {

            if (_settings.GenerateQrCodes)
            {
                try { await GenerateFileAsync(); } catch (Exception e) { _logger.LogError(e, e.Message); }


                // try { await ProcessCaseManagementAsync(); } catch (Exception e) { _logger.LogError(e, e.Message); }

            }

        }
        private async Task ControlSleepAsync(CancellationToken stoppingToken)
        {
            var now = TimeOnly.FromDateTime(DateTime.Now);
            if (now >= _blockStartTime && now <= _blockEndTime)
            {
                var blockEndTime = (DateTime.Now.Date + _blockEndTime.ToTimeSpan()).Subtract(DateTime.Now).TotalMilliseconds;
                _logger.LogInformation($"Service is blocked from running between {_blockStartTime} and {_blockEndTime}");
                _logger.LogInformation($"Sleeping for {blockEndTime} ms before continuing any execution further");
                await Task.Delay((int)blockEndTime, stoppingToken);
            }
        }

        private async Task GenerateFileAsync()
        {

            try
            {
                // Path to the HTML file
                string htmlFilePath = "D:\\WWWROOT\\USR\\FILES\\TrackingNumbers-20250829163213.html"; // Replace with your HTML file path


                string htmlContent = await File.ReadAllTextAsync(htmlFilePath);
                /*
                await new BrowserFetcher().DownloadAsync();
                using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true });
                using var page = await browser.NewPageAsync();
                // await page.SetContentAsync("<div>My Custom Content</div>");
                await page.GoToAsync(htmlFilePath);
                await page.PdfAsync("TrackingNumbers-20250829134121.pdf");
                */
                var browserFetcher = new BrowserFetcher();
                await browserFetcher.DownloadAsync();
                await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions { Headless = true, Timeout = 5000000, ProtocolTimeout = 5000000 });
                await using var page = await browser.NewPageAsync();

                await page.GoToAsync($"file:///{htmlFilePath.Replace("\\", "/")}", new NavigationOptions
                {
                    WaitUntil = new[] { WaitUntilNavigation.Load }
                });

                await page.EvaluateExpressionHandleAsync("document.fonts.ready");

                // Export PDF
                await page.PdfAsync("TrackingNumbers-20250829163213.pdf");



            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred during conversion: " + ex.Message);
            }


        }
        private async Task ProcessCaseManagementAsync()
        {
            const int TotalCodes = 200000;                 // how many QR codes to generate
            const int LoadSize = 10000;

            const int PixelsPerModule = 6;                  // image resolution knob (4–12 is typical)
            const QRCodeGenerator.ECCLevel Ecc = QRCodeGenerator.ECCLevel.M; // error correction M=good balance


            for (var j = 0; j < (TotalCodes); j += LoadSize)
            {
                var vm = await _dbService.QueryAsync<TrackingNumbersView>("GetHouseholdTrackingNumbers", new { id = 33, SkipRecords = j, PickRecords = LoadSize });
                if (vm.Code == 200)
                {
                    var outDir = _settings.QrFolder;
                    Directory.CreateDirectory(outDir);

                    Console.WriteLine($"Generating {TotalCodes:N0} QR codes to: {outDir}");
                    var sw = Stopwatch.StartNew();

                    var payloads = vm.Data;

                    var degree = Math.Max(2, Environment.ProcessorCount * 2);
                    long written = 0, skipped = 0;
                    var progressTick = Math.Max(1, TotalCodes / 200); // ~0.5% granularity

                    var parallelOptions = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = degree
                    };


                    using var generator = new QRCodeGenerator();

                    Parallel.ForEach(
                        Partition(payloads, 10_000), // chunk to reduce scheduling overhead
                        parallelOptions,
                        batch =>
                        {
                            foreach (var p in batch)
                            {
                                var fileName = Path.Combine(outDir, $"{p.TrackingNo}.png");

                                // Resumable: skip if already exists
                                if (File.Exists(fileName))
                                {
                                    Interlocked.Increment(ref skipped);
                                    continue;
                                }

                                // Generate PNG bytes without System.Drawing
                                try
                                {
                                    using QRCodeData data = generator.CreateQrCode(p.TrackingNo, Ecc);
                                    var pngQr = new PngByteQRCode(data);
                                    // Draw quiet zones & compact PNG
                                    byte[] pngBytes = pngQr.GetGraphic(pixelsPerModule: PixelsPerModule, drawQuietZones: true);

                                    // Fast, buffered write
                                    using var fs = new FileStream(fileName, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, FileOptions.SequentialScan);
                                    fs.Write(pngBytes, 0, pngBytes.Length);
                                    Interlocked.Increment(ref written);
                                }
                                catch (Exception ex)
                                {
                                    // Log the one-liner error and continue
                                    Console.Error.WriteLine($"[ERR] {p.TrackingNo}: {ex.Message}");
                                }

                                // Lightweight progress
                                var done = written + skipped;
                                if (done % progressTick == 0)
                                {
                                    Console.WriteLine($"Progress: {done:N0}/{TotalCodes:N0} ({(done * 100.0 / TotalCodes):F1}%)");
                                }
                            }
                        });

                    sw.Stop();

                    Console.WriteLine($"Done in {sw.Elapsed}. Saved: {written:N0}, skipped: {skipped:N0}");
                }
            }




        }


        static IEnumerable<List<T>> Partition<T>(IEnumerable<T> source, int batchSize)
        {
            var batch = new List<T>(batchSize);
            foreach (var item in source)
            {
                batch.Add(item);
                if (batch.Count >= batchSize)
                {
                    yield return batch;
                    batch = new List<T>(batchSize);
                }
            }
            if (batch.Count > 0) yield return batch;
        }

    }






    public class AppSettings
    {
        public string BlockStartTime { get; set; }
        public string BlockEndTime { get; set; }
        public int DelayMinutes { get; set; }
        public string Secret { get; set; }
        public string Key { get; set; }
        public string QrFolder { get; set; }


        public string BaseUrl { get; set; }
        public bool GenerateQrCodes { get; set; }
        public bool ShareCaseUpdates { get; set; }
        public bool ShareEnrolments { get; set; }
        public bool SharePayrolls { get; set; }
        public bool ShareNonUpdateExits { get; set; }
    }

    public class RegistrationTrackingViewModel
    {
        public int Id { get; set; }
        [Display(Name = "State Name")]
        public int StateId { get; set; }


        [Display(Name = "Region Name")]
        public int RegionId { get; set; }


        [Display(Name = "District Name")]
        public int DistrictId { get; set; }


        [Display(Name = "Enumerator Name")]
        public int? EnumeratorId { get; set; }

        [Display(Name = "Printed On")]
        public DateTime? PrintedOn { get; set; }

        [Display(Name = "Printed By")]
        public string PrintedById { get; set; }

        [Display(Name = "Tracking No")]
        public string TrackingNo { get; set; }

        [Display(Name = "Scan QR Code")]
        public string TrackingNoQRCode { get; set; }


        [Display(Name = "Generated On")]
        public DateTime GeneratedOn { get; set; }

        public int? PageSize { get; set; } = 20;
        public int? Page { get; set; } = 1;

        [Display(Name = "No of Tracking Numbers")]
        public int NoOfTrackingNumbers { get; set; }
    }


    public class TrackingNumbersView
    {
        public int Id { get; set; }
        public string TrackingNo { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
    }


    public class TrackingNoDetail
    {
        public string TrackingNo { get; set; }
    }

    public class RegistrationTrackingDetail
    {
        public int Id { get; set; }
        public int TrackingHeaderId { get; set; }

        public string TrackingNo { get; set; }
        public int? StatusId { get; set; }

        public DateTime GeneratedOn { get; set; }
        public int? EnumeratorId { get; set; }


        [NotMapped]
        public string District { get; set; }

        [NotMapped]
        public string Region { get; set; }
        [NotMapped]
        public string State { get; set; }

        [NotMapped]
        public string TrackingNoQRCode { get; set; }
    }

}