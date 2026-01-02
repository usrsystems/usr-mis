using System.Net;

namespace USR.WEB.Controllers
{
    [AllowAnonymous]
    public class PartnersController : Controller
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

        public PartnersController(ApplicationDbContext context, IEmailService emailService, GenericService genericService, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ILogService logService, IDBService dbService, IConfiguration config, IWebHostEnvironment environment, IRazorViewRenderer viewRender, IPdfService pdfService)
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

        [AllowAnonymous]
        public IActionResult Register()
        {
            return RedirectToAction(nameof(Create));
        }

        [AllowAnonymous]
        public async Task<IActionResult> Create()
        {
            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "PartnerType" && !(new string[] { "QUALITYASSURANCE", "DATACOLLECTION", "SECURITYFIRM" }.Contains(i.Code)))
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RegistrationReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegistrationReason").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SelfRegisterPartnerViewModel model,
            IFormFile file, IFormFile DataProtectionPolicy, IFormFile DataSharingAgreement,
            IFormFile AuthorizedDataRequestForm, IFormFile RegistrationCertificate,
            IFormFile MOUForm, IFormFile PrivacyDocument)
        {

            try
            {
                ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerType" && !(new string[] { "QUALITYASSURANCE", "DATACOLLECTION", "SECURITYFIRM" }.Contains(i.Code)))
                    .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.PartnerTypeId);
                ViewData["RegistrationReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegistrationReason").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.RegistrationReasonId);
                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);
                if (model.DistrictId != null)
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
                if (model.RegionId != null)
                    ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);


                if (model.Email == model.FocalPersonEmail)
                {
                    ModelState.AddModelError("", "Official Email Address should not be the same as the Contact Email Address");
                    return View(model);
                }

                string[] disallowedCommercialEmails = { "gmail.com", "yahoo.com", "live.com", "hotmail.com",
                    "outlook.com", "protonmail.com", "proton.me",  "mozmail.com",
                 "mail.com", "zoho.com", "aol.com", "icloud.com", "me.com", "fastmail.com" };

                if (disallowedCommercialEmails.Any(model.Email.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Email Address that is not from a commercial provider.");
                    return View(model);
                }

                if (disallowedCommercialEmails.Any(model.FocalPersonEmail.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Contact Email Address that is not from a commercial provider.");
                    return View(model);
                }
                var officialEmailExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Email == model.Email && m.Status.Description != "Rejected");
                if (officialEmailExists == false)
                    officialEmailExists = await _context.Partners.AnyAsync(m => m.Email == model.Email);
                if (officialEmailExists == false)
                    officialEmailExists = await _context.Users.AnyAsync(m => m.Email == model.Email);
                if (officialEmailExists == true)
                {
                    ModelState.AddModelError("", $"A service provider with the email {model.Email} already exists.");
                    return View(model);
                }
                var focalPersonEmailExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Email == model.FocalPersonEmail && m.Status.Description != "Rejected");
                if (focalPersonEmailExists == false)
                    focalPersonEmailExists = await _context.Partners.AnyAsync(m => m.FocalPersonEmail == model.FocalPersonEmail);
                if (focalPersonEmailExists == false)
                    await _context.Users.AnyAsync(m => m.Email == model.FocalPersonEmail);
                if (focalPersonEmailExists == true)
                {
                    ModelState.AddModelError("", $"A service provider with the email {model.FocalPersonEmail} already exists.");
                    return View(model);
                }
                var telephoneExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Telephone == model.Telephone && m.Status.Description != "Rejected");
                if (telephoneExists == false)
                    telephoneExists = await _context.Partners.AnyAsync(m => m.Telephone == model.Telephone);
                if (telephoneExists == false)
                    telephoneExists = await _context.Users.AnyAsync(m => m.PhoneNumber == model.Telephone);
                if (telephoneExists == true)
                {
                    ModelState.AddModelError("", $"A service provider with the phone number {model.Telephone} already exists.");
                    return View(model);
                }
                telephoneExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Telephone == model.FocalPersonTelephone && m.Status.Code != "Rejected");
                if (telephoneExists == false)
                    telephoneExists = await _context.Partners.AnyAsync(m => m.Telephone == model.FocalPersonTelephone);
                if (telephoneExists == false)
                    telephoneExists = await _context.Users.AnyAsync(m => m.PhoneNumber == model.FocalPersonTelephone);
                if (telephoneExists == true)
                {
                    ModelState.AddModelError("", $"The focal person phone number {model.FocalPersonTelephone} is already registered.");
                    return View(model);
                }
                model.FocalPersonName = String.Join(" ", new string[] { model.FocalPersonFirstName, model.FocalPersonSecondName, model.FocalPersonThirdName });

                var pendingStatus = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Pending").Select(i => i.Id).FirstAsync();
                model.StatusId = pendingStatus;

                var partner = new SelfRegisteredPartner { CreatedById = User.GetUserId() };
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SelfRegisterPartnerViewModel, SelfRegisteredPartner>();
                }).CreateMapper().Map(model, partner);
                await _genericService.AddAsync(partner);

                TempData["Message"] = "Service Provider created successfully, awaiting approval";
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        [AllowAnonymous]
        public IActionResult Registered()
        {
            return View();
        }

        private async Task SendRegistrationNotification(SelfRegisterPartnerViewModel partner, int id)
        {
            var partnerdetails = await _context.SelfRegisteredPartners
                .Where(p => p.Id == id)
                .Include(p => p.PartnerType)
                .Include(p => p.RegistrationReason)
                .FirstOrDefaultAsync();


            var emailModel = new EmailViewModel<PartnerRegistrationNotification>
            {
                To = partnerdetails.Email,
                Subject = "Partner Registration Notification",
                Email = new PartnerRegistrationNotification
                {
                    PartnerName = partnerdetails.PartnerName,
                    Email = partnerdetails.Email,
                    TelephoneNo = partnerdetails.Telephone,
                    RegistrationReason = partnerdetails.RegistrationReason.Description,
                    PartnerType = partnerdetails.PartnerType.Description,
                    PortalName = _config["HostingSettings:SystemName"],
                    PortalLink = _config["HostingSettings:PortalLink"]
                }
            };
            await _emailService.SendEmailAsync(emailModel);

            //notify admins
            var adminRole = await _roleManager.Roles.Where(r => r.Name == "Admin").FirstOrDefaultAsync();
            if (adminRole != null)
            {
                var users = await _context.Users.Where(u => u.RoleId == adminRole.Id).ToListAsync();
                foreach (var user in users)
                {
                    var adminemailModel = new EmailViewModel<PartnerRegistrationRequest>
                    {

                        To = user.Email,
                        Subject = "Partner Registration Notification",
                        Email = new PartnerRegistrationRequest
                        {
                            PartnerName = partnerdetails.PartnerName,
                            Name = user.FullName,
                            Email = partnerdetails.Email,
                            TelephoneNo = partnerdetails.Telephone,
                            RegistrationReason = partnerdetails.RegistrationReason.Description,
                            PartnerType = partnerdetails.PartnerType.Description,
                            PortalName = _config["HostingSettings:SystemName"],
                            PortalLink = _config["HostingSettings:PortalLink"],
                            ContactPersonName = partnerdetails.FocalPersonName
                        }
                    };
                    await _emailService.SendEmailAsync(adminemailModel);
                }
            }
        }

    }
}
