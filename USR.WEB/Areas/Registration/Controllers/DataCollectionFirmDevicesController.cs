using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.Net;
using AspNetCoreGeneratedDocument;
using USR.Business.Migrations;
using Syncfusion.XlsIO.Implementation.XmlSerialization;
using USR.Business.Models;

namespace USR.WEB.Areas.Registration.Controllers
{

    [Area("Registration")]
    [Authorize]
    public class DataCollectionFirmDevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IExcelService _excelService;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IWebHostEnvironment _environment;

        public DataCollectionFirmDevicesController(ApplicationDbContext context, 
            GenericService genericService, IExcelService excelService,IMapper mapper,
            IFileService fileService, IWebHostEnvironment environment)
        {
            _context = context;
            _genericService = genericService;
            _excelService = excelService;
            _fileService = fileService;
            _mapper = mapper;
            _environment = environment;
        }

        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index (DataCollectionFirmDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Partner.PartnerName == vm.Username);
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Partner.Email.Contains(vm.Email));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Partner.Telephone == vm.PhoneNumber);
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices
            .Include(e => e.CreatedBy)
            .Include(e => e.Device.Type)
            .Include(e => e.Partner)
            .Include(e => e.ModifiedBy)
            .Include(e => e.Status)
            .Include(e => e.ReceivedBy)
            .OrderByDescending(i => i.Id)
            .Where(filter)
            .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }
        [HttpGet]
        [Permission("DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> Assign(CreateThirdPartyDevicesViewModel vm)
        {
            var assignedDevices = await _context.DataCollectionFirmDevices
                .Include(x => x.Status).Where(i => i.Status.Code == "Assigned")
                .Select(i => i.DeviceId).ToListAsync();

            var allowedPartners = await _context.SystemSettings.Where(c => c.key== "PartnersAllowedSelfRegistered").Select(c => c.Value).FirstOrDefaultAsync();
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.Devices = await _context.Devices
                .Where(i => !assignedDevices.Contains(i.Id))
                .ToPagedListAsync(page, pageSize);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.Status).Where(x => x.Status.Code == "Approved" && allowedPartners.Contains(x.PartnerType.Code)).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Enumerator" || i.Name == "Supervisor").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:ASSIGN")]
        public async Task<IActionResult> AssignDevice(CreateThirdPartyDevicesViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var assignedstatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "DAS" && i.Code == "Assigned")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                if (vm.SelectedRecordIds == null || vm.SelectedRecordIds.Count == 0)
                {
                    TempData["Error"] = "Please select at least one device to assign";
                    return RedirectToAction(nameof(Assign));
                }
                var devices = new List<DataCollectionFirmDevice>();
                foreach (var id in vm.SelectedRecordIds)
                {
                    var device = _mapper.Map(vm, new DataCollectionFirmDevice());
                    device.CreatedById = User.GetUserId();
                    device.StatusId = assignedstatusId;
                    device.IssuedOn = DateTime.UtcNow;
                    device.CreatedOn = DateTime.UtcNow;
                    device.DeviceId = id;
                    device.Remarks = vm.Remarks;
                    devices.Add(device);
                }
                await _genericService.AddRangeAsync(devices);

                TempData["Success"] = "Device(s) Assigned successfully";
                return RedirectToAction(nameof(Assign));
            }
            return RedirectToAction(nameof(Assign));
        }

        [Permission("DEVICE MANAGEMENT:RETURN")]
        public async Task<IActionResult> Return (DataCollectionFirmDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Partner.PartnerName == vm.Username);
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Partner.Email.Contains(vm.Email));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Partner.Telephone == vm.PhoneNumber);

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.DataCollectionFirmDevices = await _context.DataCollectionFirmDevices
                .Include(e => e.Device.Type)
                .Include(e => e.Partner)
                .Include(e => e.Status)
                .Where(i => i.Status.Code == "Assigned")
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        [HttpPost]
        [Permission("DEVICE MANAGEMENT:RETURN")]
        public async Task<IActionResult> Return (List<int> selectedRecordIds)
        {
            if (selectedRecordIds == null || selectedRecordIds.Count == 0)
            {
                TempData["Error"] = "Please select at least one device to return";
                return RedirectToAction(nameof(Return));
            }

            var returnedStatusId = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "DAS" && x.Code == "Returned").Select(x => x.Id).FirstOrDefaultAsync();

            await _context.DataCollectionFirmDevices
                .Where(x => selectedRecordIds.Contains(x.Id))
                .ExecuteUpdateAsync(x => x.SetProperty(y => y.StatusId, returnedStatusId)
                    .SetProperty(y => y.ReturnedOn, DateTime.UtcNow)
                    .SetProperty(y => y.ReceivedById, User.GetUserId())
                    .SetProperty(y => y.ModifiedById, User.GetUserId())
                    .SetProperty(y => y.ModifiedOn, DateTime.UtcNow)
                );

            TempData["Success"] = "Device  returned successfully";
            return RedirectToAction(nameof(Return));
        }
    }

}