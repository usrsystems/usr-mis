using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using USR.Business.Models;
using USR.ViewModels.Reports;

namespace USR.WEB.Areas.Partners.Controllers
{

    [Area("Partners")]
    [Authorize]
    public class RegistrationReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IExportService _exportService;
        private readonly ICompositeViewEngine _compositeViewEngine;

        public RegistrationReportsController(ApplicationDbContext context, IGenericService genericService, IConfiguration configuration, IExportService excelService, ICompositeViewEngine compositeViewEngine)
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
        public async Task<IActionResult> RegistrationEstimates(RegistrationEstimatesViewModel vm)
        {

            Expression<Func<RegistrationEstimatesView, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            filter = filter.And(x => x.PartnerId == User.GetPartnerId());

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
                filter = filter.And(x => x.StateId == vm.StateId);
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = (await _context.Regions.FindAsync(vm.RegionId))?.StateId;
                filter = filter.And(x => x.RegionId == vm.RegionId);
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = (await _context.Districts.FindAsync(vm.DistrictId))?.RegionId;
                vm.StateId = (await _context.Regions.FindAsync(vm.RegionId))?.StateId;
                filter = filter.And(x => x.DistrictId == vm.DistrictId);
            }

            if (vm.RegistrationCentreId != null)
            {
                filter = filter.And(x => x.EnumerationAreaId == vm.RegistrationCentreId);
            }

            if (vm.RegistrationPlanId != null)
            {
                filter = filter.And(x => x.RegistrationPlanId == vm.RegistrationPlanId);
            }

            vm.RegistrationEstimates = await _context.RegistrationEstimatesView.Where(filter).ToPagedListAsync(page, pageSize);


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(_context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")), "Id", "Name", vm.StateId);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Registered Households";
                    var dataExport = vm.RegistrationEstimates.ToList().Select(i => new
                    {
                        RegistrationPoint = i.EnumerationArea,
                        RegistrationPlan = i.RegistrationPlan,
                        i.State,
                        i.District,
                        i.EstimatedHouseholds,
                        i.RegisteredHouseholds,
                        i.ThirdPartyVerified
                    });
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    var dataExport = new ReportGenerateViewModel<RegistrationEstimatesViewModel>
                    {
                        Url = this.GetBaseUri() + "PerformanceExport/RegistrationEstimatesReport",
                        User = User.GetDisplayName(),
                        Source = this.GetBaseUri(),
                        Method = "POST",
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportPageToPdf(dataExport);

                    return File(pdf, "application/pdf", $"RegisteredEstimates-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(x => x.Id == vm.RegistrationCentreId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);

            ViewData["RegistrationPlanId"] = new MultiSelectList(await _context.RegistrationPlans.Where(x => x.PartnerId == User.GetPartnerId()).ToListAsync(), "Id", "Name");
            return View(vm);
        }


        public async Task<IActionResult> EnumeratorHouseholdsSizeReport(EnumeratorStatisticViewViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();
            vm.ReportGroupTypeId ??= 2;


            ViewData["ReportGroupTypeId"] = this.GetReportType(vm.ReportGroupTypeId);

            var parameterList = new
            {
                PartnerId = User.GetPartnerId()
            };

            if (vm.ReportGroupTypeId == 2)
            {
                var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeSummary>("GetEnumeratorHouseholdSizeSummary", parameterList, commandTimeout: 0);
                if (response.Code == 200)
                {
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
                    vm.EnumeratorHouseholdsSizeDetails = response.Data.ToPagedList(page, pageSize);
                }
                else
                {
                    TempData["Error"] = response.Msg;
                    return View(vm);
                }
            }

            return View(vm);
        }


        public async Task<IActionResult> DailyPerformance(RegPerformanceViewModel vm)
        {
            try
            {
                ViewBag.PageSize = this.GetPager(vm.PageSize);

                var partnerId = User.GetPartnerId();

                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);

                ViewData["Title"] = "Daily Productivity Report";

                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

                ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

                ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

                ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Where(x => x.PartnerId == partnerId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPeriodId);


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
                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                }

                if (vm.RegionId != null)
                {
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                }
                if (vm.DistrictId != null)
                {
                    ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
                }

                if (vm.ReportTypeId != null)
                {

                    var parameterList = new
                    {
                        GroupType = vm.ReportGroupTypeId,
                        RegistrationCentreId = vm.RegistrationCentreId,
                        RegistrationPlanId = vm.RegistrationPlanId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate,
                        PartnerId = partnerId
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


        public async Task<IActionResult> AssignedDevices(EnumeratorDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);

           
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }


            filter = filter.And(i => i.Partner.Id == User.GetPartnerId());

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.FirmDevices = await _context.DataCollectionFirmDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Assigned Devices";
                    var dataExport = vm.FirmDevices.Select(i => new
                    {
                        i.Device.Name,
                        i.Device.SerialNumber,
                        i.Device.Type.Description,
                        i.IssuedOn,
                        i.ToBeReturnedOn,
                        i.ReturnedOn,
                        i.CreatedOn,
                        i.CreatedBy.DisplayName,
                        i.Status.Code
                    }).ToList();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    var dataExport = new ReportGenerateViewModel<EnumeratorDevicesViewModel>
                    {
                        Url = this.GetBaseUri() + "PerformanceExport/EnumeratorDevices",
                        User = User.GetDisplayName(),
                        Source = this.GetBaseUri(),
                        Method = "POST",
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportPageToPdf(dataExport);

                    return File(pdf, "application/pdf", $"EnumeratorDevices-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        public async Task<IActionResult> EnumeratorStatistics(EnumeratorStatisticViewViewModel vm)
        {

            Expression<Func<EnumeratorStatisticView, bool>> filter = x => x.EnumeratorId > 0;
            Expression<Func<EnumeratorStatisticView, bool>> filterx = null;


            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            if (vm.FullName != null)
            {
                filterx = x => x.FullName.Contains(vm.FullName);
                filter = filter.And(filterx);
            }
            if (vm.PhoneNumber != null)
            {
                filterx = x => x.PhoneNumber.Contains(vm.PhoneNumber);
                filter = filter.And(filterx);
            }
            if (vm.Username != null)
            {
                filterx = x => x.Username.Contains(vm.Username);
                filter = filter.And(filterx);
            }

            filter = filter.And(i => i.PartnerId == User.GetPartnerId());


            vm.EnumeratorStatistics = await _context.EnumeratorStatisticsView.Where(filter).ToPagedListAsync(page, pageSize);

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Enumerator Statistics";
                    var dataExport = vm.EnumeratorStatistics.ToList().Select(i => new
                    {
                        i.FullName,
                        i.Username,
                        i.PhoneNumber,
                        i.Email,
                        i.RegisteredHouseholds
                    });
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    var dataExport = new ReportGenerateViewModel<EnumeratorStatisticViewViewModel>
                    {
                        Url = this.GetBaseUri() + "PerformanceExport/enumerator-statistics-report1",
                        User = User.GetDisplayName(),
                        Source = this.GetBaseUri(),
                        Method = "POST",
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm,
                    };

                    var pdf = await _exportService.ExportPageToPdf(dataExport);

                    return File(pdf, "application/pdf", $"EnumeratorStatistics-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }
            return View(vm);
        }

    }
}
