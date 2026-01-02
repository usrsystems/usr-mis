using DocumentFormat.OpenXml.Wordprocessing;
using System.Linq.Expressions;
using USR.Business.Models;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SelfRegisteredPartnersController : Controller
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

        public SelfRegisteredPartnersController(ApplicationDbContext context, IEmailService emailService, GenericService genericService, IEnumeratorService enumeratorService, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, ILogService logService, IDBService dbService, IConfiguration config, IWebHostEnvironment environment, IRazorViewRenderer viewRender, IPdfService pdfService)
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

        }

        [Permission("SELF REGISTERED PARTNERS:VIEW")]
        public async Task<IActionResult> Index(SelfRegistrationListModel model)
        {
            var statuses = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Code, i.Description }).ToListAsync();
            var pendingId = statuses.Where(i => i.Code == "Pending").Select(i => i.Id).FirstOrDefault();
            Expression<Func<SelfRegisteredPartner, bool>> filter = x => x.StatusId == pendingId;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            if (model.RegionId != null)
                filter = filter.And(b => b.District.RegionId == model.RegionId);
            if (model.StateId != null)
                filter = filter.And(b => b.District.Region.StateId == model.StateId);
            if (model.DistrictId != null)
                filter = filter.And(b => b.DistrictId == model.DistrictId);
            if (model.PartnerTypeId != null)
                filter = filter.And(b => b.PartnerTypeId == model.PartnerTypeId);
            if (!string.IsNullOrEmpty(model.Email))
                filter = filter.And(b => model.Email.Contains(b.Email) || model.Email.Contains(b.FocalPersonEmail));
            if (!string.IsNullOrEmpty(model.PhoneNumber))
                filter = filter.And(b => model.PhoneNumber.Contains(b.FocalPersonTelephone));
            if (model.StartDate != null)
                filter = filter.And(b => b.CreatedOn >= model.StartDate);
            if (model.EndDate != null)
                filter = filter.And(b => b.CreatedOn <= model.EndDate);

            model.SelfRegisteredPartners = await _context.SelfRegisteredPartners
                .Include(x => x.District.Region.State)
                .Include(x => x.Status)
                .Include(x => x.PartnerType)
                .Include(x => x.RegistrationReason)
                .OrderByDescending(x=>x.Id)
                .Where(filter).ToPagedListAsync(page, pageSize);

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.UserTypeId);
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == model.StateId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == model.RegionId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
            ViewData["StatusId"] = new SelectList(statuses, "Id", "Description", model.StatusId);
            return View(model);
        }



        // GET: Admin/SelfRegisteredPartners/Details/5
        [Permission("SELF REGISTERED PARTNERS:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var selfRegisteredPartner = await _context.SelfRegisteredPartners
                .Include(x => x.District.Region.State)
                .Include(x => x.Status)
                .Include(x => x.StatusChangedBy)
                .Include(x => x.ApprovedBy)
                .Include(x => x.RegistrationReason)
                .Include(x => x.PartnerType)
                .Include(x => x.DocumentType)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (selfRegisteredPartner == null)
            {
                return NotFound();
            }
            var model = new SelfRegistrationListModel
            {
                SelfRegisteredPartner = selfRegisteredPartner,
                Id = selfRegisteredPartner.Id,
                Notes = ""
            };
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && !i.Code.Contains("Pend")).ToListAsync(), "Id", "Description");

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("SELF REGISTERED PARTNERS:VIEW")]
        public async Task<IActionResult> Approval(int id, SelfRegistrationListModel model)
        {
            try
            {
                var selfRegPartner = await _context.SelfRegisteredPartners
                    .Include(x => x.District.Region.State)
                    .Include(x => x.Status)
                    .Include(x => x.StatusChangedBy)
                    .Include(x => x.ApprovedBy)
                    .Include(x => x.RegistrationReason)
                    .Include(x => x.PartnerType)
                    .Include(x => x.DocumentType)
                    .FirstOrDefaultAsync(i => i.Id == model.Id);
                if (selfRegPartner == null)
                {
                    return NotFound();
                }

                var status = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && i.Id == model.StatusId).FirstOrDefaultAsync();
                if (!ModelState.IsValid)
                {
                    ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && i.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

                    return View(nameof(Details), new { id = selfRegPartner.Id });
                }
                selfRegPartner.DateStatusChanged = DateTime.UtcNow;
                selfRegPartner.StatusId = model.StatusId.Value;
                selfRegPartner.ApprovedById = User.GetUserId();
                selfRegPartner.ApprovedOn = DateTime.Now;
                selfRegPartner.StatusChangeRemarks = model.Notes;
                selfRegPartner.StatusChangedById = User.GetUserId();
                if (status.Name == "Approved")
                {
                    var partner = new Partner();
                    new MapperConfiguration(cfg => {
                        cfg.CreateMap<SelfRegisteredPartner, Partner>()
                            .ForMember(dest => dest.Id, opt => opt.Ignore());
                    }).CreateMapper().Map(selfRegPartner, partner);
                    partner.ContactPersonName = selfRegPartner.FocalPersonName;
                    partner.Remarks = model.Notes;
                    partner.IsActive = true;
                    partner.StatusChangedById = User.GetUserId();
                    partner.DateStatusChanged = DateTime.Now;
                    partner.StatusChangeRemarks = model.Notes;
                    partner.CreatedById = User.GetUserId();
                    partner.CreatedOn = DateTime.Now;

                    await _genericService.AddAsync(partner);
                    var newUser = await CreateUsrUser(
                            selfRegPartner.FocalPersonEmail,
                            selfRegPartner.PartnerTypeId,
                            selfRegPartner.FocalPersonFirstName,
                            selfRegPartner.FocalPersonSecondName,
                            selfRegPartner.FocalPersonThirdName,
                            selfRegPartner.FocalPersonFourthName,
                            selfRegPartner.FocalPersonTelephone,
                            User.GetUserId()
                    );
                    if (newUser != null)
                    {
                        //create partner user
                        var partnerUser = new PartnerUser
                        {
                            PartnerId = partner.Id,
                            UserId = newUser.Id,
                            FirstName = partner.FocalPersonFirstName,
                            SecondName = partner.FocalPersonSecondName,
                            ThirdName = partner.FocalPersonThirdName,
                            FourthName = partner.FocalPersonFourthName,
                            Email = partner.FocalPersonEmail,
                            IsActive = true,
                            IsAdmin = true,
                            Telephone = partner.FocalPersonTelephone
                        };
                        await _genericService.AddAsync(partnerUser);

                    }

                    TempData["Message"] = "Partner approved successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    _context.Update(selfRegPartner);
                    await _context.SaveChangesAsync();

                    // send email on Rejected
                    var emailModel = new EmailViewModel<PartnerRejectedEmail>
                    {
                        To = selfRegPartner.FocalPersonEmail,
                        Subject = "Partner User Account Rejected",
                        Email = new PartnerRejectedEmail
                        {
                            FirstName = selfRegPartner.FocalPersonName,
                            PartnerName = selfRegPartner.PartnerName,
                            RejectReason = model.Notes,
                            ContactPersonName = selfRegPartner.FocalPersonName,
                            DateOfRejection = DateTime.Now.ToString("G"),
                            PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                            PortalLink = _config.GetSection("HostingSettings:PortalLink").Value,
                        }
                    };

                    await _emailService.SendEmailAsync(emailModel);


                    TempData["Message"] = "Partner rejected successfully";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was error approving partner request " + ex.Message;
                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
        }


        [NonAction]
        private async Task<ApplicationUser> CreateUsrUser(string email, int partnertypeid, string firstName, string middleName, string surname, string fourthName, string phoneNumber, string userId)
        {

            // get partner type
            var type = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "PartnerType" && x.Id == partnertypeid).FirstOrDefaultAsync();

            var roleCode = "Partner User";
            var isServiceProvider = false;

            if (type.Code == "DATACOLLECTION")
            {
                roleCode = "Data Collection Partner User";
                isServiceProvider = true;
            }
            if (type.Code == "QUALITYASSURANCE")
            {
                roleCode = "QA Partner User";
                isServiceProvider = true;
            }

            //check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                TempData["Error"] = "User with email " + email + " already exists. Please use a different email.";
            }
            var role = await _context.Roles.Where(i => i.Code == roleCode).FirstOrDefaultAsync();

            //bad duplicate of Users/Create
            var password = _dbService.GeneratePassword(6);
            password = $"P{password}"; //added the capital P coz the _dbService.GeneratePassword method does not alway have an
                                       //uppercase letter hence user creation fails coz pwd does not meet requirements
            var user = new ApplicationUser
            {
                PasswordChangedOn = null,
                CreatedOn = DateTime.Now,
                LockoutEnabled = true,
                PhoneNumberConfirmed = false,
                EmailConfirmed = false,
                CreatedById = userId,
                Email = email,
                UserName = email,
                FirstName = firstName,
                MiddleName = middleName,
                LastName = surname,
                FourthName = fourthName,
                PhoneNumber = phoneNumber,
                IsApproved = true,
                IsActive = true,
                ApprovedById = userId,
                ApprovedOn = DateTime.UtcNow.AddHours(3),
                RoleId = role.Id
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role.Name);
                user.LastPasswordChangedDate = null;
                await _context.SaveChangesAsync();

                await _logService.AuditTrailAsync(new AuditTrailVm
                {
                    UserId = $"{User.GetUserId()}",
                    TableName = "User",
                    ModuleRightCode = "USER:MODIFIER",
                    Record = $"{JsonConvert.SerializeObject(user)}",
                    WasSuccessful = true,
                    Description = "User Modified Successfully"
                });

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Page("/Account/ConfirmEmail", pageHandler: null, values: new { area = "Identity", userId = user.Id, code }, protocol: Request.Scheme);

                var emailModel = new EmailViewModel<PartnerApprovalEmail>
                {
                    To = user.Email,
                    Subject = "Welcome and Confirm your account",
                    Email = new PartnerApprovalEmail
                    {
                        FirstName = user.FirstName,
                        UserName = user.Email,
                        Password = password,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        PortalLink = _config.GetSection("HostingSettings:PortalLink").Value,
                        ConfirmationLink = callbackUrl,
                        ServiceProvider = isServiceProvider
                    }
                };

                await _emailService.SendEmailAsync(emailModel);
            }
            TempData["Message"] = "User created successfully";
            return user;
        }


        [Permission("SELF REGISTERED PARTNERS:VIEW")]
        public async Task<IActionResult> Rejected(SelfRegistrationListModel model)
        {
            var statuses = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Code, i.Description }).ToListAsync();
            var rejectedId = statuses.Where(i => i.Code == "Rejected").Select(i => i.Id).FirstOrDefault();
            Expression<Func<SelfRegisteredPartner, bool>> filter = x => x.StatusId == rejectedId;

            var pageSize = model.PageSize ?? 10;
            var page = model.Page ?? 1;

            if (model.RegionId != null)
                filter = filter.And(b => b.District.RegionId == model.RegionId);
            if (model.StateId != null)
                filter = filter.And(b => b.District.Region.StateId == model.StateId);
            if (model.DistrictId != null)
                filter = filter.And(b => b.DistrictId == model.DistrictId);
            if (model.PartnerTypeId != null)
                filter = filter.And(b => b.PartnerTypeId == model.PartnerTypeId);
            if (!string.IsNullOrEmpty(model.Email))
                filter = filter.And(b => model.Email.Contains(b.Email) || model.Email.Contains(b.FocalPersonEmail));
            if (!string.IsNullOrEmpty(model.PhoneNumber))
                filter = filter.And(b => model.PhoneNumber.Contains(b.FocalPersonTelephone));
            if (model.StartDate != null)
                filter = filter.And(b => b.CreatedOn >= model.StartDate);
            if (model.EndDate != null)
                filter = filter.And(b => b.CreatedOn <= model.EndDate);

            model.SelfRegisteredPartners = await _context.SelfRegisteredPartners
                .Include(x => x.District.Region.State)
                .Include(x => x.Status)
                .Include(x => x.PartnerType)
                .Include(x => x.RegistrationReason)
                .OrderByDescending(x => x.Id)
                .Where(filter).ToPagedListAsync(page, pageSize);

            ViewData["UserTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.Code == "Enumerators" || i.Code == "Supervisors").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.UserTypeId);
            ViewData["StateId"] = new SelectList(await _context.States.OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(x => x.StateId == model.StateId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(x => x.RegionId == model.RegionId).OrderBy(x => x.Name).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
            ViewData["StatusId"] = new SelectList(statuses, "Id", "Description", model.StatusId);
            return View(model);
        }
    }
}
