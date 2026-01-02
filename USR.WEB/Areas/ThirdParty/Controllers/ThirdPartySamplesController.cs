using DocumentFormat.OpenXml.Office2010.Excel;
using MimeKit;
using System.Linq;
using USR.Business.Models;
using USR.ViewModels.ApiModels;
using USR.ViewModels.ThirdParty;
using USR.ViewModels.VariabilityCheck;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Area("ThirdParty")]
    [Authorize]
    [Permission("QUALITY ASSURANCE SAMPLES")]
    public class ThirdPartySamplesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly EnumeratorService _enumeratorService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        public ThirdPartySamplesController(ApplicationDbContext context, GenericService genericService, EnumeratorService enumeratorService,
            IMapper mapper, IRazorViewRenderer viewRender, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _mapper = mapper;
            _viewRender = viewRender;
            _config = configuration;
        }


        public async Task<IActionResult> Index(ThirdPartyViewModel vm)
        {
            Expression<Func<QADistrictGeneratedSamples, bool>> filter = x => true;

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
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.StateId == vm.StateId);
            }
            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }

            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            }

            var partnerId = User.GetPartnerId();
            if (partnerId != null)
            {
                vm.PartnerId = partnerId;
                filter = filter.And(i => i.PartnerId == partnerId);
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;


            var parameterList = new
            {
                UserId = User.GetUserId(),
                PartnerId = vm.PartnerId,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId
            };

            var response = await _genericService.QueryAsync<QADistrictGeneratedSamples>("GetDistrictGeneratedHouseholdsSamples", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                vm.DistrictGeneratedSamples = response.Data
               .ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving generated third party samples \n" + response.Msg;
                TempData["KEY"] = "Error";
            }


            var statisticsparameterList = new
            {
                UserId = User.GetUserId(),
                PartnerId = vm.PartnerId,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId
            };

            var statresponse = await _genericService.QueryFirstOrDefaultAsync<QASampleStatistics>("GetGeneratedHouseholdsSamplesStatistics", statisticsparameterList, 0).ConfigureAwait(false);
            if (statresponse.Code == 200)
            {
                vm.QASampleStatistic = statresponse.Data;
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving generated third party samples \n" + statresponse.Msg;
                TempData["KEY"] = "Error";
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreasView.Select(i => new { i.EnumerationAreaId, i.Name }).ToListAsync(), "EnumerationAreaId", "Name", vm.EnumerationAreaId);
            return View(vm);
        }



        public async Task<IActionResult> EnumerationAreas(ThirdPartyViewModel vm)
        {
            Expression<Func<QASamplesView, bool>> filter = x => true;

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

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            else
            {
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictId = User.GetDistrictId();

                    vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();

                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
            }

            if (vm.EnumerationAreaId != null)
            {
                filter = filter.And(i => i.EnumerationAreaId == vm.EnumerationAreaId);
            }

            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            }

            var partnerId = User.GetPartnerId();

            if (partnerId != null)
            {
                vm.PartnerId = partnerId;
                filter = filter.And(i => i.PartnerId == partnerId);
            }

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            var easamplesparameterList = new
            {
                UserId = User.GetUserId(),
                PartnerId = vm.PartnerId,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId,
                SampleHeaderId = vm.SampleHeaderId
            };

            var eastatresponse = await _genericService.QueryAsync<QASamplesView>("GetGeneratedEnumerationAreaHouseholdsSamples", easamplesparameterList, 0).ConfigureAwait(false);
            if (eastatresponse.Code == 200)
            {
                vm.ThirdPartySampleHeaders = eastatresponse.Data.ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving enumeration area generated third party samples \n" + eastatresponse.Msg;
                TempData["KEY"] = "Error";
            }


            var statisticsparameterList = new
            {
                UserId = User.GetUserId(),
                PartnerId = vm.PartnerId,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId
            };

            var statresponse = await _genericService.QueryFirstOrDefaultAsync<QASampleStatistics>("GetGeneratedHouseholdsSamplesStatistics", statisticsparameterList, 0).ConfigureAwait(false);
            if (statresponse.Code == 200)
            {
                vm.QASampleStatistic = statresponse.Data;
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving generated third party samples \n" + statresponse.Msg;
                TempData["KEY"] = "Error";
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreasView.Where(x => x.DistrictId == vm.DistrictId).Select(i => new { i.EnumerationAreaId, i.Name }).ToListAsync(), "EnumerationAreaId", "Name", vm.EnumerationAreaId);

            return View(vm);
        }


        [HttpGet]
        public async Task<IActionResult> RunVariabilityCheck(int id,VariabilityCheckViewModel vm)
        {

            vm.ThirdPartySampleHeaders = await _context.ThirdPartySampleHeaders
                .Include(x => x.EnumerationArea.RegistrationPlanDistrict.District.Region.State)
                .Where(x => x.Id == vm.Id)
                .FirstOrDefaultAsync();

            //check if its null
            if (vm.VariabilityCheckHeader == null)
            {
                return NotFound();
            }

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> RunVariabilityCheckConfirmed(VariabilityCheckViewModel vm)
        {
            vm.ThirdPartySampleHeaders = await _context.ThirdPartySampleHeaders
              .Include(x => x.EnumerationArea.RegistrationPlanDistrict.District.Region.State)
              .Where(x => x.Id == vm.Id)
              .FirstOrDefaultAsync();

            //check if its null
            if (vm.ThirdPartySampleHeaders == null)
            {
                return NotFound();
            }

            var parameterList = new
            {
                SampleHeaderId = vm.VariabilityCheckHeader.SampleHeaderId,
                CreatedById = User.GetUserId()

            };
            var response = await _genericService.QueryAsync<ProcFeedBackResponse>("RunThirdPartyVariabilityCheck", parameterList, commandTimeout: 0);
            if (response.Code == 200)
            {
                TempData["Message"] = "The variability check has been successfully generated and computed for the selected Enumeration Area";

                return RedirectToAction(nameof(EnumerationAreas), vm);
            }
            else
            {
                TempData["Error"] = "The variability check could not be generated successfully -" + response.Msg;
                return RedirectToAction(nameof(EnumerationAreas), vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create(ThirdPartyViewModel vm)
        {

            var percentage = await _context.SystemSettings.Where(x => x.key == "RANDOMSAMPLEPERCENTILE").FirstOrDefaultAsync();
            vm.Percentage = Convert.ToDecimal(percentage.Value);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName");
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int? id, ThirdPartyViewModel vm)
        {
            var currentUser = User.GetUserId(); ;
            var partner = await _context.Partners.Where(p => p.Id == vm.PartnerId).FirstOrDefaultAsync();
            if (partner == null)
            {
                TempData["Info"] = "Please select a partner to assign the samples";
                return RedirectToAction(nameof(Create));
            }


            var parameterList = new
            {
                UserId = User.GetUserId(),
                Percantage = vm.Percentage,
                Description = vm.Description,
                PartnerId = vm.PartnerId,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId,
                CommunityId = vm.CommunityId
            };

            var response = await _genericService.QuerySingleOrDefaultAsync<int>("AddEditThirdPartySample", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                TempData["MESSAGE"] = "Third Party Sample Created Successfully";
                TempData["KEY"] = "Success";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["Error"] = "There was an issue creating third party sample request \n" + response.Msg;
                TempData["KEY"] = "Error";
            }


            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            return View();
        }


        public async Task<IActionResult> Details(int id, ThirdPartyViewModel vm)
        {
            if (id == null || vm == null)
            {
                return NotFound();
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.ThirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(x => x.Partner)
                .Include(x => x.EnumerationArea)
                .Include(x => x.CreatedBy)
                .Include(x => x.ModifiedBy)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.Id == id);

            return View(vm);
        }


        [HttpGet]
        public async Task<IActionResult> Approve(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.ThirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(x => x.Partner)
                .Include(x => x.Status)
                .Include(x => x.ApprovedBy)
                .Include(x => x.CreatedBy)
                .Include(x => x.ModifiedBy)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.Id == id);

            vm.ThirdPartySampleLocations = await _context.ThirdPartySampleLocations
                .Include(x => x.Community)
                .ThenInclude(x => x.District)
                .ThenInclude(x => x.Region)
                .ThenInclude(x => x.State)
                .Include(x => x.District.Region.State)
                .Include(x => x.Header)
                .OrderByDescending(i => i.Id)
                .Where(i => i.HeaderId == id)
                .ToPagedListAsync(page, pageSize);


            if (vm == null)
            {
                return NotFound();
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ThirdPartySampleStatus").Where(c => c.Code == "Approved" || c.Code == "Rejected").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> ApproveConfirmed(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var sample = await _context.ThirdPartySampleHeaders
                .FirstOrDefaultAsync(i => i.Id == id);
            if (sample != null)
            {

                var approvedstatus = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "ThirdPartySampleStatus" && i.Code == "Approved")
                    .FirstOrDefaultAsync();

                sample.ApprovedById = User.GetUserId();
                sample.ApprovedOn = DateTime.Now;
                sample.ApprovalComments = vm.ApprovalComments;
                sample.StatusId = approvedstatus.Id;
                _context.Update(sample);
                await _context.SaveChangesAsync();

                TempData["MESSAGE"] = "Third Party Sample Approved Successfully";
                TempData["KEY"] = "Success";

                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["Error"] = "There was an issue approving third party sample request \n";
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> AddThirdPartySample(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            vm.GeneratedSampleGeoLocation = await _context.GeneratedThirdPartySamplesView
                .OrderByDescending(i => i.HeaderId)
                .FirstOrDefaultAsync(i => i.DistrictId == id);
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> AddThirdPartySampleConfirmed(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sample = await _context.ThirdPartySampleLocations
                .Include(x => x.Header)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (sample != null)
            {

                var parameterList = new
                {
                    Id = sample.HeaderId,
                    LocationId = id,
                    NoOfHouseholds = vm.NoOfHouseholds,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateThirdPartySamplePerLocation", parameterList, 0).ConfigureAwait(false);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Third Party Sample Households Generated Successfully";
                    TempData["KEY"] = "Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "There was an issue generating third party sample households \n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                TempData["Error"] = "There was an issue approving third party sample households. The sample request does not exist \n";
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(Index));
            }
        }


        public async Task<IActionResult> GenerateSample(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            vm.ThirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(x => x.Partner)
                .Include(x => x.Status)
                .Include(x => x.ApprovedBy)
                .Include(x => x.CreatedBy)
                .Include(x => x.ModifiedBy)
                .OrderByDescending(i => i.Id)
                .FirstOrDefaultAsync(i => i.Id == id);
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> GenerateSampleConfirmed(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sample = await _context.ThirdPartySampleHeaders
                .FirstOrDefaultAsync(i => i.Id == id);
            if (sample != null)
            {

                var parameterList = new
                {
                    Id = id,
                    UserId = User.GetUserId()
                };

                var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateThirdPartyRandomSample", parameterList, 0).ConfigureAwait(false);
                if (response.Code == 200)
                {
                    TempData["MESSAGE"] = "Third Party Sample Households Generated Successfully";
                    TempData["KEY"] = "Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "There was an issue generating third party sample households \n" + response.Msg;
                    TempData["KEY"] = "Error";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                TempData["Error"] = "There was an issue approving third party sample households. The sample request does not exist \n";
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(Index));
            }
        }



        public async Task<IActionResult> GeneratedSampleHouseholds(int id, ThirdPartyViewModel vm)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (thirdPartySampleHeader == null)
                return NotFound();
            vm.ThirdPartySampleHeader = thirdPartySampleHeader;
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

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
            if (vm.CommunityId != null && vm.CommunityId > 0)
            {
                filter = filter.And(i => i.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null && vm.RegionId > 0)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.ThirdPartySampleHouseholds = await _context.ThirdPartySampleDetailHouseholdsView
                .OrderByDescending(i => i.HouseholdId)
                .Where(i => i.HeaderId == id)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewData["CommunityId"] = new SelectList(await _context.EnumerationAreaCommunities
                .Include(i => i.ClusterCommunity.Community)
                .Where(i => i.EnumerationAreaId == thirdPartySampleHeader.EnumerationAreaId)
                .Select(i => new { i.ClusterCommunity.Community.Id, i.ClusterCommunity.Community.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
            return View(vm);
        }

        public async Task<IActionResult> SampleGeoLocations(int id, ThirdPartyViewModel vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.GeneratedSampleGeoLocations = await _context.GeneratedThirdPartySamplesView
                  .OrderByDescending(i => i.HeaderId)
                  .Where(i => i.HeaderId == id)
                  .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ThirdPartySampleStatus").Where(c => c.Code == "Approved" || c.Code == "Rejected").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        [Permission("GENERATED SAMPLES:VIEW")]
        public async Task<IActionResult> ThirdPartyGeneratedSamples(ThirdPartyViewModel vm)
        {
            var userId = User.GetUserId();

            var partneruser = await _context.PartnerUsers.
                Include(x => x.Partner.PartnerType).Where(p => p.UserId == userId).FirstOrDefaultAsync();

            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view generated samples";
                return RedirectToAction(nameof(Index));
            }
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.GeneratedSampleGeoLocations = await _context.GeneratedThirdPartySamplesView
                .Where(i => i.PartnerId == partneruser.PartnerId)
                .ToPagedListAsync(page, pageSize);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ThirdPartySampleStatus").Where(c => c.Code == "Approved" || c.Code == "Rejected").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }


        [Permission("GENERATED SAMPLES:VIEW")]
        public async Task<IActionResult> ThirdPartyHouseholdsSamples(int id, ThirdPartyViewModel vm)
        {

            var user = User.GetUserId();

            var partneruser = await _context.PartnerUsers.
                Include(x => x.Partner.PartnerType).Where(p => p.UserId == user).FirstOrDefaultAsync();

            if (partneruser == null)
            {
                TempData["Info"] = "Only Third Party partners can view generated sample households";
                return RedirectToAction(nameof(Index));
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            Expression<Func<ThirdPartySampleDetailHouseholdsView, bool>> filter = x => true;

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
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            return View(vm);
        }


        [HttpGet]
        public async Task<IActionResult> UnAssignHouseholds(int id, int EnumerationTeamMemberId)
        {

            var vm = new ThirdPartyViewModel();
            vm.Id = id;
            vm.EnumerationTeamMemberId = EnumerationTeamMemberId;

            vm.ThirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.Id == id);


            vm.EnumerationTeamMember = await _context.EnumerationTeamMembers
                .Include(i => i.Enumerator)
                .Where(i => i.Status.Code != "Removed")
                .FirstOrDefaultAsync(i => i.Id == EnumerationTeamMemberId);

            if (vm.EnumerationTeamMember == null || vm.ThirdPartySampleHeader == null)
                return NotFound();


            var pageSize = vm.PageSize ?? 100;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.ThirdPartySampleDetails = await _context.ThirdPartySampleDetails
            .Include(i => i.Status)
            .Include(i => i.Household.Community)
            .Where(i => i.HeaderId == id && i.EnumerationTeamMemberId == EnumerationTeamMemberId && i.RegisteredById == null)
            .ToPagedListAsync(page, pageSize);

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmedUnAssignHouseholds(ThirdPartyViewModel vm)
        {
            vm.ThirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                 .Include(i => i.EnumerationArea)
                 .FirstOrDefaultAsync(i => i.Id == vm.Id);

            vm.EnumerationTeamMember = await _context.EnumerationTeamMembers
              .Include(i => i.Enumerator)
              .Where(i => i.Status.Code != "Removed")
              .FirstOrDefaultAsync(i => i.Id == vm.EnumerationTeamMemberId);

            if (vm.ThirdPartySampleHeader == null || vm.EnumerationTeamMember == null)
                return NotFound();

            vm.SelectedRecordIds = await _context.ThirdPartySampleDetails
            .Where(i => i.HeaderId == vm.Id && i.EnumerationTeamMemberId == vm.EnumerationTeamMemberId && i.RegisteredById == null)
            .Where(i => vm.SelectedRecordIds.Contains(i.Id))
            .Select(i => i.Id).ToListAsync();


            if (!vm.SelectedRecordIds.Any())
                ModelState.AddModelError("SelectedRecordIds", "Please select at least one qualifying household to un-assign.");

            try
            {
                if (ModelState.IsValid)
                {

                    string selectedJson = JsonConvert.SerializeObject(vm.SelectedRecordIds ?? new List<int>());

                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        EnumeratorId = vm.EnumerationTeamMember.EnumeratorId,
                        SelectedRecordIds = selectedJson,
                        Id = vm.Id
                    };

                    var response = await _genericService.QuerySingleOrDefaultAsync<int>("UnAssignThirdPartyEnumeratorHouseholds", parameterList, 0).ConfigureAwait(false);
                    if (response.Code == 200)
                    {

                        TempData["Success"] = $"{vm.SelectedRecordIds.Count} Third Party Sample Household(s) unassigned successfully. Please proceed to assign the household(s) to another Enumerator";

                        return RedirectToAction(nameof(UnAssignHouseholds), new { id = vm.Id, EnumerationTeamMemberId = vm.EnumerationTeamMemberId });
                    }
                    else
                    {
                        TempData["Error"] = "There was an issue unassigning enumerator households  \n" + response.Msg;
                        TempData["KEY"] = "Error";
                        return RedirectToAction(nameof(UnAssignHouseholds), new { id = vm.Id, EnumerationTeamMemberId = vm.EnumerationTeamMemberId });
                    }
                }

                return RedirectToAction(nameof(UnAssignHouseholds), new { id = vm.Id, EnumerationTeamMemberId = vm.EnumerationTeamMemberId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "There was an issue unassigning enumerator households  \n" + ex.Message;
                TempData["KEY"] = "Error";
                return RedirectToAction(nameof(UnAssignHouseholds), new { id = vm.EnumerationTeamMemberId, EnumerationTeamMemberId = vm.EnumerationTeamMemberId });
            }
        }

        [HttpGet]
        public async Task<IActionResult> AssignHouseholds(int id, int EnumerationTeamMemberId)
        {

            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.Id == id);

            var enumerationTeamMember = await _context.EnumerationTeamMembers
                .Include(i => i.Enumerator)
                .Where(i => i.Status.Code != "Removed")
                .FirstOrDefaultAsync(i => i.Id == EnumerationTeamMemberId);

            if (thirdPartySampleHeader == null || enumerationTeamMember == null)
            {
                TempData["Error"] = "Third Party Sample Household(s) could nto be found. Please proceed to a generate samples";

                return View();
            }
            var vm = new ThirdPartyViewModel
            {
                ThirdPartySampleHeader = thirdPartySampleHeader,
                EnumerationTeamMember = enumerationTeamMember,
                Id = id,
                EnumerationTeamMemberId = EnumerationTeamMemberId
            };

            var pageSize = vm.PageSize ?? 100;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.ThirdPartySampleDetails = await _context.ThirdPartySampleDetails
                .Include(x => x.Status)
                .Include(i => i.Household.Community)
                .Where(i => i.HeaderId == id && i.Status.Code == "Generated"
                && i.Household.EnumeratorId != enumerationTeamMember.EnumeratorId
                && i.EnumerationTeamMemberId == null
                && i.RegisteredById == null)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmedAssignHouseholds(ThirdPartyViewModel vm)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.Id == vm.Id);

            var enumerationTeamMember = await _context.EnumerationTeamMembers
                .Include(i => i.Enumerator)
                .Where(i => i.Status.Code != "Removed")
                .FirstOrDefaultAsync(i => i.Id == vm.EnumerationTeamMemberId);

            if (thirdPartySampleHeader == null || enumerationTeamMember == null)
                return NotFound();


            vm.ThirdPartySampleHeader = thirdPartySampleHeader;
            vm.EnumerationTeamMember = enumerationTeamMember;


            var pageSize = vm.PageSize ?? 100;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);


            vm.SelectedRecordIds = await _context.ThirdPartySampleDetails
                .Include(x => x.Status)
                .Where(i => i.Household.EnumeratorId != enumerationTeamMember.EnumeratorId && i.Status.Code == "Generated")
                .Where(i => i.HeaderId == vm.Id && i.EnumerationTeamMemberId == null && i.RegisteredById == null)
                .Where(i => vm.SelectedRecordIds.Contains(i.Id))
                .Select(i => i.Id).ToListAsync();


            string selectedJson = JsonConvert.SerializeObject(vm.SelectedRecordIds ?? new List<int>());

            var parameterList = new
            {
                HeaderId = vm.Id,
                TeamMemberId = vm.EnumerationTeamMemberId,
                UserId = User.GetUserId(),
                selectedRecordIds = selectedJson
            };

            var response = await _genericService.QueryAsync<int>("AssignThirdPartyEnumeratorHouseholds", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                TempData["Success"] = $"{vm.SelectedRecordIds.Count} Third Party Sample Household(s) assigned successfully. Please proceed to assign the household(s) to another Enumerator";
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving declined registrations \n" + response.Msg;
                TempData["KEY"] = "Error";
            }


            vm.ThirdPartySampleDetails = await _context.ThirdPartySampleDetails
                .Include(i => i.Household.Community)
                .Where(i => i.Household.EnumeratorId != enumerationTeamMember.EnumeratorId)
                .Where(i => i.HeaderId == vm.Id
                && i.EnumerationTeamMemberId == null
                && i.RegisteredById == null)
                .ToPagedListAsync(page, pageSize);

            return RedirectToAction(nameof(AssignHouseholds), new { id = vm.Id, EnumerationTeamMemberId = vm.EnumerationTeamMemberId });
        }

        public async Task<IActionResult> AssignedEnumeratorHouseholds(int id, AssignedThirdPartyEnumeratorHouseholdsVm vm)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (thirdPartySampleHeader == null)
            {
                TempData["Error"] = "Third Party Sample Household(s) could nto be found. Please proceed to a generate samples";

                return View();
            }

            var pageSize = vm.PageSize ?? 100;
            var page = vm.Page ?? 1;
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            vm.ThirdPartySampleHeader = thirdPartySampleHeader;

            Expression<Func<ThirdPartyHeaderEnumeratorHouseholdSummaryView, bool>> filter = e => e.HeaderId == id;
            if (!string.IsNullOrWhiteSpace(vm.EnumeratorName))
                filter = filter.And(e => e.FirstName.Contains(vm.EnumeratorName) || e.MiddleName.Contains(vm.EnumeratorName) || e.LastName.Contains(vm.EnumeratorName));

            if (vm.TeamId != null && vm.TeamId > 0)
                filter = filter.And(e => e.TeamId == vm.TeamId);

            vm.EnumeratorHouseholdCounts = await _context.ThirdPartyHeaderEnumeratorHouseholdSummaryView
                .Where(filter)
                .ToPagedListAsync(page, pageSize);

            ViewData["TeamId"] = new SelectList(await _context.EnumerationTeams
                .Where(i => i.EnumerationTeamAreas.Any(eta => eta.Status.Code == "Assigned" && eta.EnumerationAreaId == thirdPartySampleHeader.EnumerationAreaId))
                .Select(i => new { i.Id, i.TeamName }).ToListAsync(), "Id", "TeamName", vm.TeamId);
            return View(vm);
        }

        public async Task<IActionResult> CloseQAOnEnumerationArea(int id)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea.RegistrationPlanDistrict.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (thirdPartySampleHeader == null)
                return NotFound();
            if (thirdPartySampleHeader.Status.Code == "Closed")
            {
                TempData["Error"] = "QA is already closed for this sample.";
                return RedirectToAction(nameof(Index));
            }
            var numberOfSampledHouseholds = await _context.ThirdPartySampleDetails
                .Where(i => i.HeaderId == id)
                .CountAsync();
            var numberOfCollectedHouseholds = await _context.ThirdPartyHouseholds
                .Where(i => i.ThirdPartySampleDetail.HeaderId == id)
                .CountAsync();
            return View(new CloseQAOnEnumerationAreaVm
            {
                ThirdPartySampleHeader = thirdPartySampleHeader,
                NoOfSampledHouseholds = numberOfSampledHouseholds,
                NoOfEnumeratedHouseholds = numberOfCollectedHouseholds
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseQAOnEnumerationAreaConfirmed(int id)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea.RegistrationPlanDistrict)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (thirdPartySampleHeader == null)
                return NotFound();
            if (thirdPartySampleHeader.Status.Code == "Closed")
            {
                TempData["Error"] = "QA is already closed for this sample.";
                return RedirectToAction(nameof(Index));
            }
            var varianceThreshold = Convert.ToDecimal(
                await _context.SystemSettings.Where(x => x.key == "HOUSEHOLDS.REGISTRATION.VARIANCE").Select(i => i.Value).FirstOrDefaultAsync()
            );

            var enumerationArea = thirdPartySampleHeader.EnumerationArea;
            // Run variability check
            var parameterList = new
            {
                DistrictId = enumerationArea.RegistrationPlanDistrict.DistrictId,
                SampleHeaderId = thirdPartySampleHeader.Id,
                CreatedById = User.GetUserId()
            };
            var response = await _genericService.QueryAsync<VariabilityCheckHeader>("RunVaribilityCheck", parameterList, commandTimeout: 0);
            if (response.Code != 200)
            {
                TempData["Error"] = "The variability check could not be generated successfully -" + response.Msg;
                return RedirectToAction(nameof(Index));
            }
            // Close Enumeration Area QA
            enumerationArea.QAClosedById = User.GetUserId();
            enumerationArea.QAClosedOn = DateTime.UtcNow;

            // If variability is above threshold, reopen EA
            var variance = response.Data.Select(i => i.Variance).FirstOrDefault();
            var qaPassed = variance <= varianceThreshold;
            if (!qaPassed)
            {
                enumerationArea.StatusId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "EnumerationAreaStatus" && i.Code == "Reopened")
                    .Select(i => i.Id).FirstOrDefaultAsync();
            }

            await _genericService.UpdateAsync(enumerationArea);
            // Set appropriate header status
            var closedStatusId = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ThirdPartySampleStatus" && i.Code == "Closed")
                .Select(i => i.Id).FirstOrDefaultAsync();
            thirdPartySampleHeader.StatusId = closedStatusId;
            await _genericService.UpdateAsync(thirdPartySampleHeader);
            var message = qaPassed ? "QA passed." : "QA failed. Enumeration Area reopened for fresh registration";

            TempData["Message"] = $"QA on this enumeration area is closed successfully. {message}";
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> DeclinedRegistrations(int id, ThirdPartyDeclinedRegistrationsViewModel vm)
        {
            var thirdPartySampleHeader = await _context.ThirdPartySampleHeaders
                .Include(i => i.EnumerationArea)
                .FirstOrDefaultAsync(i => i.EnumerationAreaId == id);

            if (thirdPartySampleHeader == null)
                return NotFound();

            var pageSize = vm.PageSize ?? 50;

            var page = vm.Page ?? 1;


            var parameterList = new
            {
                UserId = User.GetUserId(),
                EnumerationAreaId = id
            };

            var response = await _genericService.QueryAsync<QADeclinedRegistrationsSummary>("GetThirdPartyDeclinedRegistrations", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                vm.DeclinedRegistrations = response.Data.ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving declined registrations \n" + response.Msg;
                TempData["KEY"] = "Error";
            }

            return View(vm);
        }

        [HttpGet]
        [Permission("THIRD PARTY SAMPLES:GENERATE")]
        public async Task<IActionResult> GenerateAdditionalSamples(int id)
        {
            var header = await _context.ThirdPartySampleHeaders.FirstOrDefaultAsync(x => x.Id == id);
            if (header == null)
                return NotFound();
            ViewBag.HeaderId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("THIRD PARTY SAMPLES:GENERATE")]
        public async Task<IActionResult> GenerateAdditionalSamples(int id, string returnUrl)
        {
            // Get additional sample percentage from SystemSettings
            var setting = await _context.SystemSettings.FirstOrDefaultAsync(x => x.key == "QA.ADDITIONAL.SAMPLE.PERCENTAGE");
            decimal percentage = 0;
            if (setting != null && decimal.TryParse(setting.Value, out var val))
                percentage = val;
            else
                percentage = 2; // fallback default

            var parameterList = new
            {
                Id = id,
                UserId = User.GetUserId(),
                Percentage = percentage
            };
            var response = await _genericService.QuerySingleOrDefaultAsync<int>("GenerateThirdPartyRandomSample", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                TempData["Success"] = "Additional sample households generated successfully.";
            }
            else
            {
                TempData["Error"] = "There was an issue generating additional sample households. " + response.Msg;
            }
            if (string.IsNullOrEmpty(returnUrl))
                returnUrl = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Permission("THIRD PARTY SAMPLES:GENERATE")]
        public async Task<IActionResult> AutoAssignHouseholdsToEnumerators(int id)
        {
            // Count unassigned households for this sample header
            int unassignedCount = await _context.ThirdPartySampleDetails
                .Where(x => x.HeaderId == id && x.EnumerationTeamMemberId == null)
                .CountAsync();
            ViewBag.HeaderId = id;
            ViewBag.UnassignedCount = unassignedCount;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("THIRD PARTY SAMPLES:GENERATE")]
        public async Task<IActionResult> AutoAssignHouseholdsToEnumerators(int id, string returnUrl)
        {
            var parameterList = new
            {
                HeaderId = id,
                UserId = User.GetUserId()
            };
            var response = await _genericService.QuerySingleOrDefaultAsync<int>("AssignThirdPartySampleHouseholds", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {
                TempData["Success"] = "Households auto-assigned to enumerators successfully.";
            }
            else
            {
                TempData["Error"] = "There was an issue auto-assigning households. " + response.Msg;
            }
            if (string.IsNullOrEmpty(returnUrl))
                returnUrl = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index");
        }
    }
}
