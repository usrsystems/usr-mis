

using MimeKit;
using System.Text.Encodings.Web;
using USR.ViewModels.DataSharing;
using USR.ViewModels.ThirdParty;

namespace USR.Web.Areas.ThirdParty.Controllers
{
    [Area("ThirdParty")]
    [Authorize]
    [Permission("QUALITY ASSURANCE FIRMS")]
    public class ThirdPartyFirmController : Controller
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
        public ThirdPartyFirmController(ApplicationDbContext context,
                                  IEmailService emailService,
                                  GenericService genericService,
                                  UserManager<ApplicationUser> userManager,
                                  RoleManager<ApplicationRole> roleManager,
                                  ILogService logService,
                                  IDBService dbService,
                                  IConfiguration config,
                                  IWebHostEnvironment environment,
                                  IRazorViewRenderer viewRender,
                                  IPdfService pdfService)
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

        [Permission("QUALITY ASSURANCE FIRMS:VIEW")]
        public async Task<IActionResult> Index(PartnerListViewModel vm)
        {
            ViewData["RegistrationReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegistrationReason").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            Expression<Func<Partner, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.PartnerName))
            {
                filter = filter.And(i => i.PartnerName.ToLower().Contains(vm.PartnerName.ToLower()));
            }

            if (vm.RegistrationReasonId.HasValue)
            {
                filter = filter.And(i => i.RegistrationReasonId == vm.RegistrationReasonId.Value);
            }

            if (!string.IsNullOrWhiteSpace(vm.ContactPersonName))
            {
                filter = filter.And(i => i.ContactPersonName.ToLower().Contains(vm.ContactPersonName.ToLower()));
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);


            //check if logged in user is a partner user
            var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            var query = _context.Partners.Include(s => s.Status)
                .Include(t => t.PartnerType)
                .Include(r => r.RegistrationReason)
                .Include(d => d.District.Region.State)
                .Where(x => x.PartnerType.Code == "QUALITYASSURANCE")
                .Where(filter)
                .OrderBy(p => p.PartnerName)
                .AsQueryable();
            if (currentUser != null)
            {
                //if admin then can view all partners
                if (currentUser.Role != null && currentUser.Role.Name.ToLower().Contains("admin"))
                {
                    vm.Partners = await query.ToPagedListAsync(page, pageSize);
                    vm.Partners.ToList().ForEach(i => i.ProtectedId = i.Id.ToString());
                    return View(vm);
                }

                var partnerUser = await _context.PartnerUsers.Where(p => p.UserId == currentUser.Id).FirstOrDefaultAsync();
                if (partnerUser != null)
                {
                    ViewData["IsPartnerUser"] = true;
                    ViewData["IsPartnerAdmin"] = partnerUser.IsAdmin;

                    filter = filter.And(p => p.Id == partnerUser.PartnerId);
                    vm.Partners = await query.ToPagedListAsync(page, pageSize);
                    // vm.Partners.ToList().ForEach(i => i.ProtectedId = i.Id.ToString());
                    return View(vm);
                }
                else
                {
                    filter = filter.And(p => p.Email == currentUser.Email);
                    vm.Partners = await query.ToPagedListAsync(page, pageSize);
                    // vm.Partners.ToList().ForEach(i => i.ProtectedId = i.Id.ToString());
                    return View(vm);
                }
            }

            vm.Partners = await query.ToPagedListAsync(page, pageSize);
            // vm.Partners.ToList().ForEach(i => i.ProtectedId = i.Id.ToString());
            return View(vm);
        }



        [Permission("QUALITY ASSURANCE FIRMS:VIEW")]
        public async Task<IActionResult> Details(int id)
        {
            var partner = await _context.Partners
                .Include(d => d.Status)
                .Include(d => d.PartnerType)
                .Include(d => d.RegistrationReason)
                .Include(d => d.District.Region.State)
                .Include(d => d.PartnerDocuments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (partner == null)
            {
                return NotFound();
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Where(c => c.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(partner);
        }

        [Permission("QUALITY ASSURANCE FIRMS:VIEW")]
        public async Task<IActionResult> Print(int id)
        {
            var partner = await _context.Partners
                .Include(d => d.Status)
                .Include(d => d.PartnerType)
                .Include(d => d.RegistrationReason)
                .Include(d => d.District.Region.State)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (partner == null)
            {
                return NotFound();
            }

            var complaintFormHtml = await _viewRender.RenderViewToStringAsync("/Areas/DataShare/Views/Partners/Print.cshtml", partner);

            byte[] pdf = _pdfService.Convert(complaintFormHtml);
            return File(pdf, "application/pdf", $"Partner Details-{partner.PartnerName}.pdf");
        }


        [Permission("QUALITY ASSURANCE FIRMS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {

            var partner = await _context.Partners
                .Include(p => p.PartnerType)
                .Include(p => p.RegistrationReason)
                .Include(d => d.District.Region.State)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (partner == null)
            {
                return NotFound();
            }

            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", partner.PartnerTypeId);
            ViewData["RegistrationReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegistrationReason").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", partner.RegistrationReasonId);
            var district = await _context.Districts.Include(i => i.Region).SingleAsync(i => i.Id == partner.DistrictId);
            ViewData["StateId"] = new SelectList(await _context.States.ToListAsync(), "Id", "Name", district.Region.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == district.Region.StateId).ToListAsync(), "Id", "Name", district.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == district.RegionId).ToListAsync(), "Id", "Name", partner.DistrictId);


            return View(partner);
        }

        [Permission("QUALITY ASSURANCE FIRMS:MODIFIER")]
        [HttpPost]
        public async Task<IActionResult> Edit(Partner viewModel)
        {
            var existingPartner = await _context.Partners.FirstOrDefaultAsync(m => m.Id == viewModel.Id);
            if (existingPartner == null)
            {
                ModelState.AddModelError("", $"A Partner with the name {viewModel.PartnerName} does not exist.");
            }
            else
            {
                existingPartner.ModifiedById = User.GetUserId();
                existingPartner.ModifiedOn = DateTime.UtcNow;
                existingPartner.Address = viewModel.Address;
                existingPartner.DistrictId = viewModel.DistrictId;
                existingPartner.Telephone = viewModel.Telephone;
                existingPartner.Cellphone = viewModel.Cellphone;
                existingPartner.ContactPersonName = viewModel.ContactPersonName;
                existingPartner.FocalPersonTelephone = viewModel.FocalPersonTelephone;
                existingPartner.FocalPersonEmail = viewModel.FocalPersonEmail;
                if (viewModel.PartnerTypeId != 0)
                    existingPartner.PartnerTypeId = viewModel.PartnerTypeId;
                await _genericService.UpdateAsync(existingPartner);
                TempData["Message"] = "Details saved successfully";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PARTNERS:APPROVAL")]
        public async Task<IActionResult> Approval(Partner partner, IFormFile documentOne, IFormFile documentTwo)
        {

            var existingPartner = await _context.Partners.FirstOrDefaultAsync(i => i.Id == partner.Id);
            if (existingPartner == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.Users.Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            if (currentUser == null)
            {
                return NotFound();
            }

            var approved = false;
            existingPartner.StatusId = partner.StatusId;
            if (partner.StatusId == await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Where(c => c.Code == "Approved").Select(c => c.Id).FirstOrDefaultAsync())
            {
                existingPartner.IsActive = true;
                approved = true;
            }

            if (approved == true)
            {
                bool missingDocuments = documentOne is not { Length: > 0 };
                if (documentTwo is { Length: > 0 })
                {
                    missingDocuments = false;
                }

                bool missingDocumentType = partner.DocumentTypeOne == null && documentOne?.Length > 0 || partner.DocumentTypeTwo == null && documentTwo?.Length > 0;

                if (missingDocuments || missingDocumentType)
                {
                    ModelState.AddModelError("",
                        missingDocuments ? "Atleast One Approval Document is required" : "Select document type");
                    TempData["Error"] = missingDocuments ? "Atleast One Approval Document is required" : "Select document type";

                    ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Where(c => c.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

                    partner = await _context.Partners
                        .Include(d => d.Status)
                        .Include(d => d.PartnerType)
                        .Include(d => d.RegistrationReason)
                        .Include(d => d.District.Region.State)
                        .FirstOrDefaultAsync(m => m.Id == partner.Id);

                    return View(nameof(Details), partner);
                }
            }
            else
            {
                //we are rejecting, update and leave
                existingPartner.DateStatusChanged = DateTime.UtcNow;
                existingPartner.StatusChangedById = User.GetUserId();
                if (!string.IsNullOrWhiteSpace(partner.StatusChangeRemarks))
                {
                    existingPartner.StatusChangeRemarks = partner.StatusChangeRemarks;
                }

                await _genericService.UpdateAsync(existingPartner);
                TempData["Message"] = "Partner status changed successfully";
                return RedirectToAction(nameof(Index));
            }

            existingPartner.DateStatusChanged = DateTime.UtcNow;
            existingPartner.StatusChangedById = User.GetUserId();
            if (!string.IsNullOrWhiteSpace(partner.StatusChangeRemarks))
            {
                existingPartner.StatusChangeRemarks = partner.StatusChangeRemarks;
            }

            var partnerDocumentsPath = Path.Combine(_environment.WebRootPath, "PartnerDocuments");
            if (!Directory.Exists(partnerDocumentsPath))
            {
                Directory.CreateDirectory(partnerDocumentsPath);
            }

            List<PartnerDocument> partnerDocuments = new();
            if (documentOne != null && documentOne.Length > 0)
            {
                PartnerDocument partnerDocument = new();
                var fileName = $@"{DateTime.Now:yyyymmddhhmm}_{partner.Id}_{documentOne.FileName}";

                partnerDocument.DocumentTypeId = partner.DocumentTypeOne.Value;
                partnerDocument.FileName = fileName;
                partnerDocument.FilePath = partnerDocumentsPath;
                partnerDocument.CreatedOn = DateTime.UtcNow;
                var stream = new FileStream(Path.Combine(partnerDocumentsPath, fileName), FileMode.Create);
                await documentOne.CopyToAsync(stream);

                partnerDocuments.Add(partnerDocument);
            }

            if (documentTwo != null && documentTwo.Length > 0)
            {
                PartnerDocument partnerDocument = new();
                var fileName = $@"{DateTime.Now:yyyymmddhhmm}_{partner.Id}_{documentTwo.FileName}";

                partnerDocument.DocumentTypeId = partner.DocumentTypeTwo.Value;
                partnerDocument.FileName = fileName;
                partnerDocument.FilePath = partnerDocumentsPath;
                partnerDocument.CreatedOn = DateTime.UtcNow;

                try
                {
                    var stream = new FileStream(Path.Combine(partnerDocumentsPath, fileName), FileMode.Create);
                    await documentTwo.CopyToAsync(stream);
                }
                catch
                {
                    ModelState.AddModelError("", "Cannot attach this document as it may already be attached. Please select another document.");
                    TempData["Error"] = "Cannot attach this document as it may already be attached. Please select another document.";

                    ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Where(c => c.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

                    partner = await _context.Partners
                        .Include(d => d.Status)
                        .Include(d => d.PartnerType)
                        .Include(d => d.RegistrationReason)
                        .Include(d => d.District.Region.State)
                        .FirstOrDefaultAsync(m => m.Id == partner.Id);

                    return View(nameof(Details), partner);
                }

                partnerDocuments.Add(partnerDocument);
            }

            existingPartner.PartnerDocuments = partnerDocuments;

            await _genericService.UpdateAsync(existingPartner);

            if (approved)
            {
                //create partner as USR user
                var newUser = await CreateUsrUser(existingPartner.Email,
                    existingPartner.PartnerName,
                    existingPartner.PartnerName,
                    existingPartner.PartnerName,
                    existingPartner.Telephone,
                    currentUser);

                if (newUser != null)
                {
                    //create partner user
                    await AddPartnerUser(existingPartner.Id,
                        newUser.Id, true, true, existingPartner.PartnerName,
                        existingPartner.PartnerName, existingPartner.PartnerName, existingPartner.Email, existingPartner.Telephone);
                }
            }

            TempData["Message"] = "Approval saved successfully";
            return RedirectToAction(nameof(Index));
        }

        [Permission("THIRD PARTY FIRMS:VIEW")]
        public async Task<IActionResult> FirmUsersList(int id)
        {
            var partnerUsers = await _context.PartnerUsers.Include(p => p.Partner).Where(p => p.PartnerId == id).ToListAsync();
            return View(partnerUsers);
        }

        [HttpGet]
        [Permission("PARTNERS:APPROVAL")]
        public IActionResult CreatePartnerUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePartnerUser(PartnerUser viewModel)
        {
            if (ModelState.IsValid)
            {
                //check if logged in user is partner
                var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
                if (currentUser != null)
                {
                    var existingPartner = await _context.Partners.Where(p => p.Email == currentUser.UserName).FirstOrDefaultAsync();
                    if (existingPartner != null)
                    {
                        //user id will be assigned on approval after user created in USR
                        await AddPartnerUser(existingPartner.Id,
                        userId: null,
                        viewModel.IsAdmin,
                        isActive: false,
                        viewModel.FirstName,
                        viewModel.SecondName,
                        viewModel.ThirdName,
                        viewModel.Email,
                        viewModel.Telephone);

                        await SendPartnerUserNotification(viewModel, existingPartner);

                        return RedirectToAction(nameof(FirmUsersList), new { id = existingPartner.Id });
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [Permission("QUALITY ASSURANCE FIRMS:MODIFIER")]
        public async Task<IActionResult> EditPartnerUser(int id)
        {
            var partnerUser = await _context.PartnerUsers.Where(p => p.Id == id).FirstOrDefaultAsync();
            if (partnerUser != null)
            {
                return View(partnerUser);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("QUALITY ASSURANCE FIRMS:MODIFIER")]
        public async Task<IActionResult> EditPartnerUser(PartnerUser viewModel)
        {
            if (ModelState.IsValid)
            {
                var existingPartner = await _context.PartnerUsers.Where(p => p.Id == viewModel.Id).FirstOrDefaultAsync();
                if (existingPartner != null)
                {
                    existingPartner.FirstName = viewModel.FirstName;
                    existingPartner.SecondName = viewModel.SecondName;
                    existingPartner.ThirdName = viewModel.ThirdName;
                    existingPartner.Telephone = viewModel.Telephone;
                    existingPartner.IsAdmin = viewModel.IsAdmin;

                    await _genericService.UpdateAsync(existingPartner);

                    return RedirectToAction(nameof(FirmUsersList), new { id = existingPartner.PartnerId.ToString() });
                }
            }

            return RedirectToAction(nameof(Index));
        }
        async Task AddPartnerUser(int partnerId, string userId, bool isAdmin, bool isActive, string firstName, string middleName, string surname, string email, string telephone)
        {
            var existingPartnerUser = await _context.PartnerUsers.Where(p => p.Email == email).FirstOrDefaultAsync();
            if (existingPartnerUser != null) return;

            //create partner user
            var partnerUser = new PartnerUser
            {
                PartnerId = partnerId,
                UserId = userId,
                IsAdmin = isAdmin,
                IsActive = isActive,
                FirstName = firstName,
                SecondName = middleName,
                ThirdName = surname,
                Email = email,
                Telephone = telephone
            };

            await _genericService.AddAsync(partnerUser);
        }

        [Permission("PARTNERS:APPROVAL")]
        public async Task<IActionResult> ApprovePartnerUser(int partnerUserId)
        {
            var partnerUser = await _context.PartnerUsers.Where(p => p.Id == partnerUserId).FirstOrDefaultAsync();
            if (partnerUser != null)
            {
                return View(partnerUser);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PARTNERS:APPROVAL")]
        public async Task<IActionResult> ApprovePartnerUser(PartnerUser partnerUser)
        {
            var existingPartnerUser = await _context.PartnerUsers.Where(p => p.Id == partnerUser.Id).FirstOrDefaultAsync();
            if (existingPartnerUser != null)
            {
                var currentUser = await _userManager.Users.Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
                if (currentUser != null)
                {
                    //create partner as USR user
                    var newUser = await CreateUsrUser(existingPartnerUser.Email,
                        existingPartnerUser.FirstName,
                        existingPartnerUser.SecondName,
                        existingPartnerUser.ThirdName,
                        existingPartnerUser.Telephone,
                        currentUser);

                    //update partneruser with new user Id
                    if (newUser != null)
                    {
                        existingPartnerUser.UserId = newUser.Id;
                        existingPartnerUser.IsActive = true;

                        await _genericService.UpdateAsync(existingPartnerUser);
                    }
                }
            }

            return RedirectToAction(nameof(FirmUsersList), new { id = partnerUser.PartnerId });
        }

        async Task<ApplicationUser> CreateUsrUser(string email, string firstName, string middleName, string surname, string phoneNumber, ApplicationUser currentUser)
        {
            var roleName = "Partner Users";

            //check if user already exists
            var existingUser = await _userManager.FindByNameAsync(email);
            if (existingUser != null)
            {
                await _userManager.AddToRoleAsync(existingUser, roleName);
                return existingUser;
            }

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
                CreatedById = User.GetUserId(),
                Email = email,
                UserName = email,
                FirstName = firstName,
                MiddleName = middleName,
                LastName = surname,
                PhoneNumber = phoneNumber,
                IsApproved = true,
                IsActive = true,
                ApprovedById = currentUser.Id,
                ApprovedOn = DateTime.UtcNow.AddHours(3)
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, roleName);
                user.RoleId = await _context.Roles.Where(i => i.Name == roleName).Select(x => x.Id).SingleOrDefaultAsync();
                _context.Update(user);
                await _context.SaveChangesAsync();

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
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code },
                    protocol: Request.Scheme);

                var emailMessage = $"Your user name is {email} and password is <strong>{password}</strong>. Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.";
                await _emailService.SendEmailAsync(email, "Partner Registration Approved", emailMessage);

                //add tasks to role
                var partnerRole = await _roleManager.FindByNameAsync(roleName);
                if (partnerRole != null)
                {
                    var dataSharingTask = await _context.SystemTasks.Where(t => t.Name == "Data Sharing").FirstOrDefaultAsync();
                    var dataRequestTask = await _context.SystemTasks.Where(t => t.Name == "Data Requests").FirstOrDefaultAsync();
                    if (dataRequestTask != null)
                    {
                        var dataRequestTasks = await _context.SystemTasks.Where(t => t.ParentId == dataRequestTask.Id).ToListAsync();
                        dataRequestTasks.Add(dataSharingTask);
                        dataRequestTasks.Add(dataRequestTask);

                        foreach (var task in dataRequestTasks)
                        {
                            if (task.Name != "APPROVAL")
                            {
                                var existingRoleProfile = await _context.RoleProfiles.Where(t => t.TaskId == task.Id).Where(r => r.RoleId == partnerRole.Id).FirstOrDefaultAsync();
                                if (existingRoleProfile == null)
                                {
                                    var roleProfile = new RoleProfile
                                    {
                                        TaskId = task.Id,
                                        RoleId = partnerRole.Id
                                    };

                                    _context.RoleProfiles.Add(roleProfile);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }
                    }
                }

                //Got issues!!

                await _emailService.SendEmailAsync(new EmailViewModel<ConfirmEmail>
                {
                    Subject = "Welcome and Confirm your account",
                    FirstName = user.FirstName,
                    To = user.Email,
                    Email = new ConfirmEmail()
                    {
                        Title = "Welcome to " + _config.GetSection("HostingSettings:SystemName").Value,
                        PortalName = _config.GetSection("HostingSettings:SystemName").Value,
                        ConfirmationLink = callbackUrl,
                        Password = password,
                        FirstName = user.FirstName,
                    }
                });
            }

            return user;
        }


        async Task SendPartnerUserNotification(PartnerUser partnerUser, Partner partner)
        {
            //notify admins
            var adminRole = await _roleManager.Roles.Where(r => r.Name == "Admin").FirstOrDefaultAsync();
            if (adminRole != null)
            {
                var users = await _context.Users.Where(u => u.RoleId == adminRole.Id).ToListAsync();
                foreach (var user in users)
                {
                    await _emailService.SendEmailAsync(user.Email, "Partner User Registered", $"A partner User {partnerUser.Email} ({partner.PartnerName}) has been registered. Please login to review the application.");
                }
            }
        }

        public async Task<IActionResult> Download([FromQuery] int documentId)
        {
            try
            {
                var document = await _context.PartnerDocuments.Where(d => d.Id == documentId).FirstOrDefaultAsync();

                if (document == null) return Content("File Not Found");

                var filePath = Path.Combine(document.FilePath, document.FileName);

                byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                return File(fileBytes, MimeTypes.GetMimeType(filePath), document.FileName);
            }
            catch
            {
                TempData["MESSAGE"] = "The document cannot be downloaded at this time. Please try again later.";
            }

            return default;
        }

        [HttpGet]
        [Permission("QUALITY ASSURANCE FIRMS:VIEW")]
        public async Task<IActionResult> ThirdPartyAssignedHouseholds(int id, ThirdPartyViewModel vm)
        {

            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userId = User.GetUserId();

            var partneruser = await _context.PartnerUsers.Include(x => x.Partner.PartnerType).Where(p => p.UserId == userId).FirstOrDefaultAsync();

            Expression<Func<ThirdPartySampleDetailHouseholdsView, bool>> filter = x => true;

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }

            if (!string.IsNullOrWhiteSpace(vm.ApplicantFullName))
            {
                filter = filter.And(i => i.ApplicantFullName.Contains(vm.ApplicantFullName));
            }

            if (!string.IsNullOrWhiteSpace(vm.PhoneNumber))
            {
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);
            }

            if (!string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Srn == vm.Srn);
            }

            if (vm.DistrictId != null && vm.DistrictId > 0)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.StateId != null && vm.StateId > 0)
            {
                filter = filter.And(i => i.StateId == vm.StateId);
            }
            if (vm.CommunityId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null && vm.RegionId > 0)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
            }

            vm.ThirdPartySampleHouseholds = await _context.ThirdPartySampleDetailHouseholdsView
                   .OrderByDescending(i => i.HouseholdId)
                   // .Where(x => x.PartnerId == id)
                   .Where(filter)
                   .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            return View(vm);
        }
    }
}
