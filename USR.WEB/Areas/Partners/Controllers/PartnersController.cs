using BoldReports.Processing.ObjectModels;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.DataProtection;
using MimeKit;
using System.Net;
using USR.Business.Migrations;
using USR.ViewModels.DataSharing;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace USR.Web.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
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
        private readonly IDataProtector _protector;
        public PartnersController(ApplicationDbContext context,
                                  IEmailService emailService,
                                  GenericService genericService,
                                  UserManager<ApplicationUser> userManager,
                                  RoleManager<ApplicationRole> roleManager,
                                  ILogService logService,
                                  IDBService dbService,
                                  IConfiguration config,
                                  IWebHostEnvironment environment,
                                  IRazorViewRenderer viewRender,
                                  IPdfService pdfService,
                                  IDataProtectionProvider provider
                                  )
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
            this._protector = provider.CreateProtector("protect_my_query_string");
        }

        [Permission("PARTNERS:VIEW")]
        public async Task<IActionResult> Index(PartnerListViewModel vm)
        {
            var statusIds = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Select(i => new { i.Id, i.Code, i.Description }).ToListAsync();
            var approvedStatusId = statusIds.Where(i => i.Code == "Approved").Select(i => i.Id).FirstOrDefault();
            Expression<Func<Partner, bool>> filter = x => x.StatusId == approvedStatusId;

            var partnerId = User.GetPartnerId();
            if (partnerId != null && partnerId > 0)
            {
                filter = filter.And(i => i.Id == partnerId);
            }

            if (!string.IsNullOrWhiteSpace(vm.PartnerName))
            {
                filter = filter.And(i => i.PartnerName.ToLower().Contains(vm.PartnerName.ToLower()));
            }

            if (vm.PartnerTypeId.HasValue)
            {
                filter = filter.And(i => i.PartnerTypeId == vm.PartnerTypeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(vm.ContactPersonName))
            {
                filter = filter.And(i => i.ContactPersonName.ToLower().Contains(vm.ContactPersonName.ToLower()));
            }


            var pageSize = vm.PageSize ?? 10;
           
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.Partners = await _context.Partners.Include(s => s.Status)
              .Include(t => t.PartnerType)
              .Include(r => r.RegistrationReason)
              .Include(d => d.District.Region.State)
              .OrderByDescending(p => p.CreatedOn)
              .Where(filter)
              .ToPagedListAsync(page, pageSize);


            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StatusId"] = new SelectList(statusIds, "Id", "Description");

            return View(vm);
        }

        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "PartnerType" && new string[] { "QUALITYASSURANCE", "DATACOLLECTION", "SECURITYFIRM" }.Contains(i.Code))
                .OrderBy(i => i.OrderNo)
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [Permission("PARTNERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SelfRegisterPartnerViewModel model)
        {
            try
            {
                ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerType" && new string[] { "QUALITYASSURANCE", "DATACOLLECTION", "SECURITYFIRM" }.Contains(i.Code))
                    .OrderBy(i => i.OrderNo).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.PartnerTypeId);
                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);
                
                if (model.StateId != null)
                    ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
                if (model.RegionId != null)
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);


                if (model.Email == model.FocalPersonEmail)
                {
                    ModelState.AddModelError("", "Official Email Address should not be the same as the Focal Person Email Address");
                    return View(model);
                }

                string[] disallowedCommercialEmails = { "gmail.com", "yahoo.com", "live.com", "hotmail.com",
                    "outlook.com", "protonmail.com", "proton.me",  "mozmail.com",
                 "mail.com", "zoho.com", "aol.com", "icloud.com", "me.com", "fastmail.com" };

                if (disallowedCommercialEmails.Any(model.Email.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Email Address that is not from a commercial email provider.");
                    return View(model);
                }

                if (disallowedCommercialEmails.Any(model.FocalPersonEmail.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Contact Email Address that is not from a commercial email provider.");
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

                var approvedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Approved")
                    .Select(i => i.Id).FirstOrDefaultAsync();
                var selfRegPartner = new SelfRegisteredPartner {
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.Now
                };
                new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<SelfRegisterPartnerViewModel, SelfRegisteredPartner>();
                }).CreateMapper().Map(model, selfRegPartner);
                selfRegPartner.StatusId = approvedStatusId;
                selfRegPartner.DateStatusChanged = DateTime.Now;
                selfRegPartner.ApprovedById = User.GetUserId();
                selfRegPartner.StatusChangedById = User.GetUserId();
                selfRegPartner.ApprovedOn = DateTime.Now;
                selfRegPartner.Remarks = model.Remarks;
                selfRegPartner.StatusChangeRemarks = "Automatically approved";
                
                await _genericService.AddAsync(selfRegPartner);
                var partner = new Partner
                {
                    ContactPersonName = selfRegPartner.FocalPersonName,
                    IsActive = true
                };
                new MapperConfiguration(cfg => {
                    cfg.CreateMap<SelfRegisteredPartner, Partner>()
                        .ForMember(dest => dest.Id, opt => opt.Ignore());
                }).CreateMapper().Map(selfRegPartner, partner);
                await _genericService.AddAsync(partner);
            
                var newUser = await CreateUsrUser(
                    partner.Email,
                    partner.PartnerTypeId,
                    partner.PartnerName,
                    "",
                    "",
                    "",
                    partner.Telephone,
                    User.GetUserId()
                );

                if (newUser == null)
                {
                    TempData["Error"] = "Error while creating user and partner user";
                    return View(model);
                }
                //create partner user

                var partnerUser = new PartnerUser
                {
                    PartnerId = partner.Id,
                    UserId = newUser.Id,
                    FirstName = partner.FocalPersonFirstName,
                    SecondName = partner.FocalPersonSecondName,
                    ThirdName = partner.FocalPersonThirdName,
                    FourthName = partner.FocalPersonFourthName,
                    Email = partner.Email,
                    Telephone = partner.Telephone
                };
                await _genericService.AddAsync(partnerUser);

                TempData["Message"] = "Service Provider created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> CreatePartner()
        {
            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "PartnerType" && !(new string[] { "Quality Assurance Firm", "Data Collection Firm", "Security Firm" }.Contains(i.Description)))
                .OrderBy(i => i.OrderNo)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [Permission("PARTNERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePartner(SelfRegisterPartnerViewModel model)
        {
            try
            {
                ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PartnerType" && !(new string[] { "Quality Assurance Firm", "Data Collection Firm", "Security Firm" }.Contains(i.Description)))
                    .OrderBy(i => i.OrderNo).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", model.PartnerTypeId);
                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.StateId);
                if (model.DistrictId != null)
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.DistrictId);
                if (model.RegionId != null)
                    ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.RegionId);
             
                
                if (model.Email == model.FocalPersonEmail)
                {
                    ModelState.AddModelError("", "Official Email Address should not be the same as the Focal Person Email Address");
                    return View(model);
                }

                string[] disallowedCommercialEmails = { "gmail.com", "yahoo.com", "live.com", "hotmail.com",
                    "outlook.com", "protonmail.com", "proton.me",  "mozmail.com",
                 "mail.com", "zoho.com", "aol.com", "icloud.com", "me.com", "fastmail.com" };

                if (disallowedCommercialEmails.Any(model.Email.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Email Address that is not from a commercial email provider.");
                    return View(model);
                }

                if (disallowedCommercialEmails.Any(model.FocalPersonEmail.EndsWith))
                {
                    ModelState.AddModelError("", "Please use an Official Contact Email Address that is not from a commercial email provider.");
                    return View(model);
                }

                var officialEmailExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Email == model.Email && m.Status.Description != "Rejected");
                if (officialEmailExists == false)
                    officialEmailExists = await _context.Partners.AnyAsync(m => m.Email == model.Email);
                if (officialEmailExists == false)
                    officialEmailExists = await _context.Users.AnyAsync(m => m.Email == model.Email);
                if (officialEmailExists == true)
                {
                    ModelState.AddModelError("", $"A partner with the email {model.Email} already exists.");
                    return View(model);
                }
                var focalPersonEmailExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Email == model.FocalPersonEmail && m.Status.Description != "Rejected");
                if (focalPersonEmailExists == false)
                    focalPersonEmailExists = await _context.Partners.AnyAsync(m => m.FocalPersonEmail == model.FocalPersonEmail);
                if (focalPersonEmailExists == false)
                    await _context.Users.AnyAsync(m => m.Email == model.FocalPersonEmail);
                if (focalPersonEmailExists == true)
                {
                    ModelState.AddModelError("", $"A partner with the email {model.FocalPersonEmail} already exists.");
                    return View(model);
                }
                var telephoneExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Telephone == model.Telephone && m.Status.Description != "Rejected");
                if (telephoneExists == false)
                    telephoneExists = await _context.Partners.AnyAsync(m => m.Telephone == model.Telephone);
                if (telephoneExists == false)
                    telephoneExists = await _context.Users.AnyAsync(m => m.PhoneNumber == model.Telephone);
                if (telephoneExists == true)
                {
                    ModelState.AddModelError("", $"A partner with the phone number {model.Telephone} already exists.");
                    return View(model);
                }
                telephoneExists = await _context.SelfRegisteredPartners.AnyAsync(m => m.Telephone == model.FocalPersonTelephone && m.Status.Description != "Rejected");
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

                TempData["Message"] = "Partner created successfully, awaiting approval";
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public async Task<IActionResult> UploadDocument (int? id)
        {
            if (id == null) return NotFound();
            var partner = await _context.Partners.Include(i => i.PartnerDocuments).FirstOrDefaultAsync(i => i.Id == id);
            if (partner == null) return NotFound();
            ViewData["DocumentTypes"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").ToListAsync(), "Code", "Description");
            return View(new ServiceProviderDocumentsViewModel
            {
                Partner = partner
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocument(int? id, ServiceProviderDocumentsViewModel vm)
        {
            if (id == null) return NotFound();
            var partner = await _context.Partners.Include(i => i.PartnerDocuments.Where(i => i.DocumentType.Code == vm.DocumentTypeCode)).FirstOrDefaultAsync(i => i.Id == id);
            if (partner == null) return NotFound();
            var documentTypes = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").ToListAsync();
            ViewData["DocumentTypes"] = new SelectList(documentTypes, "Code", "Description", vm.DocumentTypeCode);
            var partnerDocumentType = documentTypes.FirstOrDefault(i => i.Code == vm.DocumentTypeCode);
            if (partnerDocumentType == null) return NotFound();
            vm.Partner = partner;
            if (vm.Document == null || vm.Document.Length == 0)
            {
                var error = $"The file {WebUtility.HtmlEncode(partnerDocumentType.Description)} is required.";
                ModelState.AddModelError("", error);
                return View(vm);
            }
            else if (vm.Document.ContentType != "application/pdf")
            {
                var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(vm.Document.FileName))} format is incorrect.";
                ModelState.AddModelError("", error);
                return View(vm);
            }
            var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + vm.Document.FileName;
            var path = $"{_config.GetSection("DirectorySettings:SharedFilesFolder").Value}";
            var stream = new FileStream(path + fileName, FileMode.Create);
            await vm.Document.CopyToAsync(stream);
            var existingPartnerDocument = partner.PartnerDocuments.Where(i => i.DocumentTypeId == partnerDocumentType.Id).FirstOrDefault();
            if (existingPartnerDocument != null)
            {
                existingPartnerDocument.FileName = fileName;
                existingPartnerDocument.FilePath = path;
                await _genericService.UpdateAsync(existingPartnerDocument);
            }
            else
            {
                await _genericService.AddAsync(new PartnerDocument
                {
                    DocumentTypeId = partnerDocumentType.Id,
                    FileName = fileName,
                    FilePath = path,
                    CreatedOn = DateTime.UtcNow,
                    PartnerId = partner.Id
                });
            }
            vm.Document = null;
            vm.DocumentTypeCode = null;
            stream.Dispose();
            vm.Partner = await _context.Partners.Include(i => i.PartnerDocuments).FirstOrDefaultAsync(i => i.Id == id);
            TempData["Success"] = $"{partnerDocumentType.Description} uploaded successfully";
            return RedirectToAction(nameof(Details), new { id = partner.Id });
        }

        public async Task<IActionResult> PreviewDocument (int? id)
        {
            var document = await _context.PartnerDocuments
                .Include(i => i.DocumentType)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (document == null) return NotFound();
            return View(document);
        }

        [Permission("PARTNERS:VIEW")]
        public async Task<IActionResult> Details(int id)
        {

            var partner = await _context.Partners
                .Include(d => d.Status)
                .Include(d => d.PartnerType)
                .Include(d => d.RegistrationReason)
                .Include(d => d.District.Region.State)
                .Include(d => d.CreatedBy)
                .Include(d => d.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (partner == null)
            {
                return NotFound();
            }

            var partnerDocuments = await _context.PartnerDocuments.Include(d => d.DocumentType).Where(x => x.PartnerId == partner.Id).ToListAsync();
            partner.PartnerDocuments = partnerDocuments;

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus").Where(c => c.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(partner);
        }
        
        [Permission("PARTNERS:VIEW")]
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

            var complaintFormHtml = await _viewRender.RenderViewToStringAsync("/Areas/Partners/Views/Partners/Print.cshtml", partner);

            byte[] pdf = _pdfService.Convert(complaintFormHtml);
            return File(pdf, "application/pdf", $"Partner Details-{partner.PartnerName}.pdf");

        }


        [Permission("PARTNERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id)
        {
            // protect the payload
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
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", district.Region.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == district.Region.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", district.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == district.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", partner.DistrictId);


            return View(partner);
        }

        [Permission("PARTNERS:MODIFIER")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,
            [Bind("Address,DistrictId,Telephone,Cellphone,ContactPersonName,FocalPersonFirstName,FocalPersonSecondName,FocalPersonThirdName,FocalPersonFourthName,FocalPersonTelephone,FocalPersonEmail,IsActive")] Partner partner, int PartnerTypeId)
        {
            if (id != partner.Id) return NotFound();
            if (ModelState.IsValid)
            {
                if (PartnerTypeId > 0)
                    partner.PartnerTypeId = PartnerTypeId;

                await _genericService.UpdateAsync(partner);

                TempData["Message"] = "Details saved successfully";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        [Permission("PARTNERS:APPROVAL")]
        public async Task<IActionResult> Approval(int id)
        {

            var existingPartner = await _context.Partners
                .Include(i => i.PartnerType)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (existingPartner == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.Users.Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            if (currentUser == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerStatus" && i.Code != "Pending").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerDocumentType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

                //partner = await _context.Partners
                //    .Include(d => d.Status)
                //    .Include(d => d.PartnerType)
                //    .Include(d => d.RegistrationReason)
                //    .Include(d => d.District.Region.State)
                //    .FirstOrDefaultAsync(m => m.Id == partner.Id);

                return RedirectToAction(nameof(Details), existingPartner.Id);
            }

            var approved = false;
            existingPartner.StatusId = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "PartnerStatus" && i.Code == "Approved")
                .Select(i => i.Id)
                .FirstOrDefaultAsync();
            existingPartner.DateStatusChanged = DateTime.UtcNow;
            existingPartner.StatusChangedById = User.GetUserId();
            existingPartner.IsActive = true;
            approved = true;
            //if (!string.IsNullOrWhiteSpace(partner.StatusChangeRemarks))
            //{
            //    existingPartner.StatusChangeRemarks = partner.StatusChangeRemarks;
            //}
            await _genericService.UpdateAsync(existingPartner);
            TempData["Message"] = "Partner status changed successfully";

            if (approved != true)
                return RedirectToAction(nameof(Index));
            var role = "";
            switch (existingPartner.PartnerType.Code)
            {
                case "DATACOLLECTION":
                    role = "Data Collection Service Provider";
                    break;
                case "QUALITYASSURANCE":
                    role = "Quality Assurance Service Provider";
                    break;
            }

            //create partner as USR user
            //var newUser = await CreateUsrUser(existingPartner.Email,
            //    existingPartner.PartnerTypeId,
            //    existingPartner.PartnerName,
            //    "",
            //    "",
            //    "",
            //    existingPartner.Telephone,
            //    User.GetUserId());
            var user = await _context.Users.FirstOrDefaultAsync(i => i.Email == existingPartner.Email);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = Url.Page("/Account/ConfirmEmail", pageHandler: null, values: new { area = "Identity", userId = user.Id, code }, protocol: Request.Scheme);
            var password = _dbService.GeneratePassword(6);
            password = $"P{password}";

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
                    ServiceProvider = true
                }
            };
            await _emailService.SendEmailAsync(emailModel);

            if (user != null)
            {
                //create partner user

                var partnerUser = new PartnerUser
                {
                    PartnerId = existingPartner.Id,
                    UserId = user.Id,
                    FirstName = existingPartner.PartnerName,
                    SecondName = "",
                    ThirdName = "",
                    FourthName = "",
                    Email = existingPartner.Email,
                    Telephone = existingPartner.Telephone
                };
                await _genericService.AddAsync(partnerUser);

            }

            TempData["Message"] = "Approval saved successfully";
            return RedirectToAction(nameof(Index));
        }

        [Permission("PARTNERS:VIEW")]
        public async Task<IActionResult> UsersList(int id)
        {
            var partnerUsers = await _context
                .PartnerUsers.Include(p => p.Partner)
                .Where(p => p.PartnerId == id).ToListAsync();


            ViewData["IsPartnerAdmin"] = false;

            //check if logged in user is partner
            var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            if (currentUser != null)
            {
                var partner = await _context.Partners.Where(p => p.Email == currentUser.UserName).FirstOrDefaultAsync();

                if (partner != null)
                {
                    var partnerUser = await _context.PartnerUsers.Where(p => p.PartnerId == partner.Id && p.UserId == currentUser.Id).FirstOrDefaultAsync();
                    if (partnerUser != null)
                    {
                        ViewData["IsPartnerAdmin"] = partnerUser.IsAdmin;
                    }

                }
            }

            return View(partnerUsers);
        }

        [HttpGet]
        [Permission("PARTNERS:ENTRY")]
        public IActionResult CreatePartnerUser()
        {
            return View();
        }

        [HttpGet]
        [Permission("PARTNERS:ENTRY")]
        public IActionResult CreateServiceProviderFirmUser()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PARTNERS:ENTRY")]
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
                        var partnerUser = new PartnerUser
                        {
                            PartnerId = existingPartner.Id,
                            IsAdmin = viewModel.IsAdmin,
                            IsActive = false,
                            UserId = null,
                            FirstName = viewModel.FirstName,
                            SecondName = viewModel.SecondName,
                            ThirdName = viewModel.ThirdName,
                            FourthName = viewModel.FourthName,
                            Email = viewModel.Email,
                            Telephone = viewModel.Telephone
                        };
                        await _genericService.AddAsync(partnerUser);

                        await SendPartnerUserNotification(viewModel, existingPartner);

                        return RedirectToAction(nameof(UsersList), new { id = existingPartner.Id });
                    }
                }
            }
            TempData["Message"] = "Partner User created successfully";
            return RedirectToAction(nameof(Index));
        }

        [Permission("PARTNERS:MODIFIER")]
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
        public async Task<IActionResult> EditPartnerUser(PartnerUser model)
        {
            if (ModelState.IsValid)
            {
                var existingPartner = await _context.PartnerUsers.AsNoTracking().Where(p => p.Id == model.Id).FirstOrDefaultAsync();
                if (existingPartner != null)
                {
                    await _genericService.UpdateAsync(model);

                    TempData["Message"] = "Partner User updated successfully";

                    return RedirectToAction(nameof(UsersList), new { id = _protector.Protect(existingPartner.PartnerId.ToString()) });
                }
            }

            return RedirectToAction(nameof(UsersList));
        }

        [HttpGet]
        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> AddPartnerUser()
        {
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> AddPartnerUser(PartnerUser partnerUser)
        {
            var existingPartnerUser = await _context.PartnerUsers.Where(p => p.Email == partnerUser.Email).FirstOrDefaultAsync();
            if (existingPartnerUser != null)
            {
                return View(partnerUser);
            }

            _genericService.Add(partnerUser);
            TempData["Message"] = "Partner User created successfully";
            return RedirectToAction(nameof(UsersList), new { id = partnerUser.PartnerId });
        }

        [HttpGet]
        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> AddServiceProviderUser(bool isQAUser = false)
        {
            ViewData["PartnerId"] = new SelectList(await _context
                .Partners.Where(i => i.PartnerType.Code == (isQAUser ? "QUALITYASSURANCE" : "DATACOLLECTION"))
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> AddServiceProviderUser(PartnerUser partnerUser, bool isQAUser = false)
        {
            var existingPartnerUser = await _context.PartnerUsers.Where(p => p.Email == partnerUser.Email).FirstOrDefaultAsync();
            if (existingPartnerUser != null)
            {
                return View(partnerUser);
            }
            if (ModelState.IsValid)
            {
                _genericService.Add(partnerUser);
                TempData["Message"] = "Partner User created successfully";
                return RedirectToAction(nameof(UsersList), new { id = partnerUser.PartnerId });
            }
            ViewData["PartnerId"] = new SelectList(await _context
                .Partners.Where(i => i.PartnerType.Code == (isQAUser ? "QUALITYASSURANCE" : "DATACOLLECTION"))
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            return View();
        }

        [Permission("PARTNERS:ENTRY")]
        public async Task<IActionResult> ApprovePartnerUser(int id)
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
                        existingPartnerUser.Partner.PartnerTypeId,
                        existingPartnerUser.FirstName,
                        existingPartnerUser.SecondName,
                        existingPartnerUser.ThirdName,
                        existingPartnerUser.FourthName,
                        existingPartnerUser.Telephone,
                        User.GetUserId());

                    //update partneruser with new user Id
                    if (newUser != null)
                    {
                        existingPartnerUser.UserId = newUser.Id;
                        existingPartnerUser.IsActive = true;

                        await _genericService.UpdateAsync(existingPartnerUser);
                    }
                }
            }
            TempData["Message"] = "Partner User approved successfully";
            return RedirectToAction(nameof(UsersList), new { id = existingPartnerUser.PartnerId });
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
                TempData["Message"] = "User created successfully";
                return user;
            }
            return null;
        }



        private async Task SendPartnerUserNotification(PartnerUser partnerUser, Partner partner)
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

        [Permission("PARTNERS:VIEW")]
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
    }
}
