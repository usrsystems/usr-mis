using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using USR.ViewModels.Reports;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS")]
    public class ThirdPartyReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IExportService _exportService;
        protected readonly ICompositeViewEngine _compositeViewEngine;

        public ThirdPartyReportsController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, IExportService excelService,
                                ICompositeViewEngine compositeViewEngine)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _exportService = excelService;
            _compositeViewEngine = compositeViewEngine;
        }

        public async Task<IActionResult> RegisteredHouseholds(ThirdPartyHouseholdsListViewModel vm)
        {
            Expression<Func<ThirdPartyHousehold, bool>> filter = x => true;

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
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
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

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                    vm.RegistrationCentreId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

            

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);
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

            var data = _context.ThirdPartyHouseholds
                .Include(r => r.ThirdPartySampleDetail)
                .ThenInclude(r => r.Household)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .AsQueryable();
            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Registered Households";
                    var dataExport = (await data.ToListAsync()).Select(i => new
                    {
                        i.IdentityNumber,
                        i.IdentityTypeId,
                        i.ApplicantFullName,
                        MainPhoneNumber = i.PhoneNumber,
                        State = i.District.Region.State.Name,
                        Region = i.District.Region.Name,
                        District = i.District.Name,
                        i.SurveyDate,
                        i.RecordAge
                    });
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.HouseholdsList = await data.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<ThirdPartyHouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegisteredHouseholdsReport");

                    return File(pdf, "application/pdf", $"RegisteredHouseholds-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.Households = await data.ToPagedListAsync(page, pageSize);
            return View(vm);
        }


        public async Task<IActionResult> RegistrationEstimates(ThirdPartyRegistrationEstimatesViewModel vm)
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
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);


            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Registered Households";
                    var dataExport = await _context.ThirdPartyRegistrationEstimatesView.Select(i => new
                    {
                        i.RegistrationPlan,
                        i.EnumerationArea,
                        i.State,
                        i.District,
                        i.EstimatedHouseholds,
                        i.RegisteredHouseholds,
                        i.PendingRegistration,
                        i.TotalSampleHouseholds
                    }).ToListAsync();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                } else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.RegistrationEstimatesList = await _context.ThirdPartyRegistrationEstimatesView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<ThirdPartyRegistrationEstimatesViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationEstimates");

                    return File(pdf, "application/pdf", $"RegisteredEstimates-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.RegistrationEstimates = await _context.ThirdPartyRegistrationEstimatesView.ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        public async Task<IActionResult> HouseholdsProfile(HouseholdsProfileByGeolocationViewModel vm)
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
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);


            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            vm.HouseholdsProfileByGeolocations = await _context.ThirdPartyHouseholdsProfileByGeolocationView.ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> EnumeratorStatistics(EnumeratorStatisticViewViewModel vm)
        {
            Expression<Func<ThirdPartyEnumeratorStatisticView, bool>> filter = x => true;
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            if (vm.FullName != null)
            {
                filter = filter.And(i => i.FullName.Contains(vm.FullName));
            }
            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }
            if (vm.Username != null)
            {
                filter = filter.And(i => i.Username.Contains(vm.Username));
            }

            vm.ThirdPartyEnumeratorStatistics = await _context.ThirdPartyEnumeratorStatisticsView
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        public async Task<IActionResult> RegistrationProductivity(RegPerformanceViewModel vm)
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
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

            ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

            ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPeriodId);

            try
            {
                if (vm.RegistrationPeriodId != null)
                {
                    var parameterList = new
                    {
                        TypeId = vm.ReportTypeId,
                        CentreId = vm.RegistrationCentreId,
                        RegistrationPeriodId = vm.RegistrationPeriodId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate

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
                                        SupervisorName = i.ApplicantName,
                                        SupervisedOn = i.SupervisedOn
                                    }).ToList();
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    vm.DetailSupervisorPerformanceStatsList = response.Data.ToList();
                                    var dataExport = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ProductivityReport");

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
                                    }).ToList();
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }

                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    vm.SupervisorPerformanceStatsList = response.Data.ToList();
                                    var dataExport = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ProductivityReport");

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
                                    }).ToList();
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    vm.EnumeratorPerformanceStatsList = response.Data.ToList();
                                    var dataExport = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ProductivityReport");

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

                                var reportTitle = "Summary Enumerator Performance";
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
                                    }).ToList();
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    vm.DetailEnumeratorPerformanceStatsList = response.Data.ToList();
                                    var dataExport = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ProductivityReport");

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
    }
}

