using USR.Business.Models;
using USR.ViewModels.CommunityValidation;
using CvListViewModel = USR.ViewModels.CommunityValidation.CvListViewModel;

namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class CommunityValidationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IPdfService _pdfService;
        public CommunityValidationController(ApplicationDbContext context, GenericService genericService,
            IConfiguration configuration, IRazorViewRenderer viewRender, IPdfService pdfService)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _viewRender = viewRender;
            _pdfService = pdfService;
        }

        [Permission("COMMUNITY VALIDATION:VIEW")]
        public async Task<IActionResult> Index(CvListViewModel vm)
        {
            Expression<Func<CommunityValidationList, bool>> filter = x => true;

            vm.PageSize ??= 10;
            vm.Page ??= 1;

            var accessLevel = User.GetAccessLevelId();

            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Community.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions
                    .Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.RegionId);

            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Community.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts
                    .Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null))
                    .Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.Community.DistrictId == vm.DistrictId);
            }
            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "RCS")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);


            vm.Lists = await _context.CommunityValidationLists
                .Include(r => r.CommunityValidation)
                .Include(r => r.Status)
                .Include(r => r.Community.District.Region.State)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);


            return View(vm);
        }


        [Permission("COMMUNITY VALIDATION:ENTRY")]
        public async Task<IActionResult> Create()
        {
            if (!await _context.Households.AnyAsync(i => i.TypeId == 1 && i.Status.Code.Equals("A")))// Approved
            {
                TempData["Info"] = "No households ready for Community Validation";
                return RedirectToAction(nameof(Index));
            }
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [Permission("COMMUNITY VALIDATION:ENTRY")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommunityValidation communityValidation)
        {
            if (ModelState.IsValid)
            {
                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    StateId = communityValidation.StateId,
                    RegionId = communityValidation.RegionId,
                    DistrictId = communityValidation.DistrictId,
                    COmmunityId = communityValidation.CommunityId
                };
                var rs = await _genericService.QueryAsync<int>("GenerateCommunityValidationHouseholds", parameterList, commandTimeout: 0);
                if (rs.Code == 200)
                {
                    int id = rs.Data.First();

                    var count = rs.Data.First();

                    if (count == 0)
                    {
                        TempData["Info"] = $"No approved households found";

                        ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.StateId);

                        ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == communityValidation.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.RegionId);

                        ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == communityValidation.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.DistrictId);

                        ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == communityValidation.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.CommunityId);

                        return View(communityValidation);

                    }
                    else if (count == 1)
                    {
                        TempData["Message"] = $"{count} Community Validation List created successfully";
                    }
                    else
                    {
                        TempData["Message"] = $"{count} Community Validation Lists created successfully";
                    }

                    return RedirectToAction(nameof(Index), new { id });
                }

                TempData["Error"] = rs.Msg;

            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.StateId);

            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == communityValidation.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.RegionId);

            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == communityValidation.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityValidation.DistrictId);

            return View(communityValidation);
        }

        // TODO make private
        [Permission("COMMUNITY VALIDATION:VIEW")]
        public async Task<IActionResult> Households(CvDownloadViewModel vm)
        {
            vm.Details = await _context.CvListDetailView
                .Where(i => i.CommunityValidationListId == vm.Id)
                .ToListAsync();

            var listId = vm.Details.First().CommunityValidationListId;

            var list = await _context.CommunityValidationLists
                .Include(i => i.Status)
                .Include(i => i.Community)
                .SingleOrDefaultAsync(i => i.Id == listId);

            vm.Community = list.Community.Name;
            vm.Status = list.Status.Code;
            return View(vm);
        }

        [Permission("COMMUNITY VALIDATION:APPROVAL")]
        public async Task<IActionResult> Remove(int id)
        {
            var vm = new CvListDetailsViewModel
            {
                Detail = await _context.CommunityValidationListDetails.Include(i => i.Household).SingleAsync(i => i.Id == id)
            };
            ViewData["ReasonId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CVRR").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View(vm);
        }

        [HttpPost]
        [Permission("COMMUNITY VALIDATION:APPROVAL")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(CvListDetailsViewModel vm)
        {
            var obj = await _context.CommunityValidationListDetails.FindAsync(vm.Id);
            var hh = await _context.Households.SingleAsync(i => i.Id == obj.HouseholdId && i.TypeId == 1);
            var list = await _context.CommunityValidationLists.FindAsync(obj.CommunityValidationListId);


            obj.ActionedById = User.GetUserId();
            obj.ActionedOn = DateTime.UtcNow;
            obj.Remarks = vm.Remarks;

            var statusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "CVR").Select(i => i.Id).FirstOrDefaultAsync();
            obj.StatusId = statusId;

            obj.ReasonId = vm.ReasonId;

            hh.StatusId = statusId;

            await _genericService.UpdateAsync(obj);

            await _genericService.UpdateAsync(hh);

            list.Rejected = await _context.CommunityValidationListDetails.CountAsync(i => i.CommunityValidationListId == list.Id && i.StatusId == statusId);
            await _genericService.UpdateAsync(list);

            TempData["Message"] = "Household removed successfully";

            return RedirectToAction(nameof(Households), new { id = obj.CommunityValidationListId });
        }

        [Permission("COMMUNITY VALIDATION:APPROVAL")]
        public async Task<IActionResult> Approve(int id)
        {
            var vm = new CvListApprovalViewModel
            {
                List = await _context.CommunityValidationLists.Include(i => i.Community).SingleAsync(i => i.Id == id)
            };

            return View(vm);
        }

        [HttpPost]
        [Permission("COMMUNITY VALIDATION:APPROVAL")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(CvListApprovalViewModel vm, IFormFile file)
        {
            var list = await _context.CommunityValidationLists.FindAsync(vm.Id);
            if (file != null && file.Length > 0)
            {
                var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                var path = $"{_config.GetSection("DirectorySettings:SharedFilesFolder").Value}";
                var stream = new FileStream(path + fileName, FileMode.Create);
                await file.CopyToAsync(stream);
                list.SignedValidationList = fileName;
            }
            list.ApprovedById = User.GetUserId();
            list.ApprovedOn = DateTime.UtcNow;
            list.ApprovalRemarks = vm.Remarks;
            list.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CVS" && i.Code == "Approved").Select(i => i.Id).FirstOrDefaultAsync();
            await _genericService.UpdateAsync(list);
            var parameterList = new
            {
                UserId = User.GetUserId(),
                Id = vm.Id,
            };
            var rs = await _genericService.QueryAsync<int>("CommunityValidationApprove", parameterList);
            if (rs.Code == 200)
            {
                int id = rs.Data.First();
                TempData["Message"] = "Community Validation List approved and households added to USR database";
                return RedirectToAction(nameof(Index), new { id });
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            return RedirectToAction(nameof(Index));
        }


        [Permission("COMMUNITY VALIDATION:DOWNLOAD")]
        public async Task<IActionResult> Download(CvDownloadViewModel vm)
        {
            vm.Details = await _context.CvListDetailView.Where(i => i.CommunityValidationListId == vm.Id).ToListAsync();
            vm.Community = await _context.CommunityValidationLists
                .Include(i => i.Community)
                .Where(i => i.Id == vm.Id)
                .Select(i => i.Community.Name)
                .FirstOrDefaultAsync();
            var html = await _viewRender.RenderViewToStringAsync("/Areas/Registration/Views/CommunityValidation/Download.cshtml", vm).ConfigureAwait(false);
            byte[] pdf = null;
            //_pdfService.ConvertLandscape(html);
            return File(pdf, "application/pdf", $"Community_Validation_List_{vm.Community}.pdf");
        }

        private async Task<bool> VerificationVisitExists(int id)
        {

            return await _context.VerificationVisits.AnyAsync(e => e.Id == id);
        }
    }
}
