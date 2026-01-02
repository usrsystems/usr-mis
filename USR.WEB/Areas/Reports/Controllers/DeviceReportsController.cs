using System.Linq.Expressions;
using USR.Services;
using USR.ViewModels.Reports;

namespace USR.WEB.Areas.Reports.Controllers
{

    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:VERIFICATION")]
    public class DeviceReportsController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        private readonly IDataRequestService _dataRequestService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IExportService _exportService;

        public DeviceReportsController(ApplicationDbContext context, IEmailService emailService, IGenericService genericService, IConfiguration config, IWebHostEnvironment environment, IDataRequestService dataRequestService, UserManager<ApplicationUser> userManager, IExportService exportService)
        {
            _context = context;
            _emailService = emailService;
            _genericService = genericService;
            _config = config;
            _environment = environment;
            _dataRequestService = dataRequestService;
            _userManager = userManager;
            _exportService = exportService;
        }
        public async Task<IActionResult> Index(DeviceListViewModel model)
        {
            Expression<Func<LatestDevicePositionsView, bool>> filter = x => x.Id > 0;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;
            ViewBag.PageSize = this.GetPager(model.PageSize);

            if (model.EnumeratorId != null)
                filter = filter.And(b => b.EnumeratorId == model.EnumeratorId);
            if (model.DeviceId != null)
                filter = filter.And(b => b.DeviceId == model.DeviceId);


            if (model.StartDate != null)
                filter = filter.And(b => b.DeviceTime >= model.StartDate);
            if (model.EndDate != null)
                filter = filter.And(b => b.DeviceTime <= model.EndDate);
            if (!String.IsNullOrEmpty(model.SerialNumber))
                filter = filter.And(b => b.SerialNumber.Contains(model.SerialNumber));

            if (model.ExportOption != null)
            {
                if (model.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Device Positions";
                    var dataExport = await _context.LatestDevicePositionsView.Where(filter).Select(i => new
                    {
                        i.SerialNumber,
                        i.DeviceName,
                        IsActive = i.IsActiveDevice ? "Active" : "Inactive",
                        i.FirstName,
                        i.MiddleName,
                        i.LastName,
                        i.IdNumber,
                        i.Username,
                        i.PhoneNumber,
                        i.Email,
                        i.Longitude,
                        i.Latitude,
                        i.Altitude,
                        i.Accuracy,
                        IsOnline = i.IsOnline ? "Online" : "Offline",
                        DeviceTime = i.DeviceTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToListAsync();
                    model.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (model.ExportOption.Equals("pdf"))
                {
                    model.LatestDevicePositionsList = await _context.LatestDevicePositionsView.Where(filter).ToListAsync();
                    var dataExport = new ReportGenerateViewModel<DeviceListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = model
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/DevicePositions");
                    model.ExportOption = null;
                    return File(pdf, "application/pdf", $"DevicePositions-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            model.LatestDevicePositions = await _context.LatestDevicePositionsView.Where(filter).ToPagedListAsync(page, pageSize);

            ViewData["DeviceId"] = new SelectList(await _context.Devices.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DeviceId);
            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, model.PartnerId);
            ViewData = await selectHelper.setRegistrationPlans(ViewData, model.PartnerId, model.RegistrationPlanId);
            ViewData = await selectHelper.setRegistrationCentres(ViewData, model.RegistrationPlanId, model.RegistrationCentreId);
            ViewData = await selectHelper.setSupervisors(ViewData, model.RegistrationCentreId, model.SupervisorId);
            ViewData = await selectHelper.setEnumerators(ViewData, model.SupervisorId, model.EnumeratorId);

            return View(model);

        }

        public async Task<IActionResult> DataCollectionFirmDevices (DataCollectionFirmDevicesViewModel vm)
        {
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(i => i.Id == vm.DistrictId).Select(i => i.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }

            if (vm.PartnerId != null)
                filter = filter.And(i => i.PartnerId == vm.PartnerId);

            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Partner.PartnerName == vm.Username);

            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Device.Name == vm.Name);

            if (!string.IsNullOrEmpty(vm.DeviceSerialNumber))
                filter = filter.And(i => i.Device.SerialNumber.Contains(vm.DeviceSerialNumber));

            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Partner.Email.Contains(vm.Email));

            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.Partner.Telephone == vm.PhoneNumber);

            if (vm.StateId != null)
                filter = filter.And(i => i.Partner.District.Region.StateId == vm.StateId);
            if (vm.RegionId != null)
                filter = filter.And(i => i.Partner.District.RegionId == vm.RegionId);
            if (vm.DistrictId != null)
                filter = filter.And(i => i.Partner.DistrictId == vm.DistrictId);


            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;
            var query = _context.DataCollectionFirmDevices.Include(e => e.CreatedBy)
                        .Include(e => e.Device.Type)
                        .Include(e => e.Partner)
                        .Include(e => e.ModifiedBy)
                        .Include(e => e.Status)
                        .OrderByDescending(i => i.Id)
                        .Where(filter)
                        .AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Data Collection Firm Devices";
                    var dataExport = await query.Select(i => new
                    {
                        i.Partner.PartnerName,
                        i.Device.Name,
                        i.Device.SerialNumber,
                        i.Device.Type.Description,
                        i.IssuedOn,
                        i.ToBeReturnedOn,
                        i.ReturnedOn,
                        i.CreatedOn,
                        i.CreatedBy.DisplayName,
                        DeviceStatus = i.Status.Code
                    }).ToListAsync();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.DataCollectionFirmDevicesList = await query.ToListAsync();
                    var model = new ReportGenerateViewModel<DataCollectionFirmDevicesViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(model, "PerformanceExport/DataCollectionFirmDevices");
                    vm.ExportOption = null;

                    return File(pdf, "application/pdf", $"DataCollectionFirmDevices-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }
            var selectHelper = new SelectHelperService(_context);
            ViewData = await selectHelper.setPartners(ViewData, vm.PartnerId);
            ViewData = await selectHelper.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, vm.CommunityId);
            vm.DataCollectionFirmDevices = await query.ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        public async Task<IActionResult> EnumeratorDevices (EnumeratorDevicesViewModel vm)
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
            var data = _context.EnumeratorDevices.Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.Enumerator.UserType)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .AsQueryable();

            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Enumerator Devices";
                    var dataExport = await data.Select(i => new
                    {
                        i.Enumerator.FullName,
                        Role = (i.Enumerator.UserType.Code == "Supervisors") ? "Supervisor" : "Enumerator",
                        i.Device.Name,
                        i.Device.SerialNumber,
                        i.Device.Type.Description,
                        i.IssuedOn,
                        i.ToBeReturnedOn,
                        i.ReturnedOn,
                        i.CreatedOn,
                        i.CreatedBy.DisplayName,
                        i.Status.Code
                    }).ToListAsync();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.EnumeratorDevicesList = await data.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<EnumeratorDevicesViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/EnumeratorDevices");
                    vm.ExportOption = null;

                    return File(pdf, "application/pdf", $"EnumeratorDevices-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }

            vm.EnumeratorDevices = await data.ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DAS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            return View(vm);
        }

    }
}
