using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace USR.WEB.Controllers
{
    [AllowAnonymous]
    public class GrievancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _config;
        private readonly ICompositeViewEngine _compositeViewEngine;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IPdfService _pdfService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        public GrievancesController(ApplicationDbContext context, IGenericService genericService, ISmsService smsService, IConfiguration configuration, ICompositeViewEngine compositeViewEngine, IRazorViewRenderer viewRender, IPdfService pdfService, IEmailService emailService)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _compositeViewEngine = compositeViewEngine;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _emailService = emailService;
            _smsService = smsService;
        }


        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Complaints(string message = null)
        {
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            var vm = new Grievance();

            ViewData["Success"] = message;
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complaints(Grievance grievance, IFormFile file, IFormCollection Form)
        {
            /*get default status*/
            int statusCodeId = await _context.SystemCodes.Where(c => c.Code == "GRC").Select(i => i.Id).FirstOrDefaultAsync();
            int statusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == statusCodeId && c.Code == "AR").Select(i => i.Id).FirstOrDefaultAsync();

            /*get default grievance status*/
            int grievanceStatusCodeId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(i => i.Id).FirstOrDefaultAsync();
            int grievanceStatusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == grievanceStatusCodeId && c.Code == "Pending").Select(i => i.Id).FirstOrDefaultAsync();
            if (grievance.ChannelId == 0)
            {
                /*get household id*/
                int _householdId = await _context.Households.CountAsync(c => c.Srn == grievance.ReceiverName && c.PhoneNumber == grievance.ReceiverTelephone);
                if (_householdId == 0)
                {
                    ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
                    ViewData["GrievanceCategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
                    ViewData["Error"] = "SRN # " + grievance.ReceiverName + " not found.";
                    return View(grievance);
                }
                else
                {
                    grievance.HouseholdId = await _context.Households.Where(c => c.Srn == grievance.ReceiverName).Select(i => i.Id).FirstOrDefaultAsync();
                }
            }
            ModelState.Remove("Email");
            if (ModelState.IsValid)
            {
                grievance.Id = 0;

                grievance.DateReceived = DateTime.UtcNow;
                grievance.CreatedOn = DateTime.UtcNow;
                grievance.CreatedById = User.GetUserId();
                grievance.StatusId = statusId;
                grievance.AdmissibilityId = 143;
                grievance.GrievanceStatusId = grievanceStatusId;
                grievance.ReceiverName = null;
                grievance.ChannelId = null;
                grievance.ReceiverTelephone = null;

                if (file != null && file.Length > 0)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\" + $"{_config.GetSection("DirectorySettings:GrievanceUploadsFolder").Value}");
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    //var path = $"{_config.GetSection("DirectorySettings:GrievanceUploadsFolder").Value}";
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\" + $"{_config.GetSection("DirectorySettings:GrievanceUploadsFolder").Value}");

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    grievance.DocumentName = fileName;

                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }

                await _genericService.AddAsync(grievance);

                grievance.GrievanceNumber = grievance.Id.ToString("00000000");

                await _genericService.UpdateAsync(grievance);


                await _smsService.SendSmsAsync("GRIEVANCE_CREATED", grievance, grievance.ClaimantTelephone);


                //ViewData["Success"] = "Grievance # " + grievance.Id.ToString("00000000") + " created successfully";
                ViewData["Error"] = null;
                return RedirectToAction("Complaints", new { message = "Grievance # " + grievance.Id.ToString("00000000") + " created successfully" });
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(grievance);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Tracker(Grievance vm)
        {
            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
            {
                /*check grievance*/
                int _exists = await _context.Grievances.CountAsync(c => c.GrievanceNumber == vm.GrievanceNumber);
                if (_exists > 0)
                {
                    /*check anonymous*/
                    var _isAnonymous = await _context.Grievances.Where(c => c.GrievanceNumber == vm.GrievanceNumber).Select(c => c.IsAnonymousId).FirstOrDefaultAsync();
                    if (_isAnonymous == 1)
                    {
                        int grievanceId = await _context.Grievances.Where(c => c.GrievanceNumber == vm.GrievanceNumber).Select(i => i.Id).FirstOrDefaultAsync();
                        vm = await _context.Grievances.FindAsync(grievanceId);
                        vm.GrievanceActions = await _context.GrievanceActions.Where(c => c.GrievanceId == grievanceId)
                            .OrderByDescending(r => r.Id)
                            .Include(r => r.DocumentType)
                            .Include(r => r.ActionType)
                            .Include(r => r.GrievanceTask)
                            .Include(r => r.AllocatedTo)
                            .ToListAsync();
                    }
                    else
                    {
                        _exists = await _context.Grievances.CountAsync(c => c.GrievanceNumber == vm.GrievanceNumber || c.ClaimantTelephone == vm.ClaimantTelephone);
                        if (_exists > 0)
                        {
                            int grievanceId = await _context.Grievances.Where(c => c.GrievanceNumber == vm.GrievanceNumber).Select(c => c.Id).FirstOrDefaultAsync();
                            vm = await _context.Grievances.FindAsync(grievanceId);
                            vm.GrievanceActions = await _context.GrievanceActions.Where(c => c.GrievanceId == grievanceId)
                                .OrderByDescending(r => r.Id)
                                .Include(r => r.DocumentType)
                                .Include(r => r.ActionType)
                                .Include(r => r.GrievanceTask)
                                .Include(r => r.AllocatedTo)
                                .ToListAsync();
                        }
                    }
                }
            }
            return View(vm);
        }

        public async Task<IActionResult> OpenFile(int? id)
        {
            var org = await _context.Grievances.FindAsync(id);

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\" + $"{_config.GetSection("DirectorySettings:GrievanceUploadsFolder").Value}");
            path += org.DocumentName;

            var net = new System.Net.WebClient();
            var data = net.DownloadData(@"" + path);
            var content = new System.IO.MemoryStream(data);
            var contentType = "APPLICATION/octet-stream";
            var fileName = org.DocumentName;
            return File(content, contentType, fileName);

            //return RedirectToAction("Details", new { id = id});
        }

        public async Task<IActionResult> OpenActionFile(int? id)
        {
            var org = await _context.GrievanceActions.FindAsync(id);

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\" + $"{_config.GetSection("DirectorySettings:GrievanceUploadsFolder").Value}");
            path += org.FileName;

            var net = new System.Net.WebClient();
            var data = net.DownloadData(@"" + path);
            var content = new System.IO.MemoryStream(data);
            var contentType = "APPLICATION/octet-stream";
            var fileName = org.FileName;
            return File(content, contentType, fileName);

            //return RedirectToAction("Details", new { id = id});
        }

        [AllowAnonymous]
        [Permission("SETUP PARAMETERS:VIEW")]
        public async Task<IActionResult> ComplaintFormPrint(int Id)
        {
            var grievance = await _genericService.GetOneAsync<Grievance>(
                                           x => x.Id == Id,
                                           "CreatedBy,ModifiedBy,ApprovedBy,Household,GrievanceTask,GrievanceCategory,Status," +
                                           "AllocatedTo,ClaimantType,ClaimantGender,District,GrievanceStatus,RejectionReason,Admissibility,Sex");

            grievance.GrievanceActions = await _context.GrievanceActions.Where(c => c.GrievanceId == Id).ToListAsync();
            var complaintFormHtml = await _viewRender.RenderViewToStringAsync("/Areas/Grievances/Views/Grievances/_complaintForm.cshtml", grievance);

            byte[] pdf = [];
            //_pdfService.Convert(complaintFormHtml);
            return File(pdf, "application/pdf", $"Grievance-{grievance.GrievanceNumber}.pdf");
        }
    }
}
