using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using USR.ViewModels.IBR;
using USR.ViewModels.Reports;
using System.Security.Claims;
using DocumentFormat.OpenXml.Wordprocessing;

namespace USR.WEB.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:BENEFICIARIES")]
    public class IBRReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IExportService _exportService;
        protected readonly ICompositeViewEngine _compositeViewEngine;

        public IBRReportsController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, IExportService excelService,
                                ICompositeViewEngine compositeViewEngine)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _exportService = excelService;
            _compositeViewEngine = compositeViewEngine;
        }

        public async Task<IActionResult> Index (EnrolmentViewModel vm) {
            try {
                var pageSize = vm.PageSize ?? 1000;
                var page = vm.Page ?? 1;

                ViewBag.PageSize = this.GetReportsPager(vm.PageSize);
                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> {
                    new FilterParameter { Id = 2, Name = "Summary" },
                    new FilterParameter { Id = 1, Name = "Detailed" }
                }, "Id", "Name", vm.ReportTypeId);

                ViewData["GroupBy"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GB").ToListAsync(), "Code", "Description", vm.StatusId);
                
                var accessLevel = User.GetAccessLevelId();
                var userStateId = User.GetStateId();

                vm.ReportTypeId ??= 2;

                ViewData["StateId"] = new MultiSelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).ToListAsync(), "Id", "Name", vm.StateIds);

                if (accessLevel.Equals("S"))
                {
                    vm.StateIds = new List<int> { User.GetStateId() ?? 0 };
                }
                if (accessLevel.Equals("R"))
                {
                    vm.RegionIds = new List<int> { User.GetUserRegionId() ?? 0 };
                    vm.StateIds = await (from r in _context.Regions where vm.RegionIds.Contains(r.Id) select r.StateId ?? 0).ToListAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictIds = new List<int> { User.GetDistrictId() ?? 0 };
                    vm.RegionIds = await (from d in _context.Districts where vm.DistrictIds.Contains(d.Id) select d.RegionId ?? 0).ToListAsync();
                    vm.StateIds = await (from r in _context.Regions where vm.RegionIds.Contains(r.Id) select r.StateId ?? 0).ToListAsync();
                }
                if (vm.StateIds != null && vm.StateIds.Count > 0)
                {
                    ViewData["RegionId"] = new MultiSelectList(await _context.Regions.Where(i => vm.StateIds.Contains(i.StateId ?? 0) && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).ToListAsync(), "Id", "Name", vm.RegionIds);
                }

                if (vm.RegionIds != null && vm.RegionIds.Count > 0)
                {
                    ViewData["DistrictId"] = new MultiSelectList(await _context.Districts.Where(i => vm.RegionIds.Contains(i.RegionId ?? 0) && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).ToListAsync(), "Id", "Name", vm.DistrictIds);
                }
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
               
                var partnerUserIsUnder = await _context.PartnerUsers.Where(pu => pu.UserId.Equals(userId)).FirstOrDefaultAsync();
              
                ViewData["Partners"] = new MultiSelectList(await (from p in _context.Partners select new { p.PartnerName, p.Id }).ToListAsync());
             
                if (partnerUserIsUnder != null) {
                    var allowedProgrammes = await ( from pp in _context.PartnerProgrammes
                        where pp.PartnerId.Equals(partnerUserIsUnder)
                        select pp.Id ).ToListAsync();
                    vm.ProgrammeIds = (from input in vm.ProgrammeIds where allowedProgrammes.Contains(input) select input).ToList();
                    ViewData["ProgrammeIds"] = new MultiSelectList(vm.ProgrammeIds, allowedProgrammes);
                }
                else {
                    ViewData["ProgrammeIds"] = new MultiSelectList(await _context.PartnerProgrammes.ToListAsync(), "Id", "Name", vm.ProgrammeIds);
                }
               
                if (vm.ReportTypeId != null) 
                {
                    if (vm.ReportTypeId == 1)
                    {
                        var parameterList = new
                        {
                            StateIds = System.Text.Json.JsonSerializer.Serialize(vm.StateIds),
                            DistrictIds = System.Text.Json.JsonSerializer.Serialize(vm.DistrictIds)
                        };
                        var rs = await _genericService.QueryAsync<EnrolledBeneficiaryView>("BeneficiaryDetails", parameterList, commandTimeout: 0);
                        if (rs.Code == 200)
                        {
                            ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                        }
                        else
                        {
                            TempData["Error"] = rs.Msg;
                        }
                    }
                    if (vm.ReportTypeId == 2) {
                        var parameterList = new
                        {
                            StateIds = System.Text.Json.JsonSerializer.Serialize(vm.StateIds),
                            DistrictIds = System.Text.Json.JsonSerializer.Serialize(vm.DistrictIds)
                        };
                        if (vm.GroupBy == null || vm.GroupBy.Equals("State"))
                        {
                            var rs = await _genericService.QueryAsync<SummaryState>("BeneficiarySummaryState", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }
                            else
                            {
                                TempData["Error"] = rs.Msg;
                            }
                        }
                        else if (vm.GroupBy.Equals("Region"))
                        {
                            var rs = await _genericService.QueryAsync<SummaryRegions>("BeneficiarySummaryRegions", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }
                            else
                            {
                                TempData["Error"] = rs.Msg;
                            }
                        }
                        else if (vm.GroupBy.Equals("District"))
                        {
                            var rs = await _genericService.QueryAsync<SummaryDistricts>("BeneficiarySummaryDistricts", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }
                            else
                            {
                                TempData["Error"] = rs.Msg;
                            }
                        }
                        else if (vm.GroupBy.Equals("Village"))
                        {
                            var rs = await _genericService.QueryAsync<Summary>("BeneficiarySummaryVillages", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }
                            else
                            {
                                TempData["Error"] = rs.Msg;
                            }
                        }
                    }
                }
                return View(vm);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                return View(vm);
            }
        }
        public async Task<IActionResult> EnrolledBeneficiaries(BeneficiaryEnrollmentViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Enrolled Beneficiaries";
                    var dataExport = await _context.EnrolledBeneficiaryView.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.BeneficiaryNo,
                        i.EnrolmentDate,
                        i.Programme,
                        i.District,
                        i.EnrolmentStatus
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.BeneficiaryEnrollmentsList = await _context.EnrolledBeneficiaryView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<BeneficiaryEnrollmentViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/EnrolledBeneficiariesReport");

                    return File(pdf, "application/pdf", $"EnrolledBeneficiaries-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }
        
            vm.BeneficiaryEnrollments = await _context.EnrolledBeneficiaryView.ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> ExitedBeneficiaries(BeneficiaryEnrollmentViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Exited Beneficiaries";
                    var dataExport = await _context.ExitedBeneficiaryView.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.BeneficiaryNo,
                        i.EnrolmentDate,
                        i.Programme,
                        i.District,
                        i.EnrolmentStatus
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.BeneficiaryExitsList = await _context.ExitedBeneficiaryView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<BeneficiaryEnrollmentViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ExitedBeneficiariesReport");

                    return File(pdf, "application/pdf", $"ExitedBeneficiaries-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.BeneficiaryExits = await _context.ExitedBeneficiaryView.ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> BeneficiaryPayments(BeneficiaryEnrollmentViewModel vm)
        {
            Expression<Func<BeneficiaryPaymentsView, bool>> filter = x => true;
            
            if (!string.IsNullOrEmpty(vm.NameSearch))
            {
                filter = filter.And(x => x.FirstName.Contains(vm.NameSearch) || x.LastName.Contains(vm.NameSearch) || x.FourthName.Contains(vm.NameSearch) || x.MiddleName.Contains(vm.NameSearch));
            }
            if (!string.IsNullOrEmpty(vm.Srn))
            {
                filter = filter.And(x => x.Srn.Contains(vm.Srn));
            }
            if (!string.IsNullOrEmpty(vm.BeneficiaryNo))
            {
                filter = filter.And(x => x.BeneficiaryNo.Contains(vm.BeneficiaryNo));
            }
            if (!string.IsNullOrEmpty(vm.Programme))
            {
                filter = filter.And(x => x.ProgrammeName.Contains(vm.Programme));
            }
            if (vm.EnrolmentDate != null && vm.EnrolmentDate != DateTime.MinValue)
            {
                filter = filter.And(x => x.EnrolmentDate == vm.EnrolmentDate);
            }
            if (vm.PaymentDate != null && vm.PaymentDate != DateTime.MinValue)
            {
                filter = filter.And(x => x.PaymentDate == vm.PaymentDate);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var data = _context.BeneficiaryPaymentsView.Where(filter)
                .AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Beneficiary Payments";
                    var dataExport = await data.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.BeneficiaryNo,
                        i.EnrolmentDate,
                        // i.Programme,
                        // i.District,
                        // i.EnrolmentStatus
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.BeneficiaryPaymentsList = await data.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<BeneficiaryEnrollmentViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/BeneficiaryPaymentsReport");

                    return File(pdf, "application/pdf", $"BeneficiaryPayments-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.BeneficiaryPayments = await data.ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> BeneficiaryAnalysis(BeneficiaryEnrollmentViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Beneficiary Analysis";
                    var dataExport = await _context.BeneficiaryAnalysisView.Select(i => new
                    {
                        i.ProgrammeName,
                        i.State,
                        i.Region,
                        i.District,
                        i.TotalBeneficiaries,
                        i.TotalDataRequests
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.BeneficiariesAnalysisList = await _context.BeneficiaryAnalysisView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<BeneficiaryEnrollmentViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/BeneficiaryAnalysisReport");

                    return File(pdf, "application/pdf", $"BeneficiaryAnalysis-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.BeneficiariesAnalysis = await _context.BeneficiaryAnalysisView.ToPagedListAsync(page, pageSize);
            return View(vm);
        }
    }
}
