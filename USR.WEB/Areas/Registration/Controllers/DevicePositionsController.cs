using Microsoft.AspNetCore.Mvc;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    public class DevicePositionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public readonly GenericService _genericService;
        public DevicePositionsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(DevicePositionViewModel vm)
        {
            
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(i => i.IsActive== true && i.IsApproved==true).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Where(i => i.IsActive == true ).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View(vm);
        }

    }
}

