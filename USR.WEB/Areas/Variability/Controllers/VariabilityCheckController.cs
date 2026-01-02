using BoldReports.Processing.ObjectModels;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using USR.Business.Models;
using USR.ViewModels.ApiModels;
using USR.ViewModels.ThirdParty;
using USR.ViewModels.VariabilityCheck;

namespace USR.WEB.Areas.Variability.Controllers
{
    [Authorize]
    [Area("Variability")]
    [Permission("VARIABILITY CHECKS:VIEW")]
    public class VariabilityCheckController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        public VariabilityCheckController(ApplicationDbContext context, GenericService genericService,
            IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _mapper = mapper;
            _config = configuration;
        }

        [Permission(name: "VARIABILITY CHECKS:APPROVE")]
        public async Task<IActionResult> Index(VariabilityCheckViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.VariabilityLocations = await _context.VariabilityCheckSampleLocationsView.ToPagedListAsync(page, pageSize);

            var variancethreshold = await _context.SystemSettings.Where(x => x.key == "HOUSEHOLDS.REGISTRATION.VARIANCE").FirstOrDefaultAsync();
            vm.VarianceThreshhold = Convert.ToDecimal(variancethreshold.Value);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View(vm);
        }

        public async Task<IActionResult> HouseholdsVariability(VariabilityCheckViewModel vm)
        {

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(pageSize);

            vm.SampleHeader = await _context.ThirdPartySampleHeaders
             .Include(i => i.EnumerationArea.RegistrationPlanDistrict.District)
             .FirstOrDefaultAsync(i => i.Id == vm.Id);

            var variablevariance = await _context.VariabilityCheckHeaders
                .Where(x => x.SampleHeaderId == vm.Id)
                .FirstOrDefaultAsync();

            var parameterList = new
            {
                UserId = User.GetUserId(),
                HeaderId = variablevariance.Id,
                VariableId = vm.VariableId
            };

            var response = await _genericService.QueryAsync<HouseholdsVariabilityCheckDetailsView>("GetHouseholdVariabilityCheckDetails", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {

                vm.HouseholdsVariabilityCheckDetails = response.Data.ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retreving households variability \n" + response.Msg;
                TempData["KEY"] = "Error";
            }

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> HouseholdVariabilityDetails(VariabilityCheckViewModel vm)
        {
            var pageSize = vm.PageSize ?? 100;

            ViewBag.PageSize = this.GetPager(pageSize);

            var page = vm.Page ?? 1;

            vm.SampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea.RegistrationPlanDistrict)
                .FirstOrDefaultAsync(i => i.Id == vm.Id);

            var variablevariance = await _context.VariabilityCheckHeaders
                 .Where(x => x.SampleHeaderId == vm.Id)
                 .FirstOrDefaultAsync();

            var parameterList = new
            {
                UserId = User.GetUserId(),
                HeaderId = variablevariance.Id,
                VariableId = vm.VariableId
            };

            var response = await _genericService.QueryAsync<HouseholdsVariabilityCheckDetailsView>("GetHouseholdVariabilityCheckDetails", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {

                vm.HouseholdsVariabilityCheckDetails = response.Data
                      .ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retreving households variability \n" + response.Msg;
                TempData["KEY"] = "Error";
            }

            return View(vm);
        }


        public async Task<IActionResult> HouseholdVariabilitySummary(VariabilityCheckViewModel vm)
        {
            var pageSize = vm.PageSize ?? 100;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(pageSize);

            vm.SampleHeader = await _context.ThirdPartySampleHeaders.Include(i => i.EnumerationArea.RegistrationPlanDistrict).FirstOrDefaultAsync(i => i.Id == vm.Id);

            vm.EnumerationAreaVariabilitySummaryView = await _context.EnumerationAreaVariabilitySummaryView
                .Where(i => i.HeaderId == vm.Id).FirstOrDefaultAsync();

            vm.HouseholdVariabilityCheckSummary = await _context.HouseholdsVariabilitySummaryView
                .Where(i => i.HeaderId == vm.Id).ToListAsync();

            return View(vm);
        }

        public async Task<IActionResult> ActionVariability(VariabilityCheckViewModel vm)
        {
            var pageSize = vm.PageSize ?? 100;

            var page = vm.Page ?? 1;

            vm.VariabilityCheckDistrictSummaryResult = await _context.VariabilityCheckDistrictSummary
                .Where(x => x.HeaderId == vm.Id)
                .FirstOrDefaultAsync();

            ViewData["ActionStatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityStatus" && (x.Code == "Retain" || x.Code == "ReEnumerate")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(vm);
        }

        [Permission(name: "VARIABILITY CHECKS:VIEW")]
        public async Task<IActionResult> GeneratedVariabilityChecks(VariabilityCheckViewModel vm)
        {
            var pageSize = vm.PageSize ?? 100;

            var page = vm.Page ?? 1;

            vm.VariabilityChecks = await _context.VariabilityChecksLocationsView.ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            return View(vm);
        }



        public async Task<IActionResult> Approve(VariabilityCheckViewModel vm)
        {
            vm.VariabilityLocation = await _context.VariabilityCheckSampleLocationsView
                .Where(x => x.Id == vm.Id)
                .FirstOrDefaultAsync();


            ViewData["ApprovalStatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(x => x.ParentCode == "VariabilityStatus" && (x.Code == "Approved" || x.Code == "Rejected")).Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(vm);
        }

        public async Task<IActionResult> ApproveConfirmed(VariabilityCheckViewModel vm)
        {
            vm.VariabilityLocation = await _context.VariabilityCheckSampleLocationsView
                .Where(x => x.Id == vm.Id)
                .FirstOrDefaultAsync();

            //check if its null
            if (vm.VariabilityLocation == null)
            {
                return NotFound();
            }

            var parameterList = new
            {
                DistrictId = vm.VariabilityLocation.DistrictId,
                SampleHeaderId = vm.VariabilityLocation.Id,
                StatusId = vm.ApprovalStatusId,
                Comments = vm.Comments,
                CreatedById = User.GetUserId()

            };
            var response = await _genericService.QueryAsync<ProcFeedBackResponse>("ApproveVaribilityCheck", parameterList, commandTimeout: 0);
            if (response.Code == 200)
            {
                TempData["Message"] = "The variability check has been successfully approved for the selected district";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["Error"] = "The variability check could not be approved successfully -" + response.Msg;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
