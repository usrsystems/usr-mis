
using PdfSharp.Pdf.IO;
using System.Linq.Dynamic.Core;
using USR.Business.Models;
using USR.ViewModels.TrackingNumbers;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class TrackingNumbersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        private readonly IFileService _fileService;
        private readonly IQRCodeGenerationService _qrService;
        private readonly IExportService _exportService;
        public TrackingNumbersController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService, IFileService fileService,
                IMapper mapper, IRazorViewRenderer viewRender, IExportService exportService, IPdfService pdfService, IQRCodeGenerationService qrService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _qrService = qrService;
            _config = configuration;
            _exportService = exportService;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(RegistrationTrackingViewModel vm)
        {
            Expression<Func<RegistrationTrackingHeader, bool>> filter = x => true;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                filter = filter.And(i => i.District.Id == vm.DistrictId);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.RegistrationTrackingHeaders = await _context.RegistrationTrackingHeaders.AsNoTracking()
            .Include(i => i.CreatedBy)
            .Include(i => i.Status)
            .Include(i => i.District.Region.State)
            .Where(filter)
            .OrderByDescending(x => x.Id)
            .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            return View(vm);
        }

        public async Task<IActionResult> PrintedTrackingLogs(RegistrationTrackingViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.PrintedHouseholdNumbersBatchLogs = await _context.PrintedHouseholdNumbersBatchLogs.AsNoTracking()
            .Include(i => i.TrackingGroup)
            .OrderByDescending(x => x.Id)
            .ToPagedListAsync(page, pageSize);

            return View(vm);
        }
        public async Task<IActionResult> Details(RegistrationTrackingViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.TrackingHeader = await _context.RegistrationTrackingHeaders
            .Include(i => i.ModifiedBy)
            .Include(i => i.CreatedBy)
            .Include(i => i.Status)
            .Include(i => i.District.Region.State)
            .Include(i => i.PrintedBy)
            .OrderByDescending(i => i.CreatedOn)
            .Where(X => X.Id == vm.Id)
            .FirstOrDefaultAsync();

            vm.TrackingDetails = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .OrderByDescending(i => i.Id)
            .Where(i => i.TrackingHeaderId == vm.Id)
            .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> TrackingNumberDetails(RegistrationTrackingViewModel vm)
        {

            vm.TrackingDetail = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .Include(i => i.TrackingHeader)
             .ThenInclude(i => i.District.Region.State)
            .OrderByDescending(i => i.Id)
            .Where(i => i.Id == vm.Id)
            .FirstOrDefaultAsync();

            vm.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(vm.TrackingDetail.TrackingNo);
            return View(vm);
        }

        //public async Task<IActionResult> PrintTrackingNumbersV1(RegistrationTrackingViewModel vm, int? startbatch)
        //{
        //    const int recordsPerPage = 4000;
        //    startbatch ??= 1;
        //    int batchNumber = startbatch.Value;
        //    int skip = 0;

        //    while (true)
        //    {
        //        var trackingVm = await _context.TrackingNumbersView
        //            .AsNoTracking()
        //            .Where(t => t.Id == vm.Id) // filter first
        //            .OrderByDescending(t => t.Id) // order before paging
        //            .Skip(skip)
        //            .Take(recordsPerPage)
        //            .ToListAsync();

        //        if (trackingVm.Count == 0)
        //            break; // no more data

        //        var dataExport = new ReportGenerateViewModel<List<TrackingNumbersView>>
        //        {
        //            User = User.GetDisplayName(),
        //            DateGenerated = DateTime.Now.ToString("F"),
        //            Model = trackingVm
        //        };

        //        var pdfBatch = await _exportService.ExportViewToPdf(
        //            dataExport,
        //            "PerformanceExport/PrintTrackingNumberReportV1"
        //        );

        //        string batchFileName = $"Batch_{batchNumber:D3}.pdf";
        //        await _fileService.SaveFileAsync(pdfBatch, $"{_config["DirectorySettings:UploadsFolder"]}\\TrackingNumbers\\", batchFileName);

        //        skip += recordsPerPage;
        //        batchNumber++;
        //    }

        //    return RedirectToAction("Index");
        //}


        public async Task<IActionResult> PrintTrackingNumbers(RegistrationTrackingViewModel vm)
        {
            const int batchSize = 4000;
            // Define the folder path for saving PDFs
            string pdfFolder = $"{_config["DirectorySettings:UploadsFolder"]}\\TrackingNumbers\\";
            if (!Directory.Exists(pdfFolder))
            {
                Directory.CreateDirectory(pdfFolder);
            }

            var existingBatches = await _context.PrintedHouseholdNumbersBatchLogs
            .Where(x => x.TrackingGroupId == vm.Id)
            .Select(x => x.BatchNumber)
            .ToListAsync();

            int totalRecords = await _context.TrackingNumbersView.CountAsync(i => i.Id == vm.Id);
            int totalBatches = (int)Math.Ceiling((double)totalRecords / batchSize);

            int skip = 0;
            int batchNumber = 1;
            List<RegistrationTrackingDetail> batchRecords = new();


            var query = _context.TrackingNumbersView
                .AsNoTracking()
                .Where(i => i.Id == vm.Id)
                .OrderBy(i => i.Id);

            do
            {
                if (existingBatches != null && existingBatches.Contains(batchNumber))
                {
                    skip += batchSize;
                    batchNumber++;
                    continue;
                }

                    batchRecords = await query
                    .Skip(skip)
                    .Take(batchSize)
                    .Select(i => new RegistrationTrackingDetail
                    {
                        Id = i.Id,
                        TrackingNo = i.TrackingNo,
                        District = i.District,
                        Region = i.Region,
                        State = i.State
                    })
                    .ToListAsync();

                if (batchRecords.Count == 0)
                    break;

                skip += batchSize;

                // Generate QR codes in parallel
                await Task.WhenAll(batchRecords.Select(async tracking =>
                {
                    var qrDetails = new { tracking.TrackingNo };
                    tracking.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(qrDetails);
                }));

                var batchViewModel = new RegistrationTrackingViewModel { TrackingNumbers = batchRecords };
                var dataExport = new ReportGenerateViewModel<RegistrationTrackingViewModel>
                {
                    User = User.GetDisplayName(),
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = batchViewModel
                };

                // Generate PDF
                var pdfBatch = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/PrintTrackingNumberReport");
                string pdfFileName = $"TrackingNumbers-Batch{batchNumber}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
                string batchName = $"TrackingNumbers-Batch{batchNumber}-{DateTime.Now:yyyyMMddHHmmss}";

                await _fileService.SaveFileAsync(pdfBatch, pdfFolder, pdfFileName);



                var parameters = new
                {
                    TrackingGroupId = vm.Id,
                    BatchNumber = batchNumber,
                    BatchName = batchName,
                    PrintedCount = batchRecords.Count,
                    PrintedTime = DateTime.Now,
                    TotalBatches = totalBatches,
                    PdfFileName = pdfFileName,
                    TrackingNumbers = JsonConvert.SerializeObject(batchRecords),
                    UserId = User.GetUserId()
                };
                // Save batch info to DB
                var response = await _genericService.QuerySingleOrDefaultAsync<int>("AddEditPrintedTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code != 200)
                {
                    TempData["Error"] = "Registration Tracking Numbers could not be printed successfully.\n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return View(vm);
                }


                batchNumber++;

            } while (batchRecords.Count == batchSize);

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> ReprintMissingBatches(int trackingGroupId)
        {
            const int batchSize = 4000;

            string pdfFolder = Path.Combine(_config["DirectorySettings:UploadsFolder"], "TrackingNumbers");
            if (!Directory.Exists(pdfFolder))
                Directory.CreateDirectory(pdfFolder);

            // Get total records
            int totalRecords = await _context.TrackingNumbersView.CountAsync(i => i.Id == trackingGroupId);
            if (totalRecords == 0)
            {
                TempData["Message"] = "No tracking numbers found for this group.";
                return RedirectToAction("Index");
            }

            int totalBatches = (int)Math.Ceiling((double)totalRecords / batchSize);

          
            string batchName = $"Reprint-{DateTime.Now:yyyyMMddHHmmss}";

            var query =  _context.TrackingNumbersView
                .AsNoTracking()
                .Where(i => i.Id == trackingGroupId)
                .OrderBy(i => i.Id);

            for (int batchNumber = 1; batchNumber <= totalBatches; batchNumber++)
            {
                int skip = (batchNumber - 1) * batchSize;

                var batchRecords = await query
                    .Skip(skip)
                    .Take(batchSize)
                    .Select(i => new RegistrationTrackingDetail
                    {
                        Id = i.Id,
                        TrackingNo = i.TrackingNo,
                        District = i.District,
                        Region = i.Region,
                        State = i.State
                    })
                    .ToListAsync();

                if (batchRecords.Count == 0)
                    continue;

                await Task.WhenAll(batchRecords.Select(async tracking =>
                {
                    var qrDetails = new { tracking.TrackingNo };
                    tracking.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(qrDetails);
                }));

                var dataExport = new ReportGenerateViewModel<RegistrationTrackingViewModel>
                {
                    User = User.GetDisplayName(),
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = new RegistrationTrackingViewModel { TrackingNumbers = batchRecords }
                };

                var pdfBatch = await _exportService.ExportViewToPdf(  dataExport, "PerformanceExport/PrintTrackingNumberReport");
                string pdfFileName = $"TrackingNumbers-ReprintBatch{batchNumber}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
                await _fileService.SaveFileAsync(pdfBatch, pdfFolder, pdfFileName);

                var parameters = new
                {
                    TrackingGroupId = trackingGroupId,
                    BatchNumber = batchNumber,
                    BatchName = batchName,
                    PrintedCount = batchRecords.Count,
                    PrintedTime = DateTime.Now,
                    TotalBatches = totalBatches,
                    PdfFileName = pdfFileName,
                    TrackingNumbers = JsonConvert.SerializeObject(batchRecords),
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>( "AddEditPrintedTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code != 200)
                {
                    TempData["Error"] = "Printing failed: " + response.Msg;
                    TempData["KEY"] = "Error";
                    return RedirectToAction("Index");
                }
            }

            TempData["Message"] = $"Reprinted ALL {totalBatches} batches successfully.";
            return RedirectToAction("Index");
        }

        private byte[] MergePdfChunks(List<byte[]> pdfChunks)
        {
            using (var outputDoc = new PdfSharp.Pdf.PdfDocument())
            {
                foreach (var pdfBytes in pdfChunks)
                {
                    using (var inputStream = new MemoryStream(pdfBytes))
                    {
                        var inputDoc = PdfReader.Open(inputStream, PdfDocumentOpenMode.Import);
                        foreach (var page in inputDoc.Pages)
                        {
                            outputDoc.AddPage(page);
                        }
                    }
                }
                using (var ms = new MemoryStream())
                {
                    outputDoc.Save(ms);
                    return ms.ToArray();
                }
            }
        }

        [HttpGet]
        public async Task<IActionResult> DownloadBatchPdf(int id)
        {
            // Find the log entry
            var log = await _context.PrintedHouseholdNumbersBatchLogs.FirstOrDefaultAsync(x => x.Id == id);
            if (log == null)
                return NotFound("Batch not found.");

            string pdfFolder = Path.Combine(_config["DirectorySettings:UploadsFolder"], "TrackingNumbers");
            string filePath = Path.Combine(pdfFolder, log.PdfFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("PDF file not found.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            string contentType = "application/pdf";

            return File(fileBytes, contentType, log.PdfFileName);
        }
      
        public async Task<IActionResult> TrackingNumber(RegistrationTrackingViewModel vm)
        {

            vm.TrackingNumbers = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .Include(i => i.Enumerator)
            .Include(i => i.TrackingHeader)
            .ThenInclude(i => i.District.Region.State)
            .OrderByDescending(i => i.Id)
            .Where(i => i.TrackingHeaderId == vm.Id)
            .Take(2)
            .ToListAsync();

            foreach (var tracking in vm.TrackingNumbers)
            {
                var QRCodedetails = new
                {
                    TrackingNo = tracking.TrackingNo,
                    EnumeratorUserName = tracking.Enumerator?.Username ?? ""
                };
                tracking.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(QRCodedetails);
            }

            var dataExport = new ReportGenerateViewModel<RegistrationTrackingViewModel>
            {
                User = User.GetDisplayName(),
                DateGenerated = DateTime.Now.ToString("F"),
                Model = vm
            };

            return View(vm);
        }



        public async Task<IActionResult> Create()
        {

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(x => x.UserType.Code != "Supervisors").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }


        public async Task<IActionResult> AddMoreTrackingNumbers(RegistrationTrackingViewModel vm)
        {
            vm.TrackingHeader = new RegistrationTrackingHeader();

            vm.TrackingHeader = await _context.RegistrationTrackingHeaders
                .Include(i => i.ModifiedBy)
                .Include(i => i.CreatedBy)
                .Include(i => i.Status)
                .Include(i => i.District.Region.State)
                .Include(i => i.PrintedBy)
                .OrderByDescending(i => i.CreatedOn)
                .Where(X => X.Id == vm.Id)
                .FirstOrDefaultAsync();
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Create(RegistrationTrackingViewModel vm)
        {
            try
            {

                var parameters = new
                {
                    DistrictId = vm.DistrictId,
                    NoOfTrackingNumbers = vm.NoOfTrackingNumbers,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Registration Tracking Numbers generated successfully";
                    TempData["KEY"] = "success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + ex.Message;
                TempData["KEY"] = "Error";
                return View(vm);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddMoreTrackingNumbers(int? id, RegistrationTrackingViewModel vm)
        {
            try
            {

                var parameters = new
                {
                    Id = vm.Id,
                    NoOfTrackingNumbers = vm.NoOfTrackingNumbers,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateMoreTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Registration Tracking Numbers generated successfully";
                    TempData["KEY"] = "success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + ex.Message;
                TempData["KEY"] = "Error";
                return View(vm);
            }
        }


        // GET: TrackingNumbersController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TrackingNumbersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TrackingNumbersController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TrackingNumbersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }




    }
}
/*
﻿using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Syncfusion.Pdf;
using System.Collections.Concurrent;
using System.Linq.Dynamic.Core;
using USR.ViewModels.TrackingNumbers;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class TrackingNumbersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        private readonly IQRCodeGenerationService _qrService;
        private readonly IExportService _exportService;
        public TrackingNumbersController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
                IMapper mapper, IRazorViewRenderer viewRender, IExportService exportService, IPdfService pdfService, IQRCodeGenerationService qrService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _qrService = qrService;
            _config = configuration;
            _exportService = exportService;
        }

        public async Task<IActionResult> Index(RegistrationTrackingViewModel vm)
        {
            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;


            vm.RegistrationTrackingHeaders = await _context.RegistrationTrackingHeaders.AsNoTracking()
                .Include(i => i.CreatedBy)
                .Include(i => i.Status)
                .Include(i => i.District.Region.State)
                .OrderByDescending(x=>x.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }
        public async Task<IActionResult> Details(RegistrationTrackingViewModel vm)
        {
            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;

            vm.TrackingHeader = await _context.RegistrationTrackingHeaders
                .Include(i => i.ModifiedBy)
                .Include(i => i.CreatedBy)
                .Include(i => i.Status)
                .Include(i => i.District.Region.State)
                .Include(i => i.PrintedBy)
                .OrderByDescending(i => i.CreatedOn)
                .Where(X => X.Id == vm.Id)
                .FirstOrDefaultAsync();

            vm.TrackingDetails = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .OrderByDescending(i => i.Id)
            .Where(i => i.TrackingHeaderId == vm.Id)
            .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> TrackingNumberDetails(RegistrationTrackingViewModel vm)
        {

            vm.TrackingDetail = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .Include(i => i.TrackingHeader)
             .ThenInclude(i => i.District)
                   .ThenInclude(i => i.Region)
                      .ThenInclude(i => i.State)
            .OrderByDescending(i => i.Id)
            .Where(i => i.Id == vm.Id)
            .FirstOrDefaultAsync();

            vm.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(vm.TrackingDetail.TrackingNo);
            return View(vm);
        }



        private byte[] MergePdfChunks(List<byte[]> pdfChunks)
        {
            using (var outputDoc = new PdfSharp.Pdf.PdfDocument())
            {
                foreach (var pdfBytes in pdfChunks)
                {
                    using (var inputStream = new MemoryStream(pdfBytes))
                    {
                        var inputDoc = PdfReader.Open(inputStream, PdfDocumentOpenMode.Import);
                        foreach (var page in inputDoc.Pages)
                        {
                            outputDoc.AddPage(page);
                        }
                    }
                }
                using (var ms = new MemoryStream())
                {
                    outputDoc.Save(ms);
                    return ms.ToArray();
                }
            }
        }


        public async Task<IActionResult> TrackingNumber(RegistrationTrackingViewModel vm)
        {

            vm.TrackingNumbers = await _context.RegistrationTrackingDetails
            .Include(i => i.Status)
            .Include(i => i.Enumerator)
            .Include(i => i.TrackingHeader)
            .ThenInclude(i => i.District.Region.State)
            .OrderByDescending(i => i.Id)
            .Where(i => i.TrackingHeaderId == vm.Id)
            .Take(2)
            .ToListAsync();

            foreach (var tracking in vm.TrackingNumbers)
            {
                var QRCodedetails = new
                {
                    TrackingNo = tracking.TrackingNo,
                    EnumeratorUserName = tracking.Enumerator?.Username??""
                };
                tracking.TrackingNoQRCode = await _qrService.GenerateQRCodeBase64Generic(QRCodedetails);
            }

            var dataExport = new ReportGenerateViewModel<RegistrationTrackingViewModel>
            {
                User = User.GetDisplayName(),
                DateGenerated = DateTime.Now.ToString("F"),
                Model = vm
            };

            // byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/PrintTrackingNumberReport");

            return View(vm);
                //File(pdf, "application/pdf", $"TrackingNumbers-{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }



        public async Task<IActionResult> Create()
        {

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(x => x.UserType.Code != "Supervisors").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }


        public async Task<IActionResult> AddMoreTrackingNumbers(RegistrationTrackingViewModel vm)
        {
            vm.TrackingHeader = new RegistrationTrackingHeader();

            vm.TrackingHeader = await _context.RegistrationTrackingHeaders
                .Include(i => i.ModifiedBy)
                .Include(i => i.CreatedBy)
                .Include(i => i.Status)
                .Include(i => i.District.Region.State)
                .Include(i => i.PrintedBy)
                .OrderByDescending(i => i.CreatedOn)
                .Where(X => X.Id == vm.Id)
                .FirstOrDefaultAsync();
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Create(RegistrationTrackingViewModel vm)
        {
            try
            {

                var parameters = new
                {
                    DistrictId = vm.DistrictId,
                    NoOfTrackingNumbers = vm.NoOfTrackingNumbers,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Registration Tracking Numbers generated successfully";
                    TempData["KEY"] = "success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + ex.Message;
                TempData["KEY"] = "Error";
                return View(vm);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddMoreTrackingNumbers(int? id, RegistrationTrackingViewModel vm)
        {
            try
            {

                var parameters = new
                {
                    Id = vm.Id,
                    NoOfTrackingNumbers = vm.NoOfTrackingNumbers,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateMoreTrackingNumbers", parameters, commandTimeout: 0);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Registration Tracking Numbers generated successfully";
                    TempData["KEY"] = "success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Registration Tracking Numbers could not be generated successfully.\n" + ex.Message;
                TempData["KEY"] = "Error";
                return View(vm);
            }
        }


        // GET: TrackingNumbersController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: TrackingNumbersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TrackingNumbersController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: TrackingNumbersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }




    }
} */

