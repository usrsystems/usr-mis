using BoldReports.ReportDesignerEnums;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Linq.Expressions;
using USR.Business.Models;
using USR.Business.Views;
using USR.Services;
using USR.ViewModels.RegApi;
using USR.ViewModels.Reports;
using USR.ViewModels.Reports.DataSharing;

namespace USR.WEB.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:ADDITIONAL REPORTS")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IExportService _exportService;
        private readonly ICompositeViewEngine _compositeViewEngine;

        public ReportsController(ApplicationDbContext context, IGenericService genericService, IConfiguration configuration, IExportService excelService, ICompositeViewEngine compositeViewEngine)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _exportService = excelService;
            _compositeViewEngine = compositeViewEngine;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> RegisteredHouseholds(HouseholdsListViewModel vm)
        {
            Expression<Func<UsrHousehold, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();

            if (vm.StartDate != null)
                filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date >= vm.StartDate);

            if (vm.EndDate != null)
                filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date <= vm.EndDate);

            if (vm.StateId != null)
                filter = filter.And(i => i.Household.District.Region.StateId == vm.StateId);

            if (vm.RegionId != null)
                filter = filter.And(i => i.Household.District.RegionId == vm.RegionId);

            if (vm.DistrictId != null)
                filter = filter.And(i => i.Household.DistrictId == vm.DistrictId);

            if (vm.CommunityId != null)
                filter = filter.And(i => i.Household.CommunityId == vm.CommunityId);

            
            if (vm.SupervisorId != null)
                filter = filter.And(i => i.Household.Enumerator.SupervisorId == vm.SupervisorId);
            
            if (vm.Srn != null)
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));

            if (vm.PhoneNumber != null)
                filter = filter.And(i => i.Household.PhoneNumber.Contains(vm.PhoneNumber));
            
            if (vm.Name != null)
                filter = filter.And(i => i.Household.ApplicantFullName.Contains(vm.Name));

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                           h.Household.FirstName.ToLower().Contains(name)
                        || h.Household.LastName.ToLower().Contains(name)
                        || h.Household.OtherNames.ToLower().Contains(name)
                    );
                }
            }

            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, vm.CommunityId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "HRS")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", vm.StatusId);

            var data = _context.UsrHouseholds
                .Include(r => r.Household.CreatedBy)
                .Include(r => r.Household.ModifiedBy)
                .Include(r => r.Household.IdentityType)
                .Include(r => r.Household.IsApplicantHead)
                .Include(r => r.Household.District.Region.State)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Registered Households";
                    var dataExport = await data.Select(i => new
                    {
                        i.Household.Srn,
                        i.Household.UniqueId,
                        i.Household.TypeId,
                        i.Household.ApplicantFullName,
                        i.Household.IsApplicantHeadId,
                        i.Household.PhoneNumber,
                        i.Household.WelfareScore,
                        State = i.Household.District.Region.State.Name,
                        District = i.Household.District.Region.Name,
                        i.Household.SurveyDate,
                        i.Household.RecordAge
                    }).ToListAsync();

                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.UsrHouseholdsList = await data.ToListAsync();
                    var model = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/RegisteredHouseholdsReport");

                    return File(pdf, "application/pdf", $"RegisteredHouseholds-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.UsrHouseholds = await data.ToPagedListAsync(page, pageSize);
            return View(vm);
        }


        public async Task<IActionResult> RegistrationEstimates(RegistrationEstimatesViewModel vm)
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
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            Expression<Func<RegistrationEstimatesView, bool>> filter = x => true;

            if (vm.StateId != null)
                filter = filter.And(x => x.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(x => x.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(x => x.DistrictId == vm.DistrictId);
            if (vm.CommunityId != null)
                filter = filter.And(x => x.CommunityId == vm.CommunityId);
            if (vm.PartnerId != null)
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            if (vm.RegistrationPlanId != null)
                filter = filter.And(i => i.RegistrationPlanId == vm.RegistrationPlanId);
            if (vm.RegistrationCentreId != null)
                filter = filter.And(i => i.EnumerationAreaId == vm.RegistrationCentreId);

            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setRegistrationCentres(ViewData, vm.RegistrationPlanId, vm.RegistrationCentreId);
            ViewData = await selectHelper.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, vm.CommunityId);


            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            var data = _context.RegistrationEstimatesView.Where(filter).AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Registration Estimates";
                    var dataExport = await data.Select(i => new
                    {
                        RegistrationPoint = i.EnumerationArea,
                        RegistrationPlan = i.RegistrationPlan,
                        i.State,
                        i.District,
                        i.EstimatedHouseholds,
                        i.RegisteredHouseholds,
                        i.ThirdPartyVerified
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.RegistrationEstimatesList = await data.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<RegistrationEstimatesViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationEstimates");

                    return File(pdf, "application/pdf", $"RegistrationEstimates-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.RegistrationEstimates = await data.ToPagedListAsync(page, pageSize);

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
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);


            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            vm.HouseholdsProfileByGeolocations = await _context.HouseholdsProfileByGeolocationView.ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        public async Task<IActionResult> HouseholdsWithPMT(HouseholdsListViewModel vm)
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
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }

            Expression<Func<Household, bool>> filter = x => true;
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

            if (vm.StateId != null)
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);

            if (vm.RegionId != null)
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

            if (vm.DistrictId != null)
                filter = filter.And(i => i.DistrictId == vm.DistrictId);

            if (vm.CommunityId != null)
                filter = filter.And(i => i.CommunityId == vm.CommunityId);


            if (vm.SupervisorId != null)
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
            if (vm.EnumeratorId != null)
                filter = filter.And(i => i.EnumeratorId == vm.EnumeratorId);

            if (vm.Srn != null)
                filter = filter.And(i => i.Srn.Contains(vm.Srn));

            if (vm.PhoneNumber != null)
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));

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
            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setEnumerators(ViewData, vm.SupervisorId, vm.EnumeratorId);
            ViewData = await selectHelper.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, vm.CommunityId);

            var data = _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.Community.District.Region.State)
                .Where(x => x.WelfareScore > 0)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .AsQueryable();
            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Household With Welfare Score";
                    var dataExport = await data.Select(i => new
                    {
                        i.Srn,
                        i.ApplicantFullName,
                        i.IsApplicantHeadId,
                        i.PhoneNumber,
                        i.WelfareScore,
                        State = i.District.Region.State.Name,
                        District = i.District.Region.Name,
                        i.SurveyDate,
                        i.RecordAge
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.HouseholdsList = await data.ToListAsync();
                    var model = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/HouseholdsWithPMT");
                    vm.ExportOption = null;

                    return File(pdf, "application/pdf", $"HouseholdWithWelfareScore-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.Households = await data.ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> EnumeratorStatistics(EnumeratorStatisticViewViewModel vm)
        {

            Expression<Func<EnumeratorStatisticView, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            if (vm.FullName != null)
                filter = filter.And(x => x.FullName.Contains(vm.FullName));
            if (vm.PhoneNumber != null)
                filter = filter.And(x => x.PhoneNumber.Contains(vm.PhoneNumber));
            if (vm.Username != null)
                filter = filter.And(x => x.Username.Contains(vm.Username));
            if (vm.StateId != null)
                filter = filter.And(x => x.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(x => x.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(x => x.DistrictId == vm.DistrictId);
            if (vm.CommunityId != null)
                filter = filter.And(x => x.CommunityId == vm.CommunityId);
            if (vm.PartnerId != null)
                filter = filter.And(x => x.PartnerId == vm.PartnerId);
            if (vm.RegistrationPlanId != null)
                filter = filter.And(x => x.RegistrationPlanId == vm.RegistrationPlanId);
            if (vm.SupervisorId != null)
                filter = filter.And(x => x.SupervisorId == vm.SupervisorId);

            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setSupervisors(ViewData, vm.RegistrationCentreId, vm.SupervisorId);
            ViewData = await selectHelper.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, vm.CommunityId);

            var data = _context.EnumeratorStatisticsView.Where(filter).AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Enumerator Statistics";
                    var dataExport = await data.Select(i => new
                    {
                        i.FullName,
                        i.Username,
                        i.PhoneNumber,
                        i.Email,
                        i.CommunityName,
                        i.RegisteredHouseholds
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.EnumeratorStatisticsList = await data.ToListAsync();
                    var model = new ReportGenerateViewModel<EnumeratorStatisticViewViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/EnumeratorStatisticsReport");

                    return File(pdf, "application/pdf", $"EnumeratorStatistics-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }
            vm.EnumeratorStatistics = await data.ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> EnumeratorHouseholdsSizeSummary(EnumeratorStatisticViewViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();
            
            vm.ReportGroupTypeId ??= 2; // summary


            ViewData["ReportGroupTypeId"] = this.GetReportType(vm.ReportGroupTypeId);

            var parameterList = new
            {
                vm.PartnerId,
                Name = vm.FullName,
                EnumerationAreaId = vm.RegistrationCentreId,
                vm.RegistrationPlanId,
                vm.SupervisorId,
                vm.PhoneNumber,
                vm.Username,
                vm.NationalIdNo
            };

            if (vm.ReportGroupTypeId == 2) // summary
            {
                var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeSummary>("GetEnumeratorHouseholdSizeSummary", parameterList, commandTimeout: 0);
                if (response.Code == 200)
                {
                    if (vm.ExportOption != null)
                    {
                        if (vm.ExportOption.Equals("excel"))
                        {
                            var reportTitle = "Enumerator Households Size Summary Report";
                            var dataExport = response.Data.Select(i => new
                            {
                                i.EnumeratorName,
                                i.PartnerName,
                                i.TotalHouseholds,
                                i.TotalHouseholdMembers,
                                i.AverageHouseholdSize
                            }).ToList();
                            return _exportService.ExportToExcel(dataExport, reportTitle);
                        }
                        else if (vm.ExportOption.Equals("pdf"))
                        {
                            vm.EnumeratorHouseholdSizeSummaryList = response.Data.ToList();
                            var model = new ReportGenerateViewModel<EnumeratorStatisticViewViewModel>
                            {
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri(),
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };
                            byte[] pdf = await _exportService.ExportViewToPdf(model, $"PerformanceExport/EnumeratorHouseholdsSizeSummary");

                            return File(pdf, "application/pdf", $"EnumeratorHouseholdSizeSummary-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }
                    }
                    vm.EnumeratorHouseholdsSizeSummary = response.Data.ToPagedList(page, pageSize);
                }
                else
                {
                    TempData["Error"] = response.Msg;
                    return View(vm);
                }
            }
            else
            {
                var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeDetail>("GetEnumeratorHouseholdSizeDetails", parameterList, commandTimeout: 0);
                if (response.Code == 200)
                {
                    if (vm.ExportOption != null)
                    {
                        if (vm.ExportOption.Equals("excel"))
                        {
                            var reportTitle = "Enumerator Households Size Detailed Report";
                            var dataExport = response.Data.Select(i => new
                            {
                                i.EnumeratorName,
                                i.Srn,
                                i.ApplicantName,
                                i.IdentityNumber,
                                i.HouseholdSize,
                                i.PhoneNumber,
                                i.State,
                                i.Region,
                                i.District,
                                i.Community
                            }).ToList();
                            return _exportService.ExportToExcel(dataExport, reportTitle);
                        }
                        else if (vm.ExportOption.Equals("pdf"))
                        {
                            vm.EnumeratorHouseholdsSizeDetailsList = response.Data.ToList();
                            var model = new ReportGenerateViewModel<EnumeratorStatisticViewViewModel>
                            {
                                User = User.GetDisplayName(),
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };
                            byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/EnumeratorHouseholdsSizeDetails");

                            return File(pdf, "application/pdf", $"EnumeratorHouseholdSizeDetail-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }
                    }
                    vm.EnumeratorHouseholdsSizeDetails = response.Data.ToPagedList(page, pageSize);
                }
                else
                {
                    TempData["Error"] = response.Msg;
                    return View(vm);
                }
            }

            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setRegistrationCentres(ViewData, vm.RegistrationPlanId, vm.RegistrationCentreId);
            ViewData = await selectHelper.setSupervisors(ViewData, vm.RegistrationCentreId, vm.SupervisorId);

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
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }

            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States
                .Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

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
                                        SupervisorName = i.SupervisorName,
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

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationProductivity");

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

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationProductivity");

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

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationProductivity");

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

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/RegistrationProductivity");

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

        public async Task<IActionResult> DataRequestSharedHouseholds(HouseholdsListViewModel vm)
        {
            Expression<Func<DataRequestSharedHouseholdsView, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (vm.Name != null)
            {
                filter = filter.And(i => i.FirstName.Contains(vm.Name));
            }
            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            var query = _context.DataRequestSharedHouseholdsView.Where(filter).AsQueryable();
            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Data Request Shared Households";
                    var dataExport = await query.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.PhoneNumber,
                        i.WelfareScore,
                        i.State,
                        i.District,
                        i.Community,
                        i.PartnerName
                    }).ToListAsync();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.DataRequestSharedHouseholdsList = await query.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/DataRequestSharedHouseholdsReport");

                    return File(pdf, "application/pdf", $"DataRequestSharedHouseholds-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.DataRequestSharedHouseholds = await query.ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        public async Task<IActionResult> HouseholdsPendingSharing(HouseholdsListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Households Pending Sharing";
                    var dataExport = await _context.HouseholdsPendingSharingView.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.PhoneNumber,
                        i.WelfareScore,
                        i.State,
                        i.District,
                        i.Community
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.HouseholdsPendingSharingList = await _context.HouseholdsPendingSharingView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/HouseholdsPendingSharingReport");

                    return File(pdf, "application/pdf", $"HouseholdsPendingSharing-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.HouseholdsPendingSharing = await _context.HouseholdsPendingSharingView.ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> HouseholdsSharedPendingFeedBack(HouseholdsListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            Expression<Func<SharedHouseholdsPendingFeedBackView, bool>> filter = x => true;
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Srn.Contains(vm.Srn));
            }
            if (vm.Name != null)
            {
                filter = filter.And(i => i.FirstName.Contains(vm.Name));
            }
            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var query = _context.SharedHouseholdsPendingFeedBackView.Where(filter).AsQueryable();
            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Households Shared Pending Feedback";
                    var dataExport = await query.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.PhoneNumber,
                        i.WelfareScore,
                        i.State,
                        i.District,
                        i.Community
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.SharedHouseholdsPendingFeedBackList = await query.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/HouseholdsSharedPendingFeedbackReport");

                    return File(pdf, "application/pdf", $"HouseholdsSharedPendingFeedBack-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.SharedHouseholdsPendingFeedBack = await query.ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> HouseholdsSharedWithFeedBack(HouseholdsListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Households Shared With Feedback";
                    var dataExport = await _context.SharedHouseholdsWithFeedBackView.Select(i => new
                    {
                        i.Srn,
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.PhoneNumber,
                        i.WelfareScore,
                        i.State,
                        i.District,
                        i.Community,
                        i.PartnerName
                    }).ToListAsync();
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.SharedHouseholdsWithFeedBackList = await _context.SharedHouseholdsWithFeedBackView.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<HouseholdsListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/HouseholdsSharedWithFeedbackReport");

                    return File(pdf, "application/pdf", $"HouseholdsSharedWithFeedBack-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.SharedHouseholdsWithFeedBack = await _context.SharedHouseholdsWithFeedBackView.ToPagedListAsync(page, pageSize);

            return View(vm);
        }
        
        public async Task<IActionResult> ProductivityReport(RegPerformanceViewModel vm)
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

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPlanId);

            try
            {
                if (vm.RegistrationPeriodId != null || vm.PartnerId != null)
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
                        PartnerId = vm.PartnerId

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
                                    vm.DetailSupervisorPerformanceStatsList = response.Data.ToList();
                                    var model = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/ProductivityReport");
                                    vm.ExportOption = null;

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
                                    vm.SupervisorPerformanceStatsList = response.Data.ToList();
                                    var model = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/ProductivityReport");
                                    vm.ExportOption = null;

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
                                    vm.EnumeratorPerformanceStatsList = response.Data.ToList();
                                    var model = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/ProductivityReport");
                                    vm.ExportOption = null;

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
                                    vm.DetailEnumeratorPerformanceStatsList = response.Data.ToList();
                                    var dataExport = new ReportGenerateViewModel<RegPerformanceViewModel>
                                    {
                                        User = User.GetDisplayName(),
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/ProductivityReport");
                                    vm.ExportOption = null;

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
