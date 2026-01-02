using System.Linq.Expressions;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Area("ThirdParty")]
    [Authorize]
    public class ThirdPartyDevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public ThirdPartyDevicesController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        public async Task<IActionResult> Index(DataCollectionFirmDevicesViewModel vm)
        {

            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();
            Expression<Func<DataCollectionFirmDevice, bool>> data = x => x.PartnerId == partnerId;

            var userid = User.GetUserId();

            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();
            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view assigned Third Party Devices";
                return RedirectToAction("Index", "Households", new { area = "Thirdparty" });
            }
            else
            {
                if (!string.IsNullOrEmpty(vm.Username))
                    data = data.And(i => i.Partner.PartnerName == vm.Username);
                if (!string.IsNullOrEmpty(vm.Name))
                    data = data.And(i => i.Device.Name == vm.Name);
                if (!string.IsNullOrEmpty(vm.Email))
                    data = data.And(i => i.Partner.Email.Contains(vm.Email));
                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                    data = data.And(i => i.Partner.Telephone == vm.PhoneNumber);

                //Filter based on partners
                data = data.And(i => i.PartnerId == partneruser.PartnerId);

                if (vm.StatusId != null)
                {
                    data = data.And(i => i.StatusId == vm.StatusId);
                }
                var pageSize = vm.PageSize ?? 20;
                var page = vm.Page ?? 1;

                vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices.Include(e => e.CreatedBy)
                    .Include(e => e.Device.Type)
                    .Include(e => e.Partner)
                    .Include(e => e.ModifiedBy)
                    .Include(e => e.Status)
                    .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);
                ViewBag.PageSize = this.GetPager(vm.PageSize);
                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
                ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

                return View(vm);
            }
        }


        public async Task<IActionResult> AssignedEnumeratorDevices(EnumeratorDevicesViewModel vm)
        {
            var userid = User.GetUserId();
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();
            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();

            Expression<Func<EnumeratorDevice, bool>> filter = x => x.Enumerator.PartnerId == partnerId;
            filter = filter.And(i => i.Enumerator.PartnerId == partneruser.PartnerId);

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
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize)
                .ToListAsync();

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
            var userid = User.GetUserId();

            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();
            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view assigned Third Party Devices";
            }

            var devices = await _context.DataCollectionFirmDevices
                .Include(x => x.Device)
                .Where(x => x.PartnerId == partneruser.PartnerId)
                .Select(x => new { x.Id, DisplayName = x.Device.DisplayName })
                .ToListAsync();

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DeviceId"] = new SelectList(devices, "Id", "DisplayName");
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators
                .Include(e => e.EnumeratorDevices)
                .ThenInclude(ed => ed.Status)
                .Where(e => !e.EnumeratorDevices.Any(ed => ed.Status.Description == "Assigned"))
                .Select(e => new { e.EnumeratorId, e.FullName }).ToListAsync(), "Id", "FullName");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Enumerators" || i.Name == "Third Party Supervisors").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(CreateEnumeratorDevicesViewModel vm)
        {

            var userid = User.GetUserId();
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();
            Expression<Func<Enumerator, bool>> data = x => x.PartnerId == partnerId;

            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();

            var assignedEnumerators = await _context.EnumeratorDevices.Where(i => i.Status.Description == "Assigned")
                .Select(i => i.EnumeratorId).ToListAsync();

            if (!string.IsNullOrEmpty(vm.Username))
                data = data.And(i => i.Username == vm.Username);

            if (!string.IsNullOrEmpty(vm.Email))
                data = data.And(i => i.Email.ToLower().Contains(vm.Email.ToLower()));

            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                data = data.And(i => i.PhoneNumber == vm.PhoneNumber);

            if (!string.IsNullOrEmpty(vm.RoleId))
                data = data.And(i => i.RoleId == vm.RoleId);

            if (vm.StateId != null)
            {
                data = data.And(i => i.RegistrationCentre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                data = data.And(i => i.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                data = data.And(i => i.RegistrationCentre.DistrictId == vm.DistrictId);
            }

            var devices = await _context.DataCollectionFirmDevices
                .Include(x => x.Device)
                .Where(x => x.PartnerId == partneruser.PartnerId)
                .Select(x => new { x.Id, DisplayName = x.Device.DisplayName })
                .ToListAsync();


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["DeviceId"] = new SelectList(devices, "Id", "DisplayName", vm.DataCollectionFirmDeviceId);
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(i => !assignedEnumerators.Contains(i.Id)).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Third Party Enumerators" || i.Name == "Third Party Supervisors").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);

            ModelState.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSave(EnumeratorDevice assigneddevice)
        {
            if (ModelState.IsValid)
            {

                var device = await _context.DataCollectionFirmDevices
                    .Include(x => x.Device)
                    .Where(x => x.Id == assigneddevice.DataCollectionFirmDeviceId)
                    .FirstOrDefaultAsync();

                assigneddevice.CreatedById = User.GetUserId();
                assigneddevice.CreatedOn = DateTime.UtcNow;
                assigneddevice.DataCollectionFirmDeviceId = device.DeviceId;
                await _genericService.AddAsync(assigneddevice);

                TempData["Success"] = "Device Assigned to Enumerator Successfully";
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

            var userid = User.GetUserId();
            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();


            var devices = await _context.DataCollectionFirmDevices
              .Include(x => x.Device)
              .Where(x => x.PartnerId == partneruser.PartnerId)
              .Select(x => new { x.Id, DisplayName = x.Device.DisplayName })
              .ToListAsync();

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(x => x.PartnerId == partneruser.PartnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", enumeratorDevice.EnumeratorId);
            ViewData["DataCollectionFirmDeviceId"] = new SelectList(devices, "Id", "DisplayName", enumeratorDevice.DataCollectionFirmDeviceId);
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

            var userid = User.GetUserId();
            var partneruser = await _context.PartnerUsers.Where(x => x.UserId == userid).FirstOrDefaultAsync();

            var enumerators = await _context.Enumerators
                .Include(e => e.EnumeratorDevices)
                .ThenInclude(ed => ed.Status)
                .Where(e => e.PartnerId == partneruser.PartnerId && !e.EnumeratorDevices.Any(ed => ed.Status.Description == "Assigned"))
                .Select(e => new { e.Id, e.FullName }).ToListAsync();

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumeratorDevice.EnumeratorId);
            ViewData["DataCollectionFirmDeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", enumeratorDevice.DataCollectionFirmDeviceId);
            ViewData["EnumeratorId"] = new SelectList(enumerators, "Id", "FullName", enumeratorDevice.EnumeratorId);
            return View(enumeratorDevice);
        }


        private async Task<bool> EnumeratorDeviceExists(int id)
        {
            return await _context.EnumeratorDevices.AnyAsync(e => e.Id == id);
        }
    }
}
