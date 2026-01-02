using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using USR.ViewModels.Dashboards;
using static USR.Services.Extensions.ControllerExtensions;

namespace USR.Web.Areas.Dashboards.Controllers
{
    [Area("Dashboards")]
    [Authorize]
    public class MapsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public MapsController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        [Permission("DASHBOARDS:MAPS")]
        public async Task<IActionResult> Index(HouseholdsDashboardsViewModel vm)
        {
            ViewData["Category"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "MDL").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description", vm.Category);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewBag.ReportTypeId = new SelectList(new List<FilterParameter>
            {
                new FilterParameter { Id = 1, Name = "State" },
                new FilterParameter { Id = 2, Name = "Regions / Districts" }
            }, "Id", "Name", vm.GeoLocationId);

            if (vm.StateId != null)
            {
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }
            if (vm.RegionId != null)
            {
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }

            if (!string.IsNullOrEmpty(vm.Category))
            {
                if (vm.Category.Equals("Regions"))
                {
                    return View("Regions");
                }
                if (vm.Category.Equals("Districts"))
                {
                    return View("Districts");
                }
            }
            
            return View();
        }

        public async Task<JsonResult> FirstChart(int? id)
        {
            
            var rs = await _genericService.QueryAsync<FilterData>("DashboardRegistrationState",commandTimeout:0);
            if (rs.Code == 200)
            {
                var mapData = rs.Data.Select(i => new DashboardData
                {
                    code = i.Code,
                    value = i.Households
                }).ToList();

                return Json(mapData);
            }
            else
            {
                return null;
            }
          
        }
        public async Task<JsonResult> Regions(int? id)
        {
            var parameterList = new
            {
                StatusId = id
            };
            var rs = await _genericService.QueryAsync<FilterData>("DashboardRegistrationByRegion", parameterList, commandTimeout: 0);
            if (rs.Code == 200)
            {
                var mapData = rs.Data.Select(i => new DashboardData
                {
                    code = i.Code,
                    value = i.Households
                }).ToList();

                return Json(mapData);
            }
            else
            {
                return null;
            }
        }
        public async Task<JsonResult> Districts(int? id)
        {
            var parameterList = new
            {
                StatusId = id
            };
            var rs = await _genericService.QueryAsync<FilterData>("DashboardRegistrationByDistricts", commandTimeout: 0);
            if (rs.Code == 200)
            {
                var mapData = rs.Data.Select(i => new DashboardData
                {
                    code = i.Code,
                    value = i.Households
                }).ToList();

                return Json(mapData);
            }
            else
            {
                return null;
            }
        }
    }
    public class Geometry
    {
        public string type { get; set; }
        public List<List<List<object>>> coordinates { get; set; }
    }

    public class Properties
    {
        public int FID { get; set; }
        public string District { get; set; }
        public string Dis_code { get; set; }
        public string Region { get; set; }
        public string Reg_code { get; set; }
    }

    public class Feature
    {
        public string type { get; set; }
        public int id { get; set; }
        public Geometry geometry { get; set; }
        public Properties properties { get; set; }
    }

    public class Root
    {
        public string type { get; set; }
        public List<Feature> features { get; set; }
    }
}