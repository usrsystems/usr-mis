using Microsoft.AspNetCore.Mvc.ViewEngines;
using USR.ViewModels.Grievances;


namespace USR.Web.Areas.Grievances.Controllers
{
    [Authorize]
    [Area("Grievances")]
    public class GrievancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly ICompositeViewEngine _compositeViewEngine;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IPdfService _pdfService;
        private readonly IEmailService _emailService;

        public GrievancesController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, ICompositeViewEngine compositeViewEngine, IRazorViewRenderer viewRender, IPdfService pdfService, IEmailService emailService)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _compositeViewEngine = compositeViewEngine;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _emailService = emailService;
        }


        [Permission("GRIEVANCES MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(GrievancesListViewModel vm)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            var userId = User.GetUserId();

            var userRoleId = await _context.Users.Where(c => c.Id == userId).Select(c => c.RoleId).FirstOrDefaultAsync();

            var nationalRoleId = await _context.Roles.Where(c => c.Name == "GRM Officer (National Level)").Select(c => c.Id).FirstOrDefaultAsync();

            var _allocatedTasks = await _context.GrievanceActions.Where(c => c.AllocatedToId == userId).Select(c => c.GrievanceId).ToListAsync();

            /*Limit to cases allocated to user*/
            if (userRoleId == nationalRoleId)
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && _allocatedTasks.Contains(c.Id));

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            // var districts = _context.Districts.AsQueryable();
            Expression<Func<District, bool>> districtsFilter = x => true;
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                districtsFilter = districtsFilter.And(i => i.Region.StateId == User.GetStateId());
                filter = filter.And(i => i.District.Region.StateId == User.GetStateId());
            }
            if (accessLevel.Equals("R"))
            {
                filter = filter.And(i => i.District.RegionId == User.GetUserRegionId());
                districtsFilter = districtsFilter.And(i => i.RegionId == User.GetUserRegionId());
            }
            if (accessLevel.Equals("D"))
            {
                filter = filter.And(i => i.DistrictId == User.GetDistrictId());
                districtsFilter = districtsFilter.And(i => i.Id == User.GetDistrictId());
            }


            ViewData["DistrictId"] = new SelectList(await _context.Districts
                .Where(districtsFilter)
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.GrievanceCategoryId);
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceCommunicationModeId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GRC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["GrievanceStatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Grievance Status").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceStatusId);

            if (!string.IsNullOrEmpty(vm.ReceiverName))
                filter = filter.And(i => i.ReceiverName.ToLower().Contains(vm.ReceiverName.ToLower()));

            if (!string.IsNullOrEmpty(vm.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.ToLower().Contains(vm.ReceiverAddress.ToLower()));

            if (!string.IsNullOrEmpty(vm.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.NationalId));

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.GrievanceCategoryId != null)
            {
                filter = filter.And(i => i.GrievanceCategoryId == vm.GrievanceCategoryId);
            }
            if (vm.GrievanceCommunicationModeId != null)
            {
                filter = filter.And(i => i.GrievanceCommunicationModeId == vm.GrievanceCommunicationModeId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }
            if (vm.GrievanceStatusId != null)
            {
                filter = filter.And(i => i.GrievanceStatusId == vm.GrievanceStatusId);
            }
            if (vm.IsHousehold == 1)
            {
                filter = filter.And(i => i.Household == null);
            }
            else if (vm.IsHousehold == 2)
            {
                filter = filter.And(i => i.Household != null);
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            if (vm.SexId == 1)
            {
                filter = filter.And(i => string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else if (vm.SexId == 2)
            {
                filter = filter.And(i => !string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            vm.Grievances = await _context.Grievances
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.GrievanceCategory)
                .Include(r => r.Sex)
                .Include(r => r.Status)
                .Include(r => r.Reason)
                .Include(r => r.RejectionReason)
                .Include(r => r.GrievanceStatus)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        public async Task<IActionResult> Beneficiaries (IFormCollection Form)
        {
            var _otherRejectionReason = Form["OtherRejectionReason"].ToString();
            var grievanceCommunicationModeId = Form["GrievanceCommunicationModeId"].ToString();

            var id = await _context.Households
                    .Where(i => i.Srn == _otherRejectionReason || i.PhoneNumber == _otherRejectionReason)
                    .OrderByDescending(i => i.Id)
                    .Select(i => (int?)i.Id)
                    .FirstOrDefaultAsync();
            if (id != null)
                return RedirectToAction("Create", new { id, grievanceCommunicationModeId = grievanceCommunicationModeId });

            TempData["Info"] = "No household found with the given SRN / Phone Number";

            return RedirectToAction(nameof(Create));
        }

        [Permission("GRIEVANCES MANAGEMENT:ENTRY")]
        public async Task<IActionResult> Consent(int? id)
        {
            var vm = new ConsentViewModel
            {
                Consent = await _context.SystemSettings.Where(i => i.key == "GRIEVANCE.CONSENT").Select(i => i.Value).FirstOrDefaultAsync(),
                Id = id
            };
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(vm);

        }

        [Permission("GRIEVANCES MANAGEMENT:VIEW")]
        public async Task<IActionResult> Search(BeneficiaryFilterViewModel vm)
        {

            if (!string.IsNullOrEmpty(vm.Srn) || !string.IsNullOrEmpty(vm.PhoneNumber) || !string.IsNullOrEmpty(vm.Name))
            {
                Expression<Func<Household, bool>> filter = x => true;

                if (!string.IsNullOrEmpty(vm.Srn))
                {
                    filter = filter.And(i => i.Srn.Contains(vm.Srn));
                }
                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber) || i.OtherPhoneNumber.Contains(vm.PhoneNumber));
                }

                if (!string.IsNullOrEmpty(vm.Name))
                {
                    filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
                }
                var pageSize = vm.PageSize ?? 10;
                var page = vm.Page ?? 1;
                vm.Households = await _context.Households
                   .Include(r => r.Status)
                   .Include(r => r.District.Region.State)
                   .OrderByDescending(i => i.Id)
                   .Where(i => i.TypeId == 1)
                   .Where(filter)
                   .ToPagedListAsync(page, pageSize);
            }
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewBag.ChangeTypes = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "UpdateTypes").ToListAsync();
            return View(vm);
        }


        [Permission("GRIEVANCES MANAGEMENT:ENTRY")]
        public async Task<IActionResult> Create(int? Id, int? grievanceCommunicationModeId)
        {
            ViewData["IsHousehold"] = Id;
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["IsAnonymousId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievanceCommunicationModeId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceId"] = new SelectList(await _context.Grievances.Where(i => i.HouseholdId == Id && i.GrievanceStatusId == 219).Select(i => new { i.Id, i.GrievanceNumber }).ToListAsync(), "Id", "GrievanceNumber"); //only consider feedback not satisfied for household
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ComplaintReasons").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["IsUsrRegisteredId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            var household = await _context.Households
                .Include(h => h.HouseholdMembers)
                .Include(h => h.District)
                .ThenInclude(d => d.Region)
                .ThenInclude(r => r.State)
                .Where(h => h.Id == Id)
                .FirstOrDefaultAsync();
            var userId = User.GetUserId();
            var user = await _context.Users.FindAsync(userId);
            if (Id != null && Id > 0)
            {
                ViewData["HouseholdMemberId"] = new SelectList(household.HouseholdMembers.Select(i => new { i.Id, i.MemberFullName }).ToList(), "Id", "MemberFullName");
                ViewData["Region"] = household.District.Region.Name;
                ViewData["State"] = household.District.Region.State.Name;
    
                var vm = new Grievance
                {
                    ClaimantFullName = household != null
                        ? (
                            household.HouseholdMembers.Count() > 1
                                ? household.HouseholdMembers.Where(c => c.RelationshipId == 9).Select(c => c.MemberFullName).FirstOrDefault()
                                : household.ApplicantFullName
                        )
                        : null,
                    ClaimantTelephone = household.PhoneNumber,
                    ClaimantNationalId = household.IdentityNumber,
                    DistrictId = household.DistrictId,
                    HouseholdId = Id,
                    Household = household,
                    ReceiverName = User.GetDisplayName(),
                    ReceiverAddress = user.Email,
                    ReceiverTelephone = user.PhoneNumber,
                    NationalId = user.NationalIdNo
                };

                vm.Household.District = household.District;
                vm.Household.IdentityType = await _context.SystemCodeDetails.FindAsync(household.IdentityTypeId);
                ViewBag.IsHousehold = Id;
                return View(vm);
            }
            if (Id == 0)
            {
                var vm = new Grievance
                {
                    ReceiverName = User.GetDisplayName(),
                    ReceiverAddress = user.Email,
                    ReceiverTelephone = user.PhoneNumber,
                    NationalId = user.NationalIdNo
                };
                ViewBag.IsHousehold = 0;
                return View(vm);
            }
            if (Id == null)
            {
                var vm = new Grievance();

                return View(vm);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:ENTRY")]
        public async Task<IActionResult> Create(Grievance grievance, IFormFile file)
        {
            /*get default status*/
            int statusCodeId = await _context.SystemCodes.Where(c => c.Code == "GRC").Select(c => c.Id).FirstOrDefaultAsync();
            int statusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == statusCodeId && c.Code == "AR").Select(c => c.Id).FirstOrDefaultAsync();

            /*get default grievance status*/
            int grievanceStatusCodeId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(c => c.Id).FirstOrDefaultAsync();
            int grievanceStatusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == grievanceStatusCodeId && c.Code == "Pending").Select(c => c.Id).FirstOrDefaultAsync();
            int admissibilityId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility" && i.Code == "Yes").Select(c => c.Id).FirstOrDefaultAsync();


            ModelState.Remove("Email");
            if (ModelState.IsValid)
            {
                grievance.Id = 0;
                grievance.AdmissibilityId = admissibilityId;
                grievance.CreatedOn = DateTime.UtcNow;
                grievance.CreatedById = User.GetUserId();
                grievance.StatusId = statusId;
                grievance.GrievanceStatusId = grievanceStatusId;

                if (file != null && file.Length > 0)
                {
                    var filePath = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }

                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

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

                TempData["message"] = "Grievance # " + grievance.Id.ToString("00000000") + " created successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["IsAnonymousId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.IsAnonymousId);
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", grievance.GrievanceCategoryId);
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.GrievanceCommunicationModeId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.SexId);
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.AdmissibilityId);
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.AdmissibilityId);
            ViewData["IsUsrRegisteredId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BA").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", grievance.IsUsrRegisteredId);


            return View(grievance);
        }

        [Permission("GRIEVANCES MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Edit(int Id)
        {
            ViewData["IsHousehold"] = Id;
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.GrievanceCategories.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceId"] = new SelectList(await _context.Grievances.Where(i => i.HouseholdId == Id && i.GrievanceStatusId == 219).Select(i => new { i.Id, i.GrievanceNumber }).ToListAsync(), "Id", "GrievanceNumber"); //only consider feedback not satisfied for household
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseholdMemberId"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == Id).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");

            var vm = await _context.Grievances.FindAsync(Id);

            if (vm.ReceiverName == null)
            {
                var userId = User.GetUserId();
                var user = await _context.Users.FindAsync(userId);

                vm.ReceiverName = User.GetDisplayName();
                vm.ReceiverAddress = user.Email;
                vm.ReceiverTelephone = user.PhoneNumber;
                vm.NationalId = user.NationalIdNo;
            }
            var household = await _context.Households
                .Include(h => h.District)
                .ThenInclude(d => d.Region)
                .ThenInclude(r => r.State)
                .Where(h => h.Id == vm.HouseholdId)
                .FirstOrDefaultAsync();
            vm.Household = household;
            if (household != null)
            {
                vm.Household.District = await _context.Districts.FindAsync(household.DistrictId);
                vm.Household.IdentityType = await _context.SystemCodeDetails.FindAsync(household.IdentityTypeId);

                ViewData["Region"] = household.District.Region.Name;
                ViewData["State"] = household.District.Region.State.Name;
                ViewData["IsHousehold"] = Id;
            }
            else
                ViewData["IsHousehold"] = 0;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Edit(Grievance grievance)
        {
            if (grievance.ReceiverName == null)
            {
                var userId = User.GetUserId();
                var user = _context.Users.Find(userId);
                grievance.ReceiverName = User.GetDisplayName();
                grievance.ReceiverAddress = user.Email;
                grievance.ReceiverTelephone = user.PhoneNumber;
                grievance.NationalId = user.NationalIdNo;
            }

            ModelState.Remove("Email");

            if (ModelState.IsValid)
            {
                grievance.AdmissibilityId = 143;
                grievance.ModifiedOn = DateTime.UtcNow;
                grievance.ModifiedById = User.GetUserId();

                grievance.GrievanceNumber = grievance.Id.ToString("00000000");
                await _genericService.UpdateAsync(grievance);

                TempData["message"] = "Grievance # " + grievance.Id.ToString("00000000") + " updated successfully";
                return RedirectToAction(nameof(Index));
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["GrievanceCategoryId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["ClaimantTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Claimant Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseholdMemberId"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == grievance.HouseholdId).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");

            return View(grievance);
        }

        [Permission("GRIEVANCES MANAGEMENT:VIEW")]
        public async Task<IActionResult> Details(int Id)
        {
            var grievance = await _context.Grievances
                .Include(g => g.CreatedBy).Include(g => g.ModifiedBy).Include(g => g.ApprovedBy).Include(g => g.GrievanceTask)
                .Include(g => g.GrievanceCategory).Include(g => g.Status).Include(g => g.AllocatedTo).Include(g => g.ClaimantType)
                .Include(g => g.ClaimantGender).Include(g => g.GrievanceStatus).Include(g => g.RejectionReason)
                .Include(g => g.Household)
                    .ThenInclude(g => g.District)
                    .ThenInclude(g => g.Region)
                    .ThenInclude(g => g.State)
                .Include(g => g.Household)
                .Where(g => g.Id == Id)
                .FirstOrDefaultAsync();

            if (grievance.ReceiverName == null)
            {
                var userId = User.GetUserId();
                var user = await _context.Users.FindAsync(userId);
                grievance.ReceiverName = User.GetDisplayName();
                grievance.ReceiverAddress = user.Email;
                grievance.ReceiverTelephone = user.PhoneNumber;
                grievance.NationalId = user.NationalIdNo;
            }

            if (grievance.Household != null)
            {
                ViewData["Region"] = grievance.Household.District.Region.Name;
                ViewData["State"] = grievance.Household.District.Region.State.Name;
            }

            int statusCodeId = await _context.SystemCodes.Where(c => c.Code == "GRC").Select(c => c.Id).FirstOrDefaultAsync();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Where(i => i.SystemCodeId == statusCodeId && i.OrderNo != 1).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceCommunicationModeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["RejectionReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceTaskId"] = new SelectList(await _context.GrievanceCategoryTasks.Where(i => i.CategoryId == grievance.GrievanceCategoryId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", grievance.GrievanceTaskId);

            ViewData["AllocatedToId"] = new SelectList(await _context.Users.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");

            /*get grievance actions*/
            grievance.GrievanceActions = await _context.GrievanceActions.Where(c => c.GrievanceId == Id)
                .OrderByDescending(r => r.Id)
                .Include(r => r.DocumentType)
                .Include(r => r.ActionType)
                .Include(r => r.GrievanceTask)
                .Include(r => r.AllocatedTo)
                .ToListAsync();

            return View(grievance);
        }

        [HttpPost]
        [Permission("GRIEVANCES MANAGEMENT:APPROVAL")]
        public async Task<IActionResult> Approval(Grievance vm)
        {
            if (vm.ReceiverName == null)
            {
                var userId = User.GetUserId();
                var user = await _context.Users.FindAsync(userId);

                vm.ReceiverName = User.GetDisplayName();
                vm.ReceiverAddress = user.Email;
                vm.ReceiverTelephone = user.PhoneNumber;
                vm.NationalId = user.NationalIdNo;
            }

            ModelState.Remove("Email");
            if (ModelState.IsValid)
            {
                var grievance = _context.Grievances
                   .Single(i => i.Id == vm.Id);

                /*get open status if approved*/
                int grievanceStatusCodeId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status")
                    .Select(x => x.Id).FirstOrDefaultAsync();

                int grievanceStatusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == grievanceStatusCodeId && c.Code == "Open").Select(x => x.Id).FirstOrDefaultAsync();
                grievance.GrievanceTaskId = vm.GrievanceTaskId;
                grievance.AllocatedToId = vm.AllocatedToId;
                grievance.AllocatedTo = await _context.Users.FindAsync(vm.AllocatedToId);
                grievance.AllocationNotes = vm.AllocationNotes;

                if (vm.RejectionReasonId != null)
                {
                    grievanceStatusId = await _context.SystemCodeDetails.Where(c => c.SystemCodeId == grievanceStatusCodeId && c.Code == "Rejected").Select(x => x.Id).FirstOrDefaultAsync();
                    grievance.GrievanceTaskId = null;
                    grievance.AllocatedToId = null;
                    grievance.AllocationNotes = null;
                }

                grievance.StatusId = vm.StatusId;
                grievance.GrievanceCategoryId = vm.GrievanceCategoryId;
                grievance.GrievanceCommunicationModeId = vm.GrievanceCommunicationModeId;
                grievance.RejectionReasonId = vm.RejectionReasonId;
                grievance.OtherRejectionReason = vm.OtherRejectionReason;
                grievance.ApprovalNotes = vm.ApprovalNotes;

                grievance.GrievanceStatusId = grievanceStatusId;
                grievance.GrievanceNumber = grievance.Id.ToString("00000000");
                grievance.ApprovedOn = DateTime.UtcNow;
                grievance.ApprovedById = User.GetUserId();
                _genericService.Update(grievance);

                /*Add new open action*/
                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = vm.Id,
                    ActionTypeId = grievanceStatusId,
                    Comments = vm.AllocationNotes,
                    GrievanceTaskId = vm.GrievanceTaskId,
                    AllocatedToId = vm.AllocatedToId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };


                await _genericService.AddAsync(grievanceAction);

                /*send email*/
                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "";
                    if (grievance.RejectionReasonId == null)
                    {
                        mailBody = "Grievance # " + grievance.GrievanceNumber + " has been accepted and it is now pending resolution.<br/>" +
                   "You will be notified of the outcome in due course.";
                    }
                    else
                    {
                        var rej = await _context.SystemCodeDetails.Where(c => c.Id == grievance.RejectionReasonId).Select(c => c.Description).FirstOrDefaultAsync();
                        mailBody = $"Grievance {grievance.GrievanceNumber} has been rejected. <br/>Reason:{rej} {vm.OtherRejectionReason}";
                    }


                    if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                    {
                        await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                        {
                            Email = new GrievanceApprovalEmail
                            {
                                Name = grievance.ClaimantFullName,
                                Message = mailBody,
                                Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                                PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                            },
                            To = grievance.ClaimantAddress,
                            Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                        });
                    }


                    if (grievance.RejectionReasonId == null)
                    {
                        if (!string.IsNullOrEmpty(grievance.AllocatedTo.Email.ToString()))
                        {

                            mailBody = "Dear " + grievance.AllocatedTo.DisplayName + "," +
                                  Environment.NewLine + String.Empty + Environment.NewLine +

                              "Grievance # " + grievance.GrievanceNumber + " has been allocated to you for your action." +
                                   Environment.NewLine + String.Empty + Environment.NewLine +

                                   "Best Regards";

                            await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                            {
                                Email = new GrievanceApprovalEmail
                                {
                                    Name = grievance.ClaimantFullName,

                                    Message = mailBody,

                                    Title = "Grievance # " + grievance.GrievanceNumber,
                                    PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                                },
                                To = grievance.ClaimantAddress,
                                Subject = "Grievance # " + grievance.GrievanceNumber,
                            });
                        }
                    }
                }



                if (grievance.RejectionReasonId != null)
                {
                    TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " rejected successfully.";
                }
                else
                {
                    TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " reviewed and task allocated successfully.";
                }


                TempData["KEY"] = "success";

                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        [Permission("GRIEVANCES MANAGEMENT:FOLLOW UP")]
        public async Task<IActionResult> FollowUp(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["minDate"] = DateTime.Now;
            ViewData["maxDate"] = DateTime.Now;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:FOLLOW UP")]
        public async Task<IActionResult> FollowUp(GrievanceActionViewModel model, IFormFile file)
        {

            if (file != null && file.Length > 0)
            {
                string pdfExtension = Path.GetExtension(file.FileName).ToLower();
                if (pdfExtension != ".pdf")
                {
                    TempData["Error"] = $"Invalid file type({pdfExtension}). Please upload PDF";
                    return RedirectToAction("Details", new { id = model.Id });
                }

            }
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.Code == "Follow Up");
                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    DateClaimantInformed = model.DateClaimantInformed,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    ExpectedResolutionDate = model.ExpectedResolutionDate,
                    Comments = model.Comment,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    grievanceAction.DocumentTypeId = model.DocumentTypeId;
                    grievanceAction.FileName = fileName;
                    grievanceAction.FilePath = path;
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();

                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Grievance # " + grievance.GrievanceNumber + " has been followed up." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";

                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,

                            Message = mailBody,

                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status "
                    });
                }


                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Followed Up Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Follow Up on  the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("GRIEVANCES MANAGEMENT:ESCALATE")]
        public async Task<IActionResult> Escalate(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceTaskId"] = new SelectList(await _context.GrievanceCategoryTasks.Where(i => i.CategoryId == model.Grievance.GrievanceCategoryId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", model.Grievance.GrievanceTaskId);

            ViewData["AllocatedToId"] = new SelectList(await _context.Users.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:ESCALATE")]
        public async Task<IActionResult> Escalate(GrievanceActionViewModel model, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string pdfExtension = Path.GetExtension(file.FileName).ToLower();
                if (pdfExtension != ".pdf")
                {
                    TempData["Error"] = $"Invalid file type({pdfExtension}). Please upload PDF";
                    return RedirectToAction("Details", new { id = model.Id });
                }

            }
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.Code == "Escalated");
                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    DateClaimantInformed = model.DateClaimantInformed,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    ExpectedResolutionDate = model.ExpectedResolutionDate,
                    Comments = model.Comment,
                    GrievanceTaskId = model.GrievanceTaskId,
                    AllocatedToId = model.AllocatedToId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    grievanceAction.DocumentTypeId = model.DocumentTypeId;
                    grievanceAction.FileName = fileName;
                    grievanceAction.FilePath = path;
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();

                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Dear " + grievance.ClaimantFullName + "," +
                       Environment.NewLine + String.Empty + Environment.NewLine +

                   "Grievance # " + grievance.GrievanceNumber + " has been escalated." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";
                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,
                            Message = mailBody,
                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                    });
                }


                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Escalated Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Escalating of the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("GRIEVANCES MANAGEMENT:RESOLVE")]
        public async Task<IActionResult> Resolve(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["GrievanceTaskId"] = new SelectList(await _context.GrievanceCategoryTasks.Where(i => i.CategoryId == model.Grievance.GrievanceCategoryId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["AllocatedToId"] = new SelectList(await _context.Users.Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:RESOLVE")]
        public async Task<IActionResult> Resolve(GrievanceActionViewModel model, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string pdfExtension = Path.GetExtension(file.FileName).ToLower();
                if (pdfExtension != ".pdf")
                {
                    TempData["Error"] = $"Invalid file type({pdfExtension}). Please upload PDF";
                    return RedirectToAction("Details", new { id = model.Id });
                }

            }
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.Code == "Resolved");
                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    Comments = model.Comment,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    grievanceAction.DocumentTypeId = model.DocumentTypeId;
                    grievanceAction.FileName = fileName;
                    grievanceAction.FilePath = path;
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                grievance.DateResolved = DateTime.UtcNow;
                grievance.ResolvedById = User.GetUserId();
                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();

                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Dear " + grievance.ClaimantFullName + "," +
                       Environment.NewLine + String.Empty + Environment.NewLine +

                   "Grievance # " + grievance.GrievanceNumber + " has been resolved." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";
                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,

                            Message = mailBody,

                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                    });
                }


                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Resolved Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Resolving of the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("GRIEVANCES MANAGEMENT:FEEDBACK")]
        public async Task<IActionResult> Feedback(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:FEEDBACK")]
        public async Task<IActionResult> Feedback(GrievanceActionViewModel model, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string pdfExtension = Path.GetExtension(file.FileName).ToLower();
                if (pdfExtension != ".pdf")
                {
                    TempData["Error"] = $"Invalid file type({pdfExtension}). Please upload PDF";
                    return RedirectToAction("Details", new { id = model.Id });
                }

            }
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                int feedbackId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(c => c.Id).FirstOrDefaultAsync();
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == feedbackId && x.Code == "Feedback");
                if (model.FeedbackOutcomeId == 0)
                    followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == feedbackId && x.Code == "Open");

                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    FeedbackDate = model.FeedbackDate,
                    Comments = model.Comment,
                    FeedbackOutcomeId = model.FeedbackOutcomeId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    grievanceAction.DocumentTypeId = model.DocumentTypeId;
                    grievanceAction.FileName = fileName;
                    grievanceAction.FilePath = path;
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                grievance.FeedbackDate = DateTime.UtcNow;

                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();

                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Dear " + grievance.ClaimantFullName + "," +
                       Environment.NewLine + String.Empty + Environment.NewLine +

                   "Grievance # " + grievance.GrievanceNumber + " feedback has been submitted." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";
                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,

                            Message = mailBody,

                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                    });
                }


                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Feedback Confirmed Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Confirming Feedback of the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("GRIEVANCES MANAGEMENT:CLOSE")]
        public async Task<IActionResult> Close(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:CLOSE")]
        public async Task<IActionResult> Close(GrievanceActionViewModel model, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string pdfExtension = Path.GetExtension(file.FileName).ToLower();
                if (pdfExtension != ".pdf")
                {
                    TempData["Error"] = "Invalid file type. Please upload PDF format.";
                    return RedirectToAction("Details", new { id = model.Id });
                }

            }
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                int closedId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(c => c.Id).FirstOrDefaultAsync();
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == closedId && x.Code == "Closed");

                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    Comments = model.Comment,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    grievanceAction.DocumentTypeId = model.DocumentTypeId;
                    grievanceAction.FileName = fileName;
                    grievanceAction.FilePath = path;
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }
                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                grievance.DateClosed = DateTime.UtcNow;
                grievance.ClosedById = User.GetUserId();
                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();
                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Dear " + grievance.ClaimantFullName + "," +
                       Environment.NewLine + String.Empty + Environment.NewLine +

                   "Grievance # " + grievance.GrievanceNumber + " has been closed." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";
                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,

                            Message = mailBody,

                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                    });
                }

                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Closed Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Closing of the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("GRIEVANCES MANAGEMENT:REASSIGN")]
        public async Task<IActionResult> Reassign(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var model = new GrievanceActionViewModel
            {
                GrievanceId = id.Value,
                Grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == id)
            };
            var action = await _context.GrievanceActions.OrderByDescending(i => i.Id).FirstOrDefaultAsync(i => i.GrievanceId == id);
            Expression<Func<ApplicationUser, bool>> filter = x => true;
            if (action != null)
            {
                filter = filter.And(i => i.Id != action.AllocatedToId);
            }

            ViewData["GrievanceTaskId"] = new SelectList(await _context.GrievanceCategoryTasks.Where(i => i.CategoryId == model.Grievance.GrievanceCategoryId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            ViewData["AllocatedToId"] = new SelectList(await _context.Users.Where(filter).Select(i => new { i.Id, i.DisplayName }).ToListAsync(), "Id", "DisplayName");
            ViewData["minmaxDate"] = DateTime.UtcNow;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("GRIEVANCES MANAGEMENT:REASSIGN")]
        public async Task<IActionResult> Reassign(GrievanceActionViewModel model)
        {
            try
            {
                var grievance = await _genericService.GetOneAsync<Grievance>(c => c.Id == model.Id);
                int closedId = await _context.SystemCodes.Where(c => c.Code == "Grievance Status").Select(c => c.Id).FirstOrDefaultAsync();
                var followUpCaytegory = await _genericService.GetOneAsync<SystemCodeDetail>(x => x.SystemCodeId == closedId && x.Code == "Re-assign");

                var grievanceAction = new GrievanceAction
                {
                    GrievanceId = model.GrievanceId,
                    ActionTypeId = followUpCaytegory.Id,
                    ResponsibleName = model.ResponsiblePerson,
                    Comments = model.Comment,
                    GrievanceTaskId = model.GrievanceTaskId,
                    AllocatedToId = model.AllocatedToId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow,
                };

                await _genericService.AddAsync(grievanceAction);

                /*update grievance status*/
                grievance.GrievanceStatusId = followUpCaytegory.Id;
                await _genericService.UpdateAsync(grievance);

                await _genericService.SaveAsync();

                if (!string.IsNullOrEmpty(grievance.ClaimantAddress))
                {
                    string mailBody = "Dear " + grievance.ClaimantFullName + "," +
                       Environment.NewLine + String.Empty + Environment.NewLine +

                   "Grievance # " + grievance.GrievanceNumber + " has been Reassigned." +
                        Environment.NewLine + String.Empty + Environment.NewLine +

                        "Best Regards";

                    await _emailService.SendEmailAsync(new EmailViewModel<GrievanceApprovalEmail>
                    {
                        Email = new GrievanceApprovalEmail
                        {
                            Name = grievance.ClaimantFullName,

                            Message = mailBody,

                            Title = $"Grievance #{grievance.GrievanceNumber} Status ",
                            PortalLink = _config.GetSection("HostingSettings:SystemName").Value
                        },
                        To = grievance.ClaimantAddress,
                        Subject = $"Grievance #{grievance.GrievanceNumber} Status ",
                    });
                }

                TempData["MESSAGE"] = "Grievance # " + grievance.GrievanceNumber + " Reassigned Successfully";
                TempData["KEY"] = "success";
            }
            catch
            {
                TempData["MESSAGE"] = "Error on Reassigning of the Grievance";
                TempData["KEY"] = "danger";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }


        [BindProperty]
        public Microsoft.AspNetCore.Identity.UI.V4.Pages.Account.Internal.ExternalLoginModel.InputModel Input { get; set; }

        public class InputMode
        {
            public string CaptchaCode { get; set; }
        }

        [Permission("SETUP PARAMETERS:VIEW")]
        public async Task<IActionResult> ComplaintFormPrint(int Id)
        {
            var grievance = await _context.Grievances
                .Include(g => g.CreatedBy).Include(g => g.ModifiedBy).Include(g => g.ApprovedBy).Include(g => g.GrievanceTask)
                .Include(g => g.GrievanceCategory).Include(g => g.Status).Include(g => g.AllocatedTo).Include(g => g.ClaimantType)
                .Include(g => g.ClaimantGender).Include(g => g.District).Include(g => g.GrievanceStatus).Include(g => g.RejectionReason)
                .Include(g => g.Household).Include(g => g.Admissibility).Include(g => g.Sex)
                .Where(x => x.Id == Id).FirstOrDefaultAsync();

            grievance.GrievanceActions = await _context.GrievanceActions
                .Include(x => x.ActionType)
                .Include(x => x.GrievanceTask)
                .Include(x => x.AllocatedTo)
                .Include(x => x.DocumentType)
                .Include(x => x.CreatedBy)
                .Where(c => c.GrievanceId == Id).ToListAsync();
            var complaintFormHtml = await _viewRender.RenderViewToStringAsync("/Areas/Grievances/Views/Grievances/_complaintForm.cshtml", grievance);

            byte[] pdf = _pdfService.Convert(complaintFormHtml);
            return File(pdf, "application/pdf", $"Grievance-{grievance.GrievanceNumber}.pdf");
        }

        public async Task<IActionResult> CategoryList()
        {
            var categories = await _context.SystemCodeDetailView
                .Where(c => c.ParentCode == "GC")
                .Select(c => new { Id = c.Id, cName = c.Description })
                .ToListAsync();

            return View(categories);
        }

        public async Task<IActionResult> CategoryTasks(int Id)
        {
            var tasks = await _context.GrievanceCategoryTasks
                .Include(c => c.OrderNo)
                .Where(c => c.CategoryId == Id)
                .Select(c => new { c.OrderNo, c.Name })
                .ToListAsync();

            return View(tasks);
        }

        public JsonResult LoadTasks(int Id)
        {
            var subCatList = GetTasks(Id);
            return new JsonResult(subCatList);
        }

        [NonAction]
        public async Task<IEnumerable<SelectListItem>> GetTasks(int selectedCatId)
        {
            //generate empty list
            var selectList = new List<SelectListItem>();

            var subcategories = await _context.GrievanceCategoryTasks.Where(i => i.CategoryId == selectedCatId).ToListAsync();

            foreach (var subcategory in subcategories)
            {
                //add elements in dropdown
                selectList.Add(new SelectListItem
                {
                    Value = subcategory.Id.ToString(),
                    Text = subcategory.Name.ToString()
                });
            }
            return selectList;
        }
    }

    public class ListCategories
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }

    public class ListTasks
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }
}