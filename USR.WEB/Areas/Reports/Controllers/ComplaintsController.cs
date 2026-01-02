using Microsoft.AspNetCore.Mvc.ViewEngines;
using USR.ViewModels.Grievances;

namespace USR.Web.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    public class ComplaintsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IExcelService _excelservice;
        protected readonly ICompositeViewEngine _compositeViewEngine;

        public ComplaintsController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, IExcelService excelService,
                                ICompositeViewEngine compositeViewEngine)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _excelservice = excelService;
            _compositeViewEngine = compositeViewEngine;
        }

        public async Task<IActionResult> Index()
        {
            int grievanceStatusId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(i => i.Id).FirstOrDefaultAsync();
            var grievanceOpen = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Open");
            var grievanceFollowUp = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Follow Up");
            var grievanceEscalated = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Escalated");
            var grievanceResolved = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Resolved");
            var grievanceClosed = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Closed");

            var grievances = _context.Grievances;
            var vm = new GrievanceSummaryViewModel
            {
                Received = await grievances.CountAsync(),
                Approved = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null),
                Rejected = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId != null),
                Pending = await grievances.CountAsync(c => c.ApprovedById == null),
                Open = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceOpen.Id),
                FollowedUp = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceFollowUp.Id),
                Escalated = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceEscalated.Id),
                Resolved = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceResolved.Id),
                Closed = await grievances.CountAsync(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceClosed.Id),
            };

            return View(vm);
        }

        public async Task<IActionResult> Details(GrievancesListViewModel vm, int Id)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            int grievanceStatusId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(i => i.Id).FirstOrDefaultAsync();
            var grievanceOpen = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Open");
            var grievanceFollowUp = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Follow Up");
            var grievanceEscalated = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Escalated");
            var grievanceResolved = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Resolved");
            var grievanceClosed = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Closed");

            if (Id == 0)
            {
                vm.ReportType = "Received";
            }
            else if (Id == 1)
            {
                vm.ReportType = "Approved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null);
            }
            else if (Id == 2)
            {
                vm.ReportType = "Rejected";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId != null);
            }
            else if (Id == 3)
            {
                vm.ReportType = "Pending";
                filter = filter.And(c => c.ApprovedById == null);
            }
            else if (Id == 4)
            {
                vm.ReportType = "Open";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceOpen.Id);
            }
            else if (Id == 5)
            {
                vm.ReportType = "Followed Up";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceFollowUp.Id);
            }
            else if (Id == 6)
            {
                vm.ReportType = "Escalated";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceEscalated.Id);
            }
            else if (Id == 7)
            {
                vm.ReportType = "Resolved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceResolved.Id);
            }
            else
            {
                vm.ReportType = "Closed";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceClosed.Id);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceCategoryId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            if (!string.IsNullOrEmpty(vm.ReceiverName))
                filter = filter.And(i => i.ReceiverName.ToLower().Contains(vm.ReceiverName.ToLower()));

            if (!string.IsNullOrEmpty(vm.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.Contains(vm.ReceiverAddress));

            if (!string.IsNullOrEmpty(vm.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.NationalId));

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.AdmissibilityId != null)
            {
                filter = filter.And(i => i.AdmissibilityId == vm.AdmissibilityId);
            }

            if (vm.SexId != null)
            {
                filter = filter.And(i => i.SexId == vm.SexId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            vm.Grievances = await _context.Grievances
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Admissibility)
                .Include(r => r.Sex)
                .Include(r => r.Status)
                .Include(r => r.RejectionReason)
                .Include(r => r.GrievanceStatus)
                .Include(r => r.GrievanceCategory)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> GrievancesExcel(GrievancesListViewModel vm, int Id = 0)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            int grievanceStatusId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(i => i.Id).FirstOrDefaultAsync();
            var grievanceOpen = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Open");
            var grievanceFollowUp = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Follow Up");
            var grievanceEscalated = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Escalated");
            var grievanceResolved = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Resolved");
            var grievanceClosed = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Closed");

            if (Id == 0)
            {
                vm.ReportType = "Received";
            }
            else if (Id == 1)
            {
                vm.ReportType = "Approved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null);
            }
            else if (Id == 2)
            {
                vm.ReportType = "Rejected";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId != null);
            }
            else if (Id == 3)
            {
                vm.ReportType = "Pending";
                filter = filter.And(c => c.ApprovedById == null);
            }
            else if (Id == 4)
            {
                vm.ReportType = "Open";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceOpen.Id);
            }
            else if (Id == 5)
            {
                vm.ReportType = "Followed Up";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceFollowUp.Id);
            }
            else if (Id == 6)
            {
                vm.ReportType = "Escalated";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceEscalated.Id);
            }
            else if (Id == 7)
            {
                vm.ReportType = "Resolved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceResolved.Id);
            }
            else
            {
                vm.ReportType = "Closed";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceClosed.Id);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceCategoryId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            if (!string.IsNullOrEmpty(vm.ReceiverName))
                filter = filter.And(i => i.ReceiverName.Contains(vm.ReceiverName));

            if (!string.IsNullOrEmpty(vm.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.Contains(vm.ReceiverAddress));

            if (!string.IsNullOrEmpty(vm.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.NationalId));

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.AdmissibilityId != null)
            {
                filter = filter.And(i => i.AdmissibilityId == vm.AdmissibilityId);
            }

            if (vm.SexId != null)
            {
                filter = filter.And(i => i.SexId == vm.SexId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            var _data = await _context.Grievances
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.District)
               .Include(r => r.Admissibility)
               .Include(r => r.Sex)
               .Include(r => r.Status)
               .Include(r => r.RejectionReason)
               .Include(r => r.GrievanceStatus)
               .Include(r => r.GrievanceCategory)
               .Where(filter)
               .OrderByDescending(i => i.Id)
               .Select(a => new
                {
                    a.GrievanceNumber,
                    a.District.Name,
                    DateReceived = ((DateTime)a.DateReceived).ToString("dd.MM.yyyy"),
                    a.ReceiverName,
                    a.ReceiverAddress,
                    a.ReceiverTelephone,
                    a.NationalId,
                    Admissibility = a.Admissibility.Description,
                    a.ClaimantFullName,
                    a.ClaimantAddress,
                    a.ClaimantTelephone,
                    a.ClaimantNationalId,
                    ClaimantType = a.ClaimantType.Description,
                    a.GrievanceDescription,
                    Status = a.Status.Description
                }).ToListAsync();

            string sFileName = @"Grievances.xlsx";
            string URL = string.Format("{0}://{1}/{2}", Request.Scheme, Request.Host, sFileName);

            var date = DateTime.Now;

            // var dtTable = _excelservice.ToDataTable(_data);

            var fileName_ = sFileName;

            var fileContents = string.Empty;
            //_excelservice.Reports(dtTable, fileName_);

            try
            {
                return File(
                    fileContents: null,
                    contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileDownloadName: fileName_
                );
            }
            catch (Exception e)
            {

                TempData["Error"] = "An error Occurred. Please try again." + e.Message;
            }
            return File(new byte[] { },
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: fileName_);
        }

        public async Task<IActionResult> GrievancesCSV(GrievancesListViewModel vm, int Id = 0)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            int grievanceStatusId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(i => i.Id).FirstOrDefaultAsync();
            var grievanceOpen = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Open");
            var grievanceFollowUp = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Follow Up");
            var grievanceEscalated = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Escalated");
            var grievanceResolved = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Resolved");
            var grievanceClosed = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == grievanceStatusId && x.Code == "Closed");

            if (Id == 0)
            {
                vm.ReportType = "Received";
            }
            else if (Id == 1)
            {
                vm.ReportType = "Approved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null);
            }
            else if (Id == 2)
            {
                vm.ReportType = "Rejected";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId != null);
            }
            else if (Id == 3)
            {
                vm.ReportType = "Pending";
                filter = filter.And(c => c.ApprovedById == null);
            }
            else if (Id == 4)
            {
                vm.ReportType = "Open";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceOpen.Id);
            }
            else if (Id == 5)
            {
                vm.ReportType = "Followed Up";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceFollowUp.Id);
            }
            else if (Id == 6)
            {
                vm.ReportType = "Escalated";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceEscalated.Id);
            }
            else if (Id == 7)
            {
                vm.ReportType = "Resolved";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceResolved.Id);
            }
            else
            {
                vm.ReportType = "Closed";
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && c.GrievanceStatusId == grievanceClosed.Id);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceCategoryId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            if (!string.IsNullOrEmpty(vm.ReceiverName))
                filter = filter.And(i => i.ReceiverName.Contains(vm.ReceiverName));

            if (!string.IsNullOrEmpty(vm.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.Contains(vm.ReceiverAddress));

            if (!string.IsNullOrEmpty(vm.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.NationalId));

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.AdmissibilityId != null)
            {
                filter = filter.And(i => i.AdmissibilityId == vm.AdmissibilityId);
            }

            if (vm.SexId != null)
            {
                filter = filter.And(i => i.SexId == vm.SexId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            var _data = await _context.Grievances
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.Admissibility)
                .Include(r => r.Sex)
                .Include(r => r.Status)
                .Include(r => r.RejectionReason)
                .Include(r => r.GrievanceStatus)
                .Include(r => r.GrievanceCategory)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .Select(a => new
                {
                    a.GrievanceNumber,
                    a.District.Name,
                    DateReceived = ((DateTime)a.DateReceived).ToString("dd.MM.yyyy"),
                    a.ReceiverName,
                    a.ReceiverAddress,
                    a.ReceiverTelephone,
                    a.NationalId,
                    Admissibility = a.Admissibility.Description,
                    a.ClaimantFullName,
                    a.ClaimantAddress,
                    a.ClaimantTelephone,
                    a.ClaimantNationalId,
                    ClaimantType = a.ClaimantType.Description,
                    a.GrievanceDescription,
                    Status = a.Status.Description
                }).ToListAsync();


            string sFileName = @"Grievances";

            return ExportCSV(_data, sFileName + ".csv");


        }

        public FileContentResult ExportCSV<TEntity>(IEnumerable<TEntity> entity, string fileName)
        {
            return null;

            /*try
            {
                var path = _config["DirectorySettings:SharedFilesFolder"];
                var filepath = path + fileName;

                using (var writer = new StreamWriter(filepath))
                {
                    using var csv = new CsvWriter(writer, CultureInfo.CurrentCulture);
                    csv.WriteRecords(entity ?? new List<TEntity>());
                }
                byte[] filedata = System.IO.File.ReadAllBytes(filepath);
                string contentType = MimeMapping.MimeUtility.GetMimeMapping(filepath);
                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = fileName,
                    Inline = true,
                };
                Response.Headers.Add("Content-Disposition", cd.ToString());

                return File(filedata, contentType);
            }
            catch
            {
                return null;
            }*/
        }

    }
}
