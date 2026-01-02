using System.Linq.Expressions;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("DCT SELF REGISTRATION:VIEW")]
    public class SelfRegistrationEnumeratorsController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly GenericService _genericService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ILogService _logService;
        private readonly IDBService _dbService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        private readonly IPdfService _pdfService;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IEnumeratorService _enumeratorService;
        private readonly IQRCodeGenerationService _qrService;
        public SelfRegistrationEnumeratorsController(ApplicationDbContext context, IQRCodeGenerationService qrService, IEmailService emailService, GenericService genericService, IEnumeratorService enumeratorService, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ILogService logService, IDBService dbService, IConfiguration config, IWebHostEnvironment environment, IRazorViewRenderer viewRender, IPdfService pdfService)
        {
            _context = context;
            _emailService = emailService;
            _genericService = genericService;
            _userManager = userManager;
            _roleManager = roleManager;
            _logService = logService;
            _dbService = dbService;
            _config = config;
            _environment = environment;
            _viewRender = viewRender;
            _enumeratorService = enumeratorService;
            _pdfService = pdfService;
            _qrService = qrService;

        }


        [Permission("DCT SELF REGISTRATION:VIEW")]
        public async Task<IActionResult> Index(SelfRegistrationListModel model)
        {
            var statuses = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Code, i.Description }).ToListAsync();
            var pendingStatusId = statuses.Where(i => i.Code == "Pending").Select(i => i.Id).FirstOrDefault();
            Expression<Func<SelfRegisteredEnumerator, bool>> filter = x => x.StatusId == pendingStatusId;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            if (model.RegionId != null)
                filter = filter.And(b => b.District.RegionId == model.RegionId);
            if (model.StateId != null)
                filter = filter.And(b => b.District.Region.StateId == model.StateId);
            if (model.DistrictId != null)
                filter = filter.And(b => b.DistrictId == model.DistrictId);

            if (model.UserTypeId != null)
                filter = filter.And(b => b.UserTypeId == model.UserTypeId);

            if (model.PartnerId != null)
                filter = filter.And(b => b.PartnerId == model.PartnerId);

            if (!string.IsNullOrEmpty(model.PhoneNumber))
                filter = filter.And(b => model.PhoneNumber.Contains(b.PhoneNumber));

            if (!string.IsNullOrEmpty(model.IdNumber))
                filter = filter.And(b => model.IdNumber.Contains(b.IdNumber));

            if (model.StartDate != null)
                filter = filter.And(b => b.CreatedOn >= model.StartDate);
            if (model.EndDate != null)
                filter = filter.And(b => b.CreatedOn <= model.EndDate);

            model.SelfRegisteredEnumerators = await _context.SelfRegisteredEnumerators
                .Include(x => x.District.Region.State)
                .Include(x => x.Status)
                .Include(x => x.UserType)
                .Include(x => x.Partner)
                .OrderByDescending(x => x.Id)
                .Where(filter).ToPagedListAsync(page, pageSize);

            var allowedPartnerTypes = await _context.SystemSettings.Where(i => i.key == "PartnersAllowedSelfRegistered").Select(x => x.Value).SingleOrDefaultAsync();

            allowedPartnerTypes ??= "";
            ViewBag.PageSize = this.GetPager(model.PageSize);

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.UserTypeId);
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", model.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == model.StateId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == model.RegionId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(x => x.DistrictId == model.DistrictId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.CommunityId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => allowedPartnerTypes.Contains(i.PartnerType.Code) && i.IsActive).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", model.PartnerId);
            return View(model);
        }

        [HttpGet]
        [Permission("DCT SELF REGISTRATION:VIEW")]
        public async Task<IActionResult> Details(int id)
        {
            SelfRegistrationListModel model = new SelfRegistrationListModel
            {
                SelfRegisteredEnumerator = await _context.SelfRegisteredEnumerators
                    .Include(x => x.District.Region.State)
                    .Include(x => x.Status)
                    .Include(x => x.UserType)
                    .Include(x => x.Partner)
                    .FirstOrDefaultAsync(x => x.Id == id)
            };

            model.Id = model.SelfRegisteredEnumerator?.Id;

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && !i.Code.Contains("Pend")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Supervisor" && i.PartnerId == model.PartnerId && i.IsActive && i.IsApproved).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");

            return View(model);

        }


        [HttpPost]
        [Permission("DCT SELF REGISTRATION:APPROVAL")]
        public async Task<IActionResult> ApproveConfirmed(int id, SelfRegistrationListModel model)
        {
            try
            {
                var selfRegisteredEnumerator = await _context.SelfRegisteredEnumerators
                    .Include(x => x.District.Region.State)
                    .Include(x => x.UserType)
                    .Include(x => x.Status)
                    .SingleOrDefaultAsync(x => x.Id == id);
                if (selfRegisteredEnumerator == null)
                {
                    TempData["Error"] = "Enumerator/Supervisor not found";
                    return RedirectToAction("Index", new { });
                }

                var approvedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Approved")
                    .Select(i => i.Id)
                    .SingleOrDefaultAsync();
                var password = _enumeratorService.GeneratePin(4);
                var passwordHash = EasyMD5.Hash(password);
                var successAddingEnumerator = await _genericService.QuerySingleOrDefaultAsync<IdName>("ApproveSelfRegisteredDCTUser", new
                {
                    UserId = User.GetUserId(),
                    model.StatusId,
                    model.Id,
                    model.Notes,
                    password,
                    passwordHash,
                    model.ExpiryDate
                });

                if (successAddingEnumerator.Code == 200)
                {
                    if (successAddingEnumerator.Data.Name == "Approved")
                    {
                        await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserApprovalEmail>
                        {
                            Email = new SelfRegisterUserApprovalEmail
                            {
                                FirstName = selfRegisteredEnumerator.FirstName,
                                Title = $"Account Approved successfully {_config.GetSection("HostingSettings:SystemName").Value}",
                                PortalLink = _config["HostingSettings:SystemLink"]!,
                                PortalName = _config["HostingSettings:SystemName"]!,
                                Email = selfRegisteredEnumerator.Email,
                                FullName = selfRegisteredEnumerator.FullName,
                                PhoneNumber = selfRegisteredEnumerator.PhoneNumber,
                                Approval = "Approved",
                                QrCodeContentId = "image-code",
                                Notes = model.Notes,
                                Password = password,
                                UserName = successAddingEnumerator.Data.Id.ToString()
                            },
                            To = selfRegisteredEnumerator.Email,
                            Subject = $"Account Approved successfully {_config.GetSection("HostingSettings:SystemName").Value} ",
                            FirstName = selfRegisteredEnumerator.FirstName,
                            QRCode = await _qrService.GenerateQRCode(successAddingEnumerator.Data.Id.ToString())
                        });
                    }
                    else
                    {
                        await _emailService.SendEmailWithImageAsync(new EmailViewModel<SelfRegisterUserApprovalEmail>
                        {
                            Email = new SelfRegisterUserApprovalEmail
                            {
                                FirstName = selfRegisteredEnumerator.FirstName,
                                Title = $"Your Account Rejected {_config.GetSection("HostingSettings:SystemName").Value}",
                                PortalLink = _config["HostingSettings:SystemLink"]!,
                                PortalName = _config["HostingSettings:SystemName"]!,
                                Email = selfRegisteredEnumerator.Email,
                                FullName = selfRegisteredEnumerator.FullName,
                                PhoneNumber = selfRegisteredEnumerator.PhoneNumber,
                                Approval = "Rejected",
                                Notes = model.Notes,
                                Password = password,
                                QrCodeContentId = "image-code",
                                UserName = successAddingEnumerator.Data.Id.ToString()
                            },
                            To = selfRegisteredEnumerator.Email,
                            Subject = $"Account Rejected {_config.GetSection("HostingSettings:SystemName").Value} ",
                            FirstName = selfRegisteredEnumerator.FirstName,
                            QRCode = await _qrService.GenerateQRCode(successAddingEnumerator.Data.Id.ToString())
                        });
                    }
                    TempData["Success"] = "Approval recorded successfully";
                    return RedirectToAction("Index", new { });
                }
                else
                {
                    TempData["Error"] = successAddingEnumerator.Msg;
                    return RedirectToAction("Details", new { id });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index", new { });
            }
        }

        [Permission("DCT SELF REGISTRATION:VIEW")]
        public async Task<IActionResult> Rejected(SelfRegistrationListModel model)
        {
            var statuses = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Code, i.Description }).ToListAsync();
            var rejectedStatusId = statuses.Where(i => i.Code == "Rejected").Select(i => i.Id).FirstOrDefault();
            Expression<Func<SelfRegisteredEnumerator, bool>> filter = x => x.StatusId == rejectedStatusId;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;
            ViewBag.PageSize = this.GetPager(model.PageSize);

            if (model.RegionId != null)
                filter = filter.And(b => b.District.RegionId == model.RegionId);
            if (model.StateId != null)
                filter = filter.And(b => b.District.Region.StateId == model.StateId);
            if (model.DistrictId != null)
                filter = filter.And(b => b.DistrictId == model.DistrictId);
            if (model.UserTypeId != null)
                filter = filter.And(b => b.UserTypeId == model.UserTypeId);
            if (model.PartnerId != null)
                filter = filter.And(b => b.PartnerId == model.PartnerId);
            if (!string.IsNullOrEmpty(model.PhoneNumber))
                filter = filter.And(b => model.PhoneNumber.Contains(b.PhoneNumber));
            if (!string.IsNullOrEmpty(model.IdNumber))
                filter = filter.And(b => model.IdNumber.Contains(b.IdNumber));
            if (model.StartDate != null)
                filter = filter.And(b => b.CreatedOn >= model.StartDate);
            if (model.EndDate != null)
                filter = filter.And(b => b.CreatedOn <= model.EndDate);

            model.SelfRegisteredEnumerators = await _context.SelfRegisteredEnumerators
                .Include(x => x.District.Region.State)
                .Include(x => x.Status)
                .Include(x => x.UserType)
                .Include(x => x.Partner)
                .OrderByDescending(x => x.Id)
                .Where(filter).ToPagedListAsync(page, pageSize);

            var allowedPartnerTypes = await _context.SystemSettings.Where(i => i.key == "PartnersAllowedSelfRegistered").Select(x => x.Value).SingleOrDefaultAsync();

            allowedPartnerTypes ??= "";

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.UserTypeId);

            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", model.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == model.StateId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == model.RegionId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(x => x.DistrictId == model.DistrictId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.CommunityId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => allowedPartnerTypes.Contains(i.PartnerType.Code) && i.IsActive).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", model.PartnerId);
            return View(model);
        }
    }
}