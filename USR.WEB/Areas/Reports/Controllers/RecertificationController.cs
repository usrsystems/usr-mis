using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BoldReports.Models.ReportViewer;
using Microsoft.AspNetCore.Authorization;

using USR.Services;
using USR.ViewModels.Reports.DataSharing;

namespace USR.Web.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:RECERTIFICATION")]
    public class RecertificationController : Controller
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public RecertificationController(ApplicationDbContext context, GenericService genericService, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
            _genericService = genericService;
        }
        public async Task<IActionResult> Index(HouseholdsListViewModel vm)
        {
            vm.ReportTypeId ??= 2;

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").ToListAsync(), "Id", "Description", vm.StatusId);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 2, Name = "Summary" }, new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);
            ViewData["Title"] = "Updates Report";

            var accessLevel = User.GetAccessLevelId();
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["ChartTypeId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "CT"), "Code", "Description", vm.ChartTypeId);
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = _context.Regions.Find(vm.RegionId)?.StateId;
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = _context.Districts.Find(vm.DistrictId)?.RegionId;
                vm.StateId = _context.Regions.Find(vm.RegionId)?.StateId;
            }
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
            if (vm.ReportTypeId != null)
            {

                var parameterList = new
                {
                    TypeId = vm.ReportTypeId,
                    StateIds = JsonConvert.SerializeObject(vm.StateIds),
                    DistrictIds = JsonConvert.SerializeObject(vm.DistrictIds),
                    StatusId = vm.StatusId,
                };

                if (vm.ReportTypeId == 1)
                {
                    var rs = await _genericService.QueryAsync<Detailed>("GetRecertificationDetails", parameterList, commandTimeout: 0);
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
                    var rs = await _genericService.QueryAsync<Summary>("GetRecertificationSummary", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }

                ViewData["Title"] = vm.ReportTypeId == 1 ? "Recertification Detailed Report" : "Recertification Summary Report";

            }

            return View(vm);
        }
    }
}
