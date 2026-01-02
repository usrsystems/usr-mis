

using USR.ViewModels.Reports;
using USR.ViewModels.Reports.Welfare;
namespace USR.Web.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:WELFARE RANKING")]
    public class USRDatabaseController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;

        public USRDatabaseController(ApplicationDbContext context, GenericService genericService, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(HouseholdsListViewModel vm)
        {
            ViewData["ReportCategory"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ReportCategory")
                .Select(i => new { i.Code, i.Description })
                .ToListAsync(), "Code", "Description");

            ViewData["ReportTypeId"] = new SelectList(new List<FilterParameter> {
                new FilterParameter { Id = 2, Name = "Summary" },
                new FilterParameter { Id = 1, Name = "Detailed" }
            }, "Id", "Name", vm.ReportTypeId);
            ViewData["DisplacementStatus"] = new SelectList(new List<FilterParameter> {
                new FilterParameter { Name = "IDP" },
                new FilterParameter { Name = "Returnee" },
                new FilterParameter { Name = "Refugee" }
            }, "Name", "Name", vm.DisplacementStatus);


            vm.ReportTypeId ??= 2;


            var expressionIdsSelect = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "WELFARESCOREEXPRESSIONS").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description");

            ViewData["CurrentAgeInyearsExpressionId"] = expressionIdsSelect;

            ViewData["AgeInyearsExpressionId"] = expressionIdsSelect;


            ViewData["AgeInMonthsExpressionId"] = expressionIdsSelect;


            ViewData["CurrentAgeInMonthsExpressionId"] = expressionIdsSelect;


            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "USRH").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            ViewData["GenderId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GenderId);

            var BASystemCode = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync();
            ViewData["PregnantId"] = new SelectList(BASystemCode, "Id", "Description", vm.PregnantId);

            ViewData["LactatingId"] = new SelectList(BASystemCode, "Id", "Description", vm.LactatingId);

            ViewData["PrengantLactatingId"] = new SelectList(BASystemCode, "Id", "Description", vm.PrengantLactatingId);

            ViewData["GroupBy"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GB").Select(i => new { i.Id, i.Description }).ToListAsync(), "Code", "Description", vm.StatusId);


            ViewBag.PageSize = this.GetReportsPager(vm.PageSize);

            ViewBag.OrderOptions = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 1, Name = "Ascending" }, new FilterParameter { Id = 2, Name = "Descending" } }, "Id", "Name", vm.OrderId);

            ViewData["Title"] = "USR Database Registration Report";

            var pageSize = vm.PageSize ?? 100;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            var userStateId = User.GetStateId();

            ViewData["StateId"] = new MultiSelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateIds);

            ViewData["ModelTypes"] = new SelectList(await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "PMTRegionModel" && (i.Code == "Urban" || i.Code == "Rural")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.ModelTypeId);
            ViewData["HasPWDsId"] = new SelectList(BASystemCode, "Id", "Description", vm.HasPWDsId);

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
            if (vm.StateIds != null && vm.StateIds.Count > 0)
            {
                ViewData["RegionId"] = new MultiSelectList(await _context.Regions.Where(i => vm.StateIds.Contains(i.StateId ?? 0) && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionIds);
            }

            if (vm.RegionIds != null && vm.RegionIds.Count > 0)
            {
                ViewData["DistrictId"] = new MultiSelectList(await _context.Districts.Where(i => vm.RegionIds.Contains(i.RegionId ?? 0) && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictIds);
            }

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            
            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, vm.PartnerId, vm.RegistrationPlanId);
            ViewData = await selectHelper.setEnumerators(ViewData, vm.SupervisorId, vm.EnumeratorId);

            var orderby = vm.OrderId == 1 ? "Asc" : "Desc";

            vm.OrderBy = orderby;


            var parameterList = new
            {
                TypeId = 1,
                StateIds = System.Text.Json.JsonSerializer.Serialize(vm.StateIds),
                DistrictIds = System.Text.Json.JsonSerializer.Serialize(vm.DistrictIds),
                EnumerationAreaIds = System.Text.Json.JsonSerializer.Serialize(vm.EnumerationAreaIds),
                PlanId = vm.RegistrationPlanId,
                EnumeratorId = vm.EnumeratorId,
                SupervisorId = vm.SupervisorId,
                vm.StatusId,
                DesignationId = vm.ModelTypeId,
                OrderBy = orderby,
                vm.Percentile,
                HasPregantWomenId = vm.PregnantId,
                HasLactingWomenId = vm.LactatingId,
                HasPregnanttLactatingWomenId = vm.PrengantLactatingId,
                vm.GenderId,
                vm.AgeInYears,
                CurrentAgeInYears = vm.CurrentAgeYears,
                vm.AgeInMonths,
                CurrentAgeInMonths = vm.CurrentAgeMonths,
                vm.AgeInyearsExpressionId,
                vm.CurrentAgeInyearsExpressionId,
                vm.AgeInMonthssExpressionId,
                vm.CurrentAgeInMonthsExpressionId,
                vm.DisplacementStatus,
                HasPWDs = vm.HasPWDsId
            };
            if (vm.ReportTypeId == 1)
            {
                if (vm.ReportCategory != null && vm.ReportCategory.Equals("Households"))
                {
                    var rs = await _genericService.QueryAsync<Detailed>("USRHouseholdDetails", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }
                if (vm.ReportCategory != null && vm.ReportCategory.Equals("HouseholdMembers"))
                {
                    var rs = await _genericService.QueryAsync<MembersDetailed>("USRHouseholdMembersDetails", parameterList, commandTimeout: 0);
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
            else
            {
                var rs = await _genericService.QueryAsync<Summary>("UsrHouseholdSummary", parameterList, commandTimeout: 0);
                if (rs.Code == 200)
                {
                    ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }

                ViewData["Title"] = vm.ReportTypeId == 1 ? "Detailed USR Database Registration Report" : "Summary USR Database Registration Report";

            }

            return View(vm);
        }


        public IActionResult Bold(RegistrationViewModel vm)
        {
            return View(vm);
        }



        [Permission("USR DATABASE:VIEW")]
        public async Task<IActionResult> Households(HouseholdsListViewModel vm)
        {
            Expression<Func<UsrHousehold, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 20;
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

            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.Household.PhoneNumber.Contains(vm.PhoneNumber));
            }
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

            if (!string.IsNullOrEmpty(vm.Srn) || !string.IsNullOrEmpty(vm.PhoneNumber) || !string.IsNullOrEmpty(vm.Name))
            {
                vm.UsrHouseholds = await _context.UsrHouseholds
                .Include(r => r.Household.CreatedBy)
                .Include(r => r.Household.ModifiedBy)
                .Include(r => r.Household.IdentityType)
                .Include(r => r.Household.Enumerator.Partner)
                .Include(r => r.Household.IsApplicantHead)
                .Include(r => r.Household.Status)
                .Include(r => r.Household.Community.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            }
            return View(vm);
        }
    }
}
