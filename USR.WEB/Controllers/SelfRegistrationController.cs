using System.Net;

namespace USR.WEB.Controllers
{
    [AllowAnonymous]
    public class SelfRegistrationController : Controller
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

        public SelfRegistrationController(ApplicationDbContext context, IEmailService emailService, GenericService genericService, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ILogService logService, IDBService dbService, IConfiguration config, IWebHostEnvironment environment, IRazorViewRenderer viewRender, IPdfService pdfService)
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
            _pdfService = pdfService;

        }

        [HttpGet]
        public async Task<IActionResult> Partners()
        {
            var allowedPartnerTypes = await _context.SystemSettings.Where(i => i.key == "PartnersAllowedSelfRegistered").Select(x => x.Value).SingleOrDefaultAsync();
            allowedPartnerTypes ??= "";
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => allowedPartnerTypes.Contains(i.PartnerType.Code) && i.IsActive).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");

            return View();

        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Enumerators()
        {
            var allowedPartnerTypes = await _context.SystemSettings.Where(i => i.key == "PartnersAllowedSelfRegistered").Select(x => x.Value).SingleOrDefaultAsync() ?? "";
            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => allowedPartnerTypes.Contains(i.PartnerType.Code) && i.IsActive).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            var qualificationTypes = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "EnumeratorQualificationRequiredDocumentType" || i.ParentCode == "EnumeratorQualificationOptionalDocumentType")
                .Select(i => new { i.Id, i.Description, i.ParentCode })
                .ToListAsync();
            ViewData["EnumeratorQualificationRequiredDocumentType"] = qualificationTypes.Where(i => i.ParentCode == "EnumeratorQualificationRequiredDocumentType").ToList();
            ViewData["EnumeratorQualificationOptionalDocumentType"] = qualificationTypes.Where(i => i.ParentCode == "EnumeratorQualificationOptionalDocumentType").ToList();

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Enumerators(SelfRegisterEnumeratorViewModel model, IFormFile file)
        {
            try
            {
                if (file is null)
                {
                    var error = $"Please Attach Supporting Document";
                    ModelState.AddModelError("", error);
                    return View(model);
                }
                if (file is not { ContentType: "application/pdf" })
                {
                    var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(file.FileName))} format is incorrect.";
               
                    ModelState.AddModelError("", error);
                    return View(model);
                }

                if (file is { Length: > 0 })
                {
                    var path = "";

                    var fileName = "";
                    fileName = "ENUMERATOR_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    path = $"{_config.GetSection("DirectorySettings:RegistrationUploadsFolder").Value}";
                    var stream = new FileStream(path + fileName, FileMode.Create); await file.CopyToAsync(stream);
                    model.Document = fileName;
                    model.File = null;
                }

                var inputJson = JsonConvert.SerializeObject(model);
                var successAddingEnumerator = await _genericService.QuerySingleOrDefaultAsync<IdName>("AddEditSelfRegisteredDCTUser", new { InputJson = inputJson });
                if (successAddingEnumerator.Code == 200)
                {
                    await _emailService.SendEmailAsync(
                        new EmailViewModel<SelfRegisterUserEmail>
                        {

                            Email = new SelfRegisterUserEmail
                            {
                                FirstName = model.FirstName,
                                Title = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value}",
                                PortalLink = _config["HostingSettings:SystemLink"]!,
                                PortalName = _config["HostingSettings:SystemName"]!,
                                Email = model.Email,
                                FullName = model.FullName,
                                PhoneNumber = model.PhoneNumber
                            },
                            To = model.Email,
                            Subject = $"Account Registration Received – Pending Approval {_config.GetSection("HostingSettings:SystemName").Value} ",
                            FirstName = model.FirstName,
                        });
                    return RedirectToAction("RegisterSuccess", new { id = "success" });
                }
                else
                {
                    @ViewBag.Error = successAddingEnumerator.Msg;
                }

            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
            }

            var allowedPartnerTypes = await _context.SystemSettings.Where(i => i.key == "PartnersAllowedSelfRegistered").Select(x => x.Value).SingleOrDefaultAsync();
        
            allowedPartnerTypes ??= "";

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.UserTypeId);
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);

            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == model.StateId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == model.RegionId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);

            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.SexId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Where(i => allowedPartnerTypes.Contains(i.PartnerType.Code) && i.IsActive).Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", model.PartnerId);

            return View(model);
        }

        public IActionResult RegisterSuccess(string id)
        {
            if (id == "success")
            {
                @ViewBag.Success = "The Enumerator account was submitted successfully. If and Once approved, you will receive login instructions.";
            }

            return View();
        }

    }
}
