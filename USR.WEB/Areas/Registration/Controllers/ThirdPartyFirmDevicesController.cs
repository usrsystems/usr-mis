using System.Threading.Tasks;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    public class ThirdPartyFirmDevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public ThirdPartyFirmDevicesController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(DataCollectionFirmDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(i => i.Device.Name == vm.Name);
            }

            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.Partner.Id == vm.PartnerId);
                ViewData["PartnerId"] = new SelectList(_context.Partners.Where(i => i.Id == vm.PartnerId), "Id", "Name", vm.PartnerId);
            }


            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices.Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.Partner)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumeratorDevice = await _context.DataCollectionFirmDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device)
                .Include(e => e.Partner)
                .Include(e => e.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }

            return View(enumeratorDevice);
        }

        public async Task<IActionResult> Assign()
        {

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DeviceId"] = new SelectList(await _context.UnAssignedDevicesView.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Quality Assurance Firm").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(CreateThirdPartyDevicesViewModel vm)
        {

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["DeviceId"] = new SelectList(await _context.UnAssignedDevicesView.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", vm.DataCollectionFirmDeviceId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Quality Assurance Firm").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            ModelState.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSave(DataCollectionFirmDevice thirdPartyFirmDevice)
        {
            if (ModelState.IsValid)
            {
                thirdPartyFirmDevice.CreatedById = User.GetUserId();
                thirdPartyFirmDevice.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(thirdPartyFirmDevice);

                TempData["Success"] = "Device(s) Assigned successfully";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var thirdPartyFirmDevice = await _context.DataCollectionFirmDevices.FindAsync(id);
            if (thirdPartyFirmDevice == null)
            {
                return NotFound();
            }
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", thirdPartyFirmDevice.PartnerId);
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", thirdPartyFirmDevice.DeviceId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", thirdPartyFirmDevice.StatusId);

            return View(thirdPartyFirmDevice);
        }

        // POST: Admin/EnumeratorDevices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DataCollectionFirmDevice thirdPartyFirmDevice)
        {
            if (id != thirdPartyFirmDevice.Id)
            {
                return NotFound();
            }
            bool hasNoError = true;
            if (thirdPartyFirmDevice.ReturnedOn != null && ((DateTime)thirdPartyFirmDevice.ReturnedOn) < thirdPartyFirmDevice.IssuedOn)
            {
                hasNoError = false;
                TempData["Info"] = "Date Returned cannot be earlier than Date Issued";
            }
            if (thirdPartyFirmDevice.ToBeReturnedOn != null && ((DateTime)thirdPartyFirmDevice.ToBeReturnedOn) < thirdPartyFirmDevice.IssuedOn)
            {
                hasNoError = false;
                TempData["Info"] = "Date to be Returned cannot be earlier than Date Issued";
            }
            if (ModelState.IsValid && hasNoError)
            {
                try
                {

                    thirdPartyFirmDevice.ModifiedById = User.GetUserId();
                    thirdPartyFirmDevice.ModifiedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(thirdPartyFirmDevice);

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await EnumeratorDeviceExists(thirdPartyFirmDevice.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", thirdPartyFirmDevice.StatusId);
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", thirdPartyFirmDevice.DeviceId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", thirdPartyFirmDevice.PartnerId);
            return View(thirdPartyFirmDevice);
        }



        private async Task<bool> EnumeratorDeviceExists(int id)
        {
            return await _context.EnumeratorDevices.AnyAsync(e => e.Id == id);
        }
    }
}
