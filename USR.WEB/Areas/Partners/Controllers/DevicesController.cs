namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM DEVICE MANAGEMENT")]
    public class DevicesController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly IGenericService _genericService;
        private readonly ILogService LogService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly IEnumeratorService _enumeratorService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public DevicesController(ApplicationDbContext context, IEnumeratorService enumeratorService, IEmailService emailService, IGenericService genericService, ILogService logService, IConfiguration configuration, IUserService userService, IDBService dbService, UserManager<ApplicationUser> userManager)
        {
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _genericService = genericService;
            LogService = logService;
            _context = context;
            _config = configuration;
            _userService = userService;
            _dbService = dbService;
            _userManager = userManager;

        }

        [Permission("FIRM DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(DevicesListViewModel vm)
        {
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();

            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => x.PartnerId == partnerId;

            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name.ToLower().Contains(vm.Name.ToLower()));

            if (!string.IsNullOrEmpty(vm.Serial))
                filter = filter.And(i => i.Device.SerialNumber.ToLower().Contains(vm.Serial.ToLower()));

            if (vm.TypeId != null)
                filter = filter.And(i => i.Device.TypeId == vm.TypeId);

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var inactivedays = await _context.SystemSettings.Where(x => x.key == "RECOMMENDED.DEVICE.INACTIVITY.DAYS").FirstOrDefaultAsync();
            if (inactivedays != null)
            {
                vm.RecommendedInactivityDays = Convert.ToInt32(inactivedays.Value);
            }

            vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices
                .Include(d => d.CreatedBy)
                .Include(d => d.ModifiedBy)
                .Include(d => d.Status)
                .Include(d => d.Device.Type)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.TypeId);

            return View(vm);
        }


        [Permission("FIRM DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> AssignedEnumeratorDevices(EnumeratorDevicesViewModel vm)
        {


            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;


            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();
            Expression<Func<EnumeratorDevice, bool>> filter = x => x.Enumerator.PartnerId == partnerId;

            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Enumerator.Username == vm.Username);

            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);

            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Enumerator.Email.Contains(vm.Email));

            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber == vm.PhoneNumber);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(_context.Regions.Where(i => i.StateId == vm.StateId), "Id", "Name", vm.RegionId);
            }
            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.Enumerator.Id == vm.EnumeratorId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(_context.Districts.Where(i => i.RegionId == vm.RegionId), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.DistrictId == vm.DistrictId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
          
            vm.EnumeratorDevices = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .Include(e => e.Enumerator)
                .ThenInclude(e => e.Role)
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(x=>x.PartnerId==partnerId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }


        [HttpGet]
        [Permission("FIRM DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> Return(int id)
        {

            var vm = new EnumeratorDevicesViewModel
            {
                EnumeratorDevice = await _context.EnumeratorDevices
                    .Include(e => e.Status)
                    .Include(e => e.CreatedBy)
                    .Include(e => e.Device)
                    .Include(e => e.Device)
                    .Include(e => e.Enumerator.Role)
                    .Include(e => e.Enumerator.RegistrationCentre.District)
                    .Include(e => e.ModifiedBy)
                    .FirstOrDefaultAsync(m => m.Id == id),
                Id = id
            };

            return View(vm);
        }

        [HttpGet]
        [Permission("FIRM DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> EnumeratorDevicesDetails(int id)
        {

            var vm = new EnumeratorDevicesViewModel
            {
                EnumeratorDevice = await _context.EnumeratorDevices
                    .Include(e => e.Status)
                    .Include(e => e.CreatedBy)
                    .Include(e => e.ReceivedBy)
                    .Include(e => e.Device)
                    .Include(e => e.Device)
                    .Include(e => e.Enumerator.Role)
                    .Include(e => e.Enumerator.RegistrationCentre.District)
                    .Include(e => e.ModifiedBy)
                    .FirstOrDefaultAsync(m => m.Id == id),
                Id = id
            };

            return View(vm);
        }

        [HttpPost]
        [Permission("FIRM DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> Return(int id, EnumeratorDevicesViewModel vm)
        {

            try
            {
                var enumeratorDevice = await _context.EnumeratorDevices
                    .Include(e => e.Status)
                    .Include(e => e.Enumerator)
                    .Include(e => e.Device)
                    .FirstOrDefaultAsync(m => m.Id == id);
                if (enumeratorDevice == null)
                {
                    return NotFound();
                }
                enumeratorDevice.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS" && i.Code == "Returned").Select(i => i.Id).FirstOrDefaultAsync();
                enumeratorDevice.ReceivedById = User.GetUserId();
                enumeratorDevice.ModifiedById = User.GetUserId();
                enumeratorDevice.ModifiedOn = DateTime.UtcNow;
                enumeratorDevice.ReturnedOn = vm.ReturnedOn;
                await _genericService.UpdateAsync(enumeratorDevice);
                TempData["Success"] = "Device returned successfully";

            }
            catch (Exception e)
            {
                TempData["Error"] = "An error occurred while processing your request. Contact System administrator";
                ElmahExtensions.RaiseError(e);
            }

            return RedirectToAction("AssignedEnumeratorDevices");
        }

        [Permission("FIRM DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> UnAssignedDevices(EnumeratorDevicesViewModel vm)
        {
            var userId = User.GetUserId();
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            var partnerUser = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();



            var partnerId = User.GetPartnerId();
            Expression<Func<UnAssignedDevicesView, bool>> filter = x => x.PartnerId == partnerId;
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.DisplayName.ToLower().Contains(vm.Name.ToLower()));

            if (!string.IsNullOrEmpty(vm.SerialNumber))
                filter = filter.And(i => i.SerialNumber.ToLower().Contains(vm.SerialNumber.ToLower()));

            if (vm.TypeId != null)
                filter = filter.And(i => i.TypeId == vm.TypeId);


            vm.UnAssignedDevices = await _context.UnAssignedDevicesView
                .Where(filter)
                .OrderByDescending(i => i.Id).ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.TypeId);

            return View(vm);
        }


        [Permission("FIRM DEVICE MANAGEMENT:VIEW")]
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

        //[HttpGet]
        //public async Task<IActionResult> Assign()
        //{
        //    var partnerId = User.GetPartnerId();
        //    var devices = await _context.UnAssignedDevicesView.Where(x => x.PartnerId == partnerId).ToListAsync();

        //    ViewData["StateId"] = new SelectList(_context.States, "Id", "Name");
        //    ViewData["DeviceId"] = new SelectList(devices, "Id", "DisplayName");
        //    ViewData["StatusId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS"), "Id", "Description");
        //    ViewData["RoleId"] = new SelectList(_context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator"), "Id", "Name");

        //    return View();
        //}
        //[HttpPost]


        [Permission("FIRM DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> Assign(CreateEnumeratorDevicesViewModel vm)
        {
            var partnerId = User.GetPartnerId();
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(x => x.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.TypeId);

            ViewData["DeviceId"] = new SelectList(await _context.UnAssignedDevicesView.Where(x => x.PartnerId == partnerId).Select(x => new { x.Id, x.DisplayName }).ToListAsync(), "Id", "DisplayName", vm.DeviceId);
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Where(i => !i.EnumeratorDevices.Any(d => d.Status.Code == "Assigned") && i.PartnerId == partnerId && (i.RoleId == vm.UserTypeId || vm.UserTypeId == null)).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Enumerator" || i.Name == "Supervisor").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.UserTypeId);

            ModelState.Clear();

            vm.RegistrationPeriod = await _context.RegistrationPlans
                .Include(plan => plan.Status)
                .Where(plan => plan.Status.Code == "Open" && plan.PartnerId == partnerId)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("FIRM DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> CreateSave(EnumeratorDevice assignedDevice)
        {
            try
            {
                var partnerId = User.GetPartnerId();
                var activePlan = await _context.RegistrationPlans
                    .Include(plan => plan.Status)
                    .Where(plan => plan.Status.Code == "Open" && plan.PartnerId == partnerId)
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefaultAsync();
                if (activePlan == null)
                {
                    TempData["Info"] = "A device cannot be issued to an enumerator/supervisor who is not part of an active registration plan";
                    return RedirectToAction(nameof(Assign));
                }
                assignedDevice.CreatedById = User.GetUserId();
                assignedDevice.CreatedOn = DateTime.UtcNow;
                assignedDevice.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS" && i.Code == "Assigned").Select(i => i.Id).FirstOrDefaultAsync();
                await _genericService.AddAsync(assignedDevice);
                TempData["Success"] = "Device assigned successfully";
            }
            catch (Exception e)
            {
                TempData["Error"] = "An error occurred while processing your request. Contact System administrator";
                ElmahExtensions.RaiseError(e);
            }
            return RedirectToAction(nameof(AssignedEnumeratorDevices));
        }
    }
}
