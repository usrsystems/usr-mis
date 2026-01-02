using ClosedXML.Excel;
using System.Net;
using USR.Business.Models;

namespace USR.Web.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    public class EnumeratorDevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IExcelService _excelService;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        public EnumeratorDevicesController(ApplicationDbContext context, 
            GenericService genericService, IExcelService excelService,IMapper mapper,
            IFileService fileService, IWebHostEnvironment environment)
        {
            _context = context;
            _genericService = genericService;
            _excelService = excelService;
            _fileService = fileService;
            _environment = environment;
            _mapper = mapper;

        }

        // GET: Admin/EnumeratorDevices
        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(EnumeratorDevicesViewModel vm)
        {
            Expression<Func<EnumeratorDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Enumerator.Username == vm.Username);
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Enumerator.Email.Contains(vm.Email));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber == vm.PhoneNumber);
            if (!string.IsNullOrEmpty(vm.EnumeratorName))
                filter = filter.And(i => i.Enumerator.FirstName.Contains(vm.EnumeratorName) || i.Enumerator.MiddleName.Contains(vm.EnumeratorName) || i.Enumerator.LastName.Contains(vm.EnumeratorName));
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
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.Enumerator.Partner.Id == vm.PartnerId);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.EnumeratorDevices = await _context.EnumeratorDevices.Include(e => e.CreatedBy)
            .Include(e => e.Device.Type)
            .Include(e => e.Enumerator)
            .ThenInclude(e=>e.Role)
            .Include(e => e.ModifiedBy)
            .Include(e => e.Status)
            .Include(e => e.ReceivedBy)
            .OrderByDescending(i => i.Id)
            .Where(filter)
            .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            return View(vm);
        }

        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumeratorDevice = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }

            return View(enumeratorDevice);
        }



        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Assign(CreateEnumeratorDevicesViewModel vm)
        {
            Expression<Func<Partner, bool>> filter = x => x.PartnerType.Code == "DATACOLLECTION" || x.PartnerType.Code == "QUALITYASSURANCE";
            var partnerId = User.GetPartnerId();
            if (partnerId != null)
                filter = filter.And(i => i.Id == partnerId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(filter)
                .Where(i =>  i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName })
                .ToListAsync(), "Id", "PartnerName",vm.PartnerId);
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "USERTYPES" && (i.Code == "Supervisors" || i.Code == "Enumerators")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ModelState.Clear();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> ConfirmDeviceAssigned(CreateEnumeratorDevicesViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var now = DateTime.Now;

                var activePlanAndAssignedToTeam = await _context.EnumerationTeams
                    .Where(i => i.EnumerationTeamAreas.Any(eta => eta.Status.Code == "Assigned" && eta.EnumerationArea.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan.Status.Code == "Open"))
                    .Where(i => i.Members.Any(m => m.EnumeratorId == vm.EnumeratorId))
                    .AnyAsync();

                if (activePlanAndAssignedToTeam == false)
                {
                    TempData["Info"] = "A device cannot be issued to an enumerator/supervisor who is not part of an active registration plan and assigned to an Enumeration Area";
                    return RedirectToAction(nameof(Assign),vm);
                }


                var assigneddevice = await _context.EnumeratorDevices
                   .Include(t => t.Status)
                   .Where(t => t.Status.Code == "Assigned" && t.EnumeratorId == vm.EnumeratorId)
                   .FirstOrDefaultAsync();

                if (assigneddevice != null)
                {
                    TempData["Info"] = "Enumerator/Supervisor already has assigned device. Device cannot be issued to an enumerator/supervisor who is still has an assigned device";
                    return RedirectToAction(nameof(Assign), vm);
                }

                var assignedstatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS" && i.Code == "Assigned").Select(i => i.Id).FirstOrDefaultAsync();
                var device = new EnumeratorDevice();
                device = _mapper.Map(vm, device);
                device.CreatedById = User.GetUserId();
                device.StatusId = assignedstatusId;
                device.DeviceId = vm.DeviceId;
                device.CreatedOn = DateTime.UtcNow;
                await _genericService.AddAsync(device);


                TempData["Success"] = "Device Assigned successfully";

                return RedirectToAction(nameof(Index));
            }
            else
            {
                return RedirectToAction(nameof(Assign), vm);
            }
        }

        // GET: Admin/EnumeratorDevices/Edit/5
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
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
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(x => new { x.Id, x.Name }).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", enumeratorDevice.DeviceId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumeratorDevice.EnumeratorId);
            ViewData["ReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DeviceReturnReason").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", enumeratorDevice.EnumeratorId);
            return View(enumeratorDevice);
        }

        // POST: Admin/EnumeratorDevices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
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
            var returnedStatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS" && i.Code == "Returned").Select(i => i.Id).FirstOrDefaultAsync();
            if (enumeratorDevice.StatusId == returnedStatusId) // If Returned
            {
                enumeratorDevice.ReceivedById = User.GetUserId();
            }
            if (ModelState.IsValid && hasNoError)
            {
                try
                {
                    enumeratorDevice.ModifiedById = User.GetUserId();
                    enumeratorDevice.ModifiedOn = DateTime.UtcNow;
                    enumeratorDevice.DeviceId = enumeratorDevice.DeviceId;
                    await _genericService.UpdateAsync(enumeratorDevice);
                    TempData["Success"] = "Device updated successfully";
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
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName", enumeratorDevice.DeviceId);
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", enumeratorDevice.EnumeratorId);
            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(x => new { x.Id, x.Name }).ToListAsync(), "Id", "Name", enumeratorDevice.DeviceId);

            return View(enumeratorDevice);
        }

        // GET: Admin/EnumeratorDevices/Delete/5
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var enumeratorDevice = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (enumeratorDevice == null)
            {
                return NotFound();
            }

            return View(enumeratorDevice);
        }

        // POST: Admin/EnumeratorDevices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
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

        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Return (EnumeratorDevicesViewModel vm)
        {
            Expression<Func<EnumeratorDevice, bool>> filter = x => true;
            
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);
            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Enumerator.Username == vm.Username);
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber == vm.PhoneNumber);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Enumerator.Email == vm.Email);
            if (!string.IsNullOrEmpty(vm.EnumeratorName))
                filter = filter.And(i => i.Enumerator.FirstName.Contains(vm.EnumeratorName) || i.Enumerator.MiddleName.Contains(vm.EnumeratorName) || i.Enumerator.LastName.Contains(vm.EnumeratorName));

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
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

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.EnumeratorDevices = await _context.EnumeratorDevices
                .Include(d => d.Device)
                .Include(d => d.Enumerator.UserType)
                .Include(d => d.Status)
                .Where(d => d.Status.Code == "Assigned")
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [HttpPost]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Return (List<int> selectedRecordIds)
        {
            if (selectedRecordIds == null || selectedRecordIds.Count == 0)
            {
                TempData["Error"] = "Please select at least one device to return";
                return RedirectToAction(nameof(Return));
            }

            var returnedStatusId = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "DAS" && x.Code == "Returned").Select(x => x.Id).FirstOrDefaultAsync();

            await _context.EnumeratorDevices
                .Where(x => selectedRecordIds.Contains(x.Id))
                .ExecuteUpdateAsync(x => x.SetProperty(y => y.StatusId, returnedStatusId)
                    .SetProperty(y => y.ReturnedOn, DateTime.UtcNow)
                    .SetProperty(y => y.ReceivedById, User.GetUserId())
                    .SetProperty(y => y.ModifiedById, User.GetUserId())
                    .SetProperty(y => y.ModifiedOn, DateTime.UtcNow)
                );

            TempData["Success"] = "Device(s) returned successfully";
            return RedirectToAction(nameof(Return));
        }
    }
}
