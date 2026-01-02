
using USR.Services;
using USR.ViewModels.Reports;
using USR.ViewModels.Reports.DataSharing;
using Detailed = USR.ViewModels.Reports.Feedback.Detailed;
using Summary = USR.ViewModels.Reports.Summary;

namespace USR.Web.Areas.Reports.Controllers {
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:ENROLMENT")]
    public class Feedback : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        public Feedback(ApplicationDbContext context, IGenericService genericService, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _genericService = genericService;
        }
        public async Task<IActionResult> Index(EnrolmentViewModel vm)
        {
            vm.ReportTypeId ??= 2;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 2, Name = "Summary" }, new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);
            ViewData["Title"] = "Enrolled Households Report";
            ViewData["ProgrammeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i=>i.ParentCode== "Programmes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StateId);
            var accessLevel = User.GetAccessLevelId();
            var userStateId = User.GetStateId();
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
                vm.StateIds = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select( r => r.StateId ?? 0).ToListAsync();
            }
            if (vm.StateIds != null && vm.StateIds.Count > 0)
            {
                ViewData["RegionId"] = new MultiSelectList(await _context.Regions
                    .Where(i => vm.StateIds.Contains(i.StateId ?? 0) && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.RegionIds);
            }

            if (vm.RegionIds != null && vm.RegionIds.Count > 0)
            {
                ViewData["DistrictId"] = new MultiSelectList(await _context.Districts
                    .Where(i => vm.RegionIds.Contains(i.RegionId ?? 0) && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.DistrictIds);
            }

            if (vm.ReportTypeId == null) return View(vm);
           
            var parameterList = new {
                StateIds = JsonConvert.SerializeObject(vm.StateIds),
                DistrictIds = JsonConvert.SerializeObject(vm.DistrictIds),
                StatusId = vm.StatusId,
                ProgrammeId=vm.ProgrammeId
            };
            if (vm.ReportTypeId == 1)
            {
                var rs = await _genericService.QueryAsync<Detailed>("GetHouseholdEnrolmentDetails", parameterList,commandTimeout:0);
                if (rs.Code == 200)
                {
                    ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }
            }
            else
            {
                var rs = await _genericService.QueryAsync<Summary>("GetHouseholdEnrolmentSummary", parameterList, commandTimeout: 0);
                if (rs.Code == 200)
                {
                    ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }
                
            }

            ViewData["Title"] =vm.ReportTypeId == 1 ? "Enrolled Households Detailed Report" : "Enrolled Households Summary Report";


            return View(vm);
        }

    }
}
