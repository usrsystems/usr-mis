using BoldReports.ReportDesignerEnums;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing;
using System.Linq.Dynamic.Core;
using USR.Services.Extensions;
using USR.ViewModels.PerformanceTracking;
using USR.ViewModels.Reports.DataSharing;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.Partners.Controllers
{

    [Authorize]
    [Area("Partners")]
    public class PartnerProductivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IExportService _exportService;
        public PartnerProductivityController(ApplicationDbContext context, IExportService exportService, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
            _exportService = exportService;
        }
        public async Task<IActionResult> Index(RegPerformanceViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(d => d.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

            ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

          
            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans.Where(x=>x.PartnerId==User.GetPartnerId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPlanId);

            try
            {
                if (vm.RegistrationPlanId != null)
                {
                    var parameterList = new
                    {
                        TypeId = vm.ReportTypeId,
                        CentreId = vm.RegistrationCentreId,
                        RegistrationPeriodId = vm.RegistrationPlanId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate,
                        PartnerId = User.GetPartnerId()

                    };

                    if (vm.ReportGroupTypeId == 2)
                    {
                        if (vm.ReportTypeId == 1)
                        {
                            var response = await _genericService.QueryAsync<DetailSupervisorPerformanceViewModel>("GetHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {

                                var reportTitle = "Detailed Supervisor Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.Select(i => new
                                    {
                                        SupervisorName = i.Srn,
                                        ApplicantName = i.ApplicantName,
                                        State = i.State,
                                        Region = i.Region,
                                        District = i.District,
                                        SurveyDate = i.SurveyDate,
                                        SupervisedOn = i.SupervisedOn
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }

                                vm.DetailSupervisorPerformanceStats = response.Data.ToPagedList(page, pageSize);
                                return View("Supervisors", vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<SummarySupervisorPerformanceViewModel>("GetHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                var reportTitle = "Summary Supervisor Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.Select(i => new
                                    {
                                        SupervisorName = i.FullName,
                                        TotalEnumeratorsSupervised = i.TotalEnumeratorsSupervised,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageHouseholdPerDay = i.AverageHouseholdsPerDay,
                                        TotalActivityDays = i.TotalActivityDays,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }

                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }

                                vm.SupervisorPerformanceStats = response.Data.ToPagedList(page, pageSize);
                                return View("Supervisors", vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }

                    }
                    else
                    {
                        if (vm.ReportTypeId == 2)
                        {
                            var response = await _genericService.QueryAsync<SummaryEnumeratorPerformanceViewModel>("GetHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                var reportTitle = "Summary Enumerator Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.Select(i => new
                                    {
                                        EnumeratorName = i.FullName,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageHouseholdPerDay = i.AverageHouseholdsPerDay,
                                        TotalActivityDays = i.TotalActivityDays,
                                        AverageMinutesPerHousehold = i.AverageMinutesPerHousehold,
                                        TotalMinutesTaken = i.TotalMinutes,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }
                                vm.EnumeratorPerformanceStats = response.Data.ToPagedList(page, pageSize);
                                return View(vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<DetailEnumeratorPerformanceViewModel>("GetHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {

                                var reportTitle = "Detailed Enumerator Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.Select(i => new
                                    {
                                        EnumeratorName = i.FullName,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageMinutesPerHousehold = i.AverageMinutesPerHousehold,
                                        TotalMinutesTaken = i.TotalMinutes,
                                        RecommenedMinutesPerHousehold = i.RecommendedRegPerMinute,
                                        SurveyDate = i.SurveyDate,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }


                                vm.DetailEnumeratorPerformanceStats = response.Data.ToPagedList(page, pageSize);
                                return View(vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }


        public async Task<IActionResult> EnumeratorHouseholds(int id, HouseholdsListViewModel vm)
        {
            Expression<Func<Household, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(d => d.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (vm.StartDate != null)
            {

                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }

           

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                     h.FirstName.ToLower().Contains(name)
                   || h.LastName.ToLower().Contains(name)
                   || h.OtherNames.ToLower().Contains(name)
               );
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            var reportTitle = "Enumerator Registered Households";
            var query = _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.RegistrationPlan)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(r => r.EnumeratorId == id)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .AsQueryable();
            if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
            {

                var exportdata = (await query.ToListAsync())
                    .Select(i => new
                    {
                        Srn = i.Srn,
                        IdentityNumber = i.IdentityNumber,
                        IdentityType = i.IdentityType.Description ?? "",
                        ApplicantFullName = i.ApplicantFullName,
                        IsApplicantHead = i.IsApplicantHead.Description ?? "",
                        PhoneNumber = i.PhoneNumber,
                        WelfareScore = i.WelfareScore,
                        StateName = i.District.Region.State.Name ?? "",
                        RegionName = i.District.Region.Name ?? "",
                        DistrictName = i.District.Name ?? "",
                        SurveyDate = i.SurveyDate,
                        RecordAge = i.RecordAge
                    });

                vm.ExportOption = null;
                return _exportService.ExportToExcel(exportdata, reportTitle);
            }
            if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
            {
                vm.EnumeratorId = id;
                var exportdata = new ReportGenerateViewModel<HouseholdsListViewModel>
                {
                    Url = this.GetBaseUri() + "PerformanceExport/EnumeratorsHouseholdsReport",
                    User = User.GetDisplayName(),
                    Source = this.GetBaseUri(),
                    Method = "POST",
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = vm
                };

                byte[] pdf = await _exportService.ExportPageToPdf(exportdata);

                return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }


            vm.Households = await query.ToPagedListAsync(page, pageSize);


            return View(vm);
        }



        public async Task<IActionResult> SupervisorHouseholds(int id, HouseholdsListViewModel vm)
        {

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            Expression<Func<Household, bool>> filter = x => true;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (vm.StartDate != null)
            {

                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                     h.FirstName.ToLower().Contains(name)
                   || h.LastName.ToLower().Contains(name)
                   || h.OtherNames.ToLower().Contains(name)
               );
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            var reportTitle = "Supervisor Supervised Households";
            var query = _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(r => r.SupervisorId == id)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .AsQueryable();

            if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
            {
                var exportdata = (await query.ToListAsync()).Select(i => new
                {
                    Srn = i.Srn,
                    IdentityNumber = i.IdentityNumber,
                    IdentityType = i.IdentityType.Description ?? "",
                    ApplicantFullName = i.ApplicantFullName,
                    IsApplicantHead = i.IsApplicantHead.Description,
                    PhoneNumber = i.PhoneNumber,
                    WelfareScore = i.WelfareScore,
                    StateName = i.District.Region.State.Name ?? "",
                    RegionName = i.District.Region.Name ?? "",
                    DistrictName = i.District.Name ?? "",
                    SurveyDate = i.SurveyDate,
                    RecordAge = i.RecordAge,
                    SupervisedOn = i.SupervisedOn
                });

                vm.ExportOption = null;
                return _exportService.ExportToExcel(exportdata, reportTitle);
            }
            if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
            {
                vm.EnumeratorId = id;
                var exportdata = new ReportGenerateViewModel<HouseholdsListViewModel>
                {
                    Url = this.GetBaseUri() + "PerformanceExport/supervisors-households",
                    User = User.GetDisplayName(),
                    Source = this.GetBaseUri(),
                    Method = "POST",
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = vm
                };

                byte[] pdf = await _exportService.ExportPageToPdf(exportdata);

                return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }

            vm.Households = await query.ToPagedListAsync(page, pageSize);
            return View(vm);
        }



        public async Task<IActionResult> DailyPerformance(RegPerformanceViewModel vm)
        {
            try
            {
                ViewBag.PageSize = this.GetPager(vm.PageSize);

                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);

                ViewData["Title"] = "Daily Productivity Registration Report";

                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

                ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

                ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

                ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Where(x=>x.PartnerId==User.GetPartnerId()).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPeriodId);


                var accessLevel = User.GetAccessLevelId();

                var userStateId = User.GetStateId();

                if (accessLevel.Equals("S"))
                {
                    vm.StateId = User.GetStateId();
                }
                if (accessLevel.Equals("R"))
                {
                    vm.RegionId = User.GetUserRegionId();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictId = User.GetDistrictId();
                    vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (vm.StateId != null)
                {
                    ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                }

                if (vm.RegionId != null)
                {
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                }
              

                if (vm.ReportTypeId != null)
                {

                    var parameterList = new
                    {
                        GroupType = vm.ReportGroupTypeId,
                        RegistrationCentreId = vm.RegistrationCentreId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate,
                        PartnerId = User.GetPartnerId()
                    };

                    var rs = await _genericService.QueryAsync<dynamic>("GetDataCollectionDailyProductivity", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        var json = JsonConvert.SerializeObject(rs.Data);
                        var reportTitle = "Households Daily Productivity Report";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {
                            DataTable dataTable = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(dataTable, reportTitle);
                        }

                        ViewBag.Data = json;
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }

            return View(vm);
        }
    }
}

