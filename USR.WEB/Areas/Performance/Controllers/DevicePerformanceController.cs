using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.Performance.Controllers
{
    [Authorize]
    [Area("Performance")]
    public class DevicePerformanceController : Controller
    {
            private readonly ApplicationDbContext _context;
            private readonly IGenericService _genericService;

        public DevicePerformanceController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public async Task<IActionResult> IndexAsync(DeviceDashboardsFilterViewModel vm)
        {
            // Start all tasks
            var devicetask = _genericService.QuerySingleOrDefaultAsync<DevicesViewModel>("DashboardRegistrationDevices", 0);
            var dctteamtask = _genericService.QuerySingleOrDefaultAsync<DCTTeamViewModel>("DashboardRegistrationDCTTeam", 0);
           
            // Await all in parallel
            await Task.WhenAll(devicetask, dctteamtask);


            if (devicetask.Result?.Code == 200)
                vm.Devices = devicetask.Result.Data;


            if (devicetask.Result?.Code == 200)
                vm.DCTTeam = dctteamtask.Result.Data;

            return View(vm);
        }
    }
}
