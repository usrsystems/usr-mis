using DocumentFormat.OpenXml.Office2010.Excel;
using USR.ViewModels.Reports;
using USR.ViewModels.Reports.Registration;
using USR.Services;

namespace USR.Web.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:REGISTRATION")]
    public class RegistrationController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public RegistrationController(ApplicationDbContext context, IGenericService genericService, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(HouseholdsListViewModel vm)
        {
            try
            {

                var pageSize = vm.PageSize ?? 1000;
                var page = vm.Page ?? 1;
                ViewBag.PageSize = this.GetReportsPager(vm.PageSize);

                ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").ToListAsync(), "Id", "Description", vm.StatusId);
                ViewData["ChartTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CT").ToListAsync(), "Code", "Description", vm.ChartTypeId);
                ViewData["GroupBy"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GB").ToListAsync(), "Code", "Description", vm.StatusId);


                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> 
                {
                    new FilterParameter { Id = 2, Name = "Summary" },
                    new FilterParameter { Id = 1, Name = "Detailed" },
                    new FilterParameter { Id = 3, Name = "Raw Data" }
                }, "Id", "Name", vm.ReportTypeId);

                ViewBag.DataTypeId = new SelectList(new List<FilterParameter> 
                {
                    new FilterParameter { Id = 1, Name = "Household Data" },
                    new FilterParameter { Id = 2, Name = "Household Members Data" },
                }, "Id", "Name", vm.ReportTypeId);

                ViewData["Title"] = "Registration Report";

                var accessLevel = User.GetAccessLevelId();

                var userStateId = User.GetStateId();

                vm.ReportTypeId ??= 2;

                ViewData["StateId"] = new MultiSelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateIds);

                if (accessLevel.Equals("S"))
                {
                    vm.StateIds = new List<int> { User.GetStateId() ?? 0 };
                }
                if (accessLevel.Equals("R"))
                {
                    vm.RegionIds = new List<int> { User.GetUserRegionId() ?? 0 };
                    vm.StateIds = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select(r => r.StateId ?? 0).ToListAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictIds = new List<int> { User.GetDistrictId() ?? 0 };
                    vm.RegionIds = await _context.Districts.Where(d => vm.DistrictIds.Contains(d.Id)).Select(d => d.RegionId ?? 0).ToListAsync();
                    vm.StateIds = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select(r => r.StateId ?? 0).ToListAsync();
                }
                Expression<Func<RegistrationCentre, bool>> registrationCentreFilter = i => true;
                
                if (vm.StateIds != null && vm.StateIds.Count > 0)
                {
                    ViewData["RegionId"] = new MultiSelectList(await _context.Regions.Where(i => vm.StateIds.Contains(i.StateId ?? 0) && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionIds);
                    registrationCentreFilter = i => vm.StateIds.Contains(i.StateId ?? 0);
                }

                if (vm.RegionIds != null && vm.RegionIds.Count > 0)
                {
                    ViewData["DistrictId"] = new MultiSelectList(await _context.Districts.Where(i => vm.RegionIds.Contains(i.RegionId ?? 0) && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictIds);
                    registrationCentreFilter = i => vm.RegionIds.Contains(i.District.RegionId ?? 0);
                }
                if (vm.DistrictIds != null && vm.DistrictIds.Count > 0)
                {
                    registrationCentreFilter = i => vm.DistrictIds.Contains(i.DistrictId ?? 0);
                    ViewData["CommunityId"] = new MultiSelectList(await _context.Communities.Where(i => vm.DistrictIds.Contains(i.DistrictId)).Select(i => new { i.Id, i.Name }).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityIds);
                }
                var selectHelper = new SelectHelperService(_context);
                ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
                ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);

                var parameterList = new
                {
                    TypeId = 1,
                    StateIds = System.Text.Json.JsonSerializer.Serialize(vm.StateIds),
                    DistrictIds = System.Text.Json.JsonSerializer.Serialize(vm.DistrictIds),
                    CommunityIds = System.Text.Json.JsonSerializer.Serialize(vm.CommunityIds),
                    EnumerationAreaIds = System.Text.Json.JsonSerializer.Serialize(vm.EnumerationAreaIds),
                    vm.StatusId,
                    vm.StartDate,
                    vm.EndDate,
                    vm.Srn,
                    vm.WelfareScore
                };
                
                if (vm.ReportTypeId != null)
                {
                    if (vm.ReportTypeId == 1)
                    {
                        var rs = await _genericService.QueryAsync<Detailed>("GetHouseholdRegistrationDetails", parameterList, commandTimeout: 0);
                        if (rs.Code == 200)
                        {
                            ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                        }
                        else
                        {
                            TempData["Error"] = rs.Msg;
                        }
                    }
                    else if (vm.ReportTypeId == 2)
                    {
                        if (vm.GroupBy == null || vm.GroupBy.Equals("State"))
                        {
                            var rs = await _genericService.QueryAsync<SummaryState>("HouseholdSummaryStates", parameterList, commandTimeout: 0);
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
                            var rs = await _genericService.QueryAsync<SummaryDistricts>("HouseholdSummaryDistricts", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }

                        }
                        else if (vm.GroupBy.Equals("Village"))
                        {
                            var rs = await _genericService.QueryAsync<Summary>("HouseholdSummaryVillages", parameterList, commandTimeout: 0);
                            if (rs.Code == 200)
                            {
                                ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            }
                        }
                    }
                    else if (vm.ReportTypeId == 3)
                    {

                        if (vm.DataTypeId == 1)
                        {
                            Expression<Func<HouseholdDataView, bool>> filter = x => true;
                            if (vm.StateIds != null && vm.StateIds.Count > 0)
                            {
                                var str = await (from s in _context.States where vm.StateIds.Contains(s.Id) select s.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.State));
                            }

                            if (vm.RegionIds != null && vm.RegionIds.Count > 0)
                            {
                                var str = await (from r in _context.Regions where vm.RegionIds.Contains(r.Id) select r.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.Region));
                            }
                            if (vm.DistrictIds != null && vm.DistrictIds.Count > 0)
                            {
                                var str = await (from d in _context.Districts where vm.DistrictIds.Contains(d.Id) select d.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.District));
                            }

                            var allhouseholds = await _context.HouseholdDataView.Where(filter).ToPagedListAsync(page, pageSize);

                            ViewBag.Pages = this.GetReportsPages(allhouseholds.PageCount, page);

                            ViewBag.Data = JsonConvert.SerializeObject(allhouseholds);

                        }
                        else // members
                        {
                            Expression<Func<HouseholdMembersDataView, bool>> filter = x => true;
                            if (vm.StateIds != null && vm.StateIds.Count > 0)
                            {
                                var str = await _context.States.Where(s => vm.StateIds.Contains(s.Id)).Select(s => s.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.State));
                            }

                            if (vm.RegionIds != null && vm.RegionIds.Count > 0)
                            {
                                var str = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select(r => r.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.Region));
                            }
                            if (vm.DistrictIds != null && vm.DistrictIds.Count > 0)
                            {
                                var str = await _context.Districts.Where(d => vm.DistrictIds.Contains(d.Id)).Select(d => d.Name).ToListAsync();
                                filter = filter.And(i => str.Contains(i.District));
                            }

                            var allhouseholdsmembers = await _context.HouseholdMembersDataView.Where(filter).ToPagedListAsync(page, pageSize);

                            ViewBag.Pages = this.GetReportsPages(allhouseholdsmembers.PageCount, page);

                            ViewBag.Data = JsonConvert.SerializeObject(allhouseholdsmembers);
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

    }
}