using USR.ViewModels.Enumerators;

namespace USR.Web.Areas.Registration.Controllers
{
    [Area("ThirdParty")]
    [Authorize]
    public class ThirdPartyEnumeratorDevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public ThirdPartyEnumeratorDevicesController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(EnumeratorDevicesViewModel vm)
        {
            Expression<Func<EnumeratorDevice, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Enumerator.Username == vm.Username);
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.DataCollectionFirmDevice.Device.Name == vm.Name);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Enumerator.Email.Contains(vm.Email));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber == vm.PhoneNumber);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.DistrictId == vm.DistrictId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;

            vm.EnumeratorDevices = await _context.EnumeratorDevices.Include(e => e.CreatedBy)
                .Include(e => e.DataCollectionFirmDevice.Device.Type)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);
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

            var enumeratorDevice = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.DataCollectionFirmDevice.Device)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }

            return View(enumeratorDevice);
        }

        public IActionResult Assign()
        {
            var enumerators = await _context.Enumerators
                .Include(i => i.EnumeratorDevices)
                .ThenInclude(i => i.Status)
                .Where(i => !i.EnumeratorDevices.Any(ed => ed.Status.Description == "Assigned"))
                .Select(e => new { e.Id, e.FullName })
                .ToListAsync();
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            ViewData["EnumeratorId"] = new SelectList(enumerators, "Id", "FullName");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(CreateEnumeratorDevicesViewModel vm)
        {
            Expression<Func<Enumerator, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);

            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Email.ToLower().Contains(vm.Email.ToLower()));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            if (!string.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.RoleId == vm.RoleId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.RegistrationCentre.DistrictId == vm.DistrictId);
            }
            var enumerators = await _context.Enumerators
                .Include(i => i.EnumeratorDevices)
                .ThenInclude(i => i.Status)
                .Where(i => !i.EnumeratorDevices.Any(ed => ed.Status.Description == "Assigned"))
                .Where(filter)
                .Select(e => new { e.Id, e.FullName })
                .ToListAsync();

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", vm.DataCollectionFirmDeviceId);
            ViewData["EnumeratorId"] = new SelectList(enumerators, "Id", "FullName", vm.EnumeratorId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            ModelState.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSave(EnumeratorDevice enumeratorDevice)
        {
            if (ModelState.IsValid)
            {
                enumeratorDevice.CreatedById = User.GetUserId();
                enumeratorDevice.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(enumeratorDevice);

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

            var enumeratorDevice = await _context.EnumeratorDevices.FindAsync(id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", enumeratorDevice.EnumeratorId);
            ViewData["DataCollectionFirmDeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", enumeratorDevice.DataCollectionFirmDeviceId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumeratorDevice.EnumeratorId);

            return View(enumeratorDevice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EnumeratorDevice enumeratorDevice)
        {
            if (id != enumeratorDevice.Id)
            {
                return NotFound();
            }
            bool hasNoError = true;
            if (enumeratorDevice.ReturnedOn != null && ((DateTime)enumeratorDevice.ReturnedOn) < enumeratorDevice.IssuedOn)
            {
                hasNoError = false;
                TempData["Info"] = "Date Returned cannot be earlier than Date Issued";
            }
            if (enumeratorDevice.ToBeReturnedOn != null && ((DateTime)enumeratorDevice.ToBeReturnedOn) < enumeratorDevice.IssuedOn)
            {
                hasNoError = false;
                TempData["Info"] = "Date to be Returned cannot be earlier than Date Issued";
            }
            if (ModelState.IsValid && hasNoError)
            {
                try
                {
                    enumeratorDevice.ModifiedById = User.GetUserId();
                    enumeratorDevice.ModifiedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(enumeratorDevice);

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await EnumeratorDeviceExists(enumeratorDevice.Id))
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
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumeratorDevice.EnumeratorId);
            ViewData["DataCollectionFirmDeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", enumeratorDevice.DataCollectionFirmDeviceId);
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", enumeratorDevice.EnumeratorId);
            return View(enumeratorDevice);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumeratorDevice = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.DataCollectionFirmDevice.Device)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }

            return View(enumeratorDevice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enumeratorDevice = await _context.EnumeratorDevices.FindAsync(id);
            _context.EnumeratorDevices.Remove(enumeratorDevice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> EnumeratorDeviceExists(int id)
        {
            return await _context.EnumeratorDevices.AnyAsync(e => e.Id == id);
        }
    }
}
