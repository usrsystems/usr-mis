using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Controllers
{
     [Route("ThirdPartyPerformanceExport")]
    public class ThirdPartyExportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public ThirdPartyExportsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [HttpPost]
        [Route("/ThirdPartyPerformanceExport/households-registrations")]
        public async Task<IActionResult> Index([FromBody] ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel> vm)
        {
            try
            {
                if (vm.Model != null)
                {
                    vm.Model.TypeId = vm.Model.TypeId ?? "Community";

                    var parameterList = new
                    {
                        GroupType = vm.Model.TypeId,
                        RegistrationCentreId = vm.Model.RegistrationCentreId,
                        StateId = vm.Model.StateId,
                        DistrictId = vm.Model.DistrictId,
                        RegionId = vm.Model.RegionId,
                        CommunityId = vm.Model.CommunityId,
                        StartDate = vm.Model.StartDate,
                        EndDate = vm.Model.EndDate
                    };
                    if (vm.Model.TypeId != null && vm.Model.TypeId.Equals("State"))
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByState>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByStatesList = response.Data.ToList();
                        }
                    }
                    else if (vm.Model.TypeId != null && vm.Model.TypeId.Equals("Region"))
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByRegion>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByRegionsList = response.Data.ToList();
                        }
                    }
                    else if (vm.Model.TypeId != null && vm.Model.TypeId.Equals("District"))
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByDistrict>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByDistrictsList = response.Data.ToList();
                        }
                    }
                    else
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByCommunity>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByCommunitysList = response.Data.ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }


        [HttpPost]
        [Route("/ThirdPartyPerformanceExport/performance-tracking")]
        public async Task<IActionResult> ProductivityReport([FromBody] ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel> vm)
        {

            try
            {
                if (vm.Model.RegistrationPeriodId != null)
                {
                    var parameterList = new
                    {
                        TypeId = vm.Model.ReportTypeId,
                        CentreId = vm.Model.RegistrationCentreId,
                        RegistrationPeriodId = vm.Model.RegistrationPeriodId,
                        StateId = vm.Model.StateId,
                        DistrictId = vm.Model.DistrictId,
                        RegionId = vm.Model.RegionId,
                        CommunityId = vm.Model.CommunityId,
                        StartDate = vm.Model.StartDate,
                        EndDate = vm.Model.EndDate

                    };

                    if (vm.Model.ReportGroupTypeId == 2)
                    {
                        if (vm.Model.ReportTypeId == 1)
                        {
                            var response = await _genericService.QueryAsync<DetailSupervisorPerformanceViewModel>("GetThirdPartyHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                vm.Model.DetailSupervisorPerformanceStartsList = response.Data.ToList();
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<SummarySupervisorPerformanceViewModel>("GetThirdPartyHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                vm.Model.SupervisorPerformanceStartsList = response.Data.ToList();
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }

                    }
                    else
                    {
                        if (vm.Model.ReportTypeId == 2)
                        {
                            var response = await _genericService.QueryAsync<SummaryEnumeratorPerformanceViewModel>("GetThirdPartyHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                vm.Model.EnumeratorPerformanceStartsList = response.Data.ToList();
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<DetailEnumeratorPerformanceViewModel>("GetThirdPartyHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                vm.Model.DetailEnumeratorPerformanceStartsList = response.Data.ToList();
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }




        [HttpPost]
        [Route("/ThirdPartyPerformanceExport/enumerators-households")]
        public async Task<IActionResult> EnumeratorsHouseholdsReport([FromBody] ReportGenerateViewModel<ThirdPartyHouseholdsListViewModel> vm)
        {

            try
            {
                Expression<Func<ThirdPartyHousehold, bool>> filter = x => true;

                var accessLevel = User.GetAccessLevelId();
                if (accessLevel.Equals("S"))
                {
                    vm.Model.StateId = User.GetStateId();
                }
                if (accessLevel.Equals("R"))
                {
                    vm.Model.RegionId = User.GetUserRegionId();
                    vm.Model.StateId = await _context.Regions.Where(r => r.Id == vm.Model.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.Model.DistrictId = User.GetDistrictId();
                    vm.Model.RegionId = await _context.Districts.Where(r => r.Id == vm.Model.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.Model.StateId = await _context.Regions.Where(r => r.Id == vm.Model.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }

                if (vm.Model.StartDate != null)
                {

                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.Model.StartDate);
                }
                if (vm.Model.EndDate != null)
                {
                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.Model.EndDate);
                }

                var userStateId = User.GetStateId();

                if (vm.Model.StateId != null)
                {
                    filter = filter.And(i => i.District.Region.StateId == vm.Model.StateId);
                }

                if (vm.Model.RegionId != null)
                {
                    filter = filter.And(i => i.District.RegionId == vm.Model.RegionId);
                }

                if (vm.Model.DistrictId != null)
                {
                    filter = filter.And(i => i.DistrictId == vm.Model.DistrictId);
                }

                if (vm.Model.SupervisorId != null)
                {
                    filter = filter.And(i => i.Enumerator.SupervisorId == vm.Model.SupervisorId);
                }
                if (vm.Model.PhoneNumber != null)
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.Model.PhoneNumber));
                }

                if (!string.IsNullOrEmpty(vm.Model.Name))
                {
                    var names = vm.Model.Name.ToLower().Split(' ');
                    foreach (var name in names)
                    {
                        filter = filter.And(h => h.FirstName.ToLower().Contains(name)
                       || h.LastName.ToLower().Contains(name)
                       || h.OtherNames.ToLower().Contains(name)
                      );
                    }
                }

                vm.Model.HouseholdsList = await _context.ThirdPartyHouseholds
                    .Include(r => r.CreatedBy)
                    .Include(r => r.ModifiedBy)
                    .Include(r => r.IdentityType)
                    .Include(r => r.IsApplicantHead)
                    .Include(r => r.District.Region.State)
                    .Include(r => r.ThirdPartySampleDetail)
                    .ThenInclude(r => r.Household)
                    .Where(r => r.EnumeratorId == vm.Model.EnumeratorId)
                    .Where(filter)
                    .OrderByDescending(i => i.Id)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }

        [HttpPost]
        [Route("/ThirdPartyPerformanceExport/supervisors-households")]
        public async Task<IActionResult> SupervisorsHouseholdsReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            Expression<Func<Household, bool>> filter = x => true;

            try
            {
                var accessLevel = User.GetAccessLevelId();
                if (accessLevel.Equals("S"))
                {
                    vm.Model.StateId = User.GetStateId();
                }
                if (accessLevel.Equals("R"))
                {
                    vm.Model.RegionId = User.GetUserRegionId();
                    vm.Model.StateId = await _context.Regions.Where(r => r.Id == vm.Model.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.Model.DistrictId = User.GetDistrictId();
                    vm.Model.RegionId = await _context.Districts.Where(r => r.Id == vm.Model.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.Model.StateId = await _context.Regions.Where(r => r.Id == vm.Model.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }

                if (vm.Model.StartDate != null)
                {

                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.Model.StartDate);
                }
                if (vm.Model.EndDate != null)
                {
                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.Model.EndDate);
                }

                var userStateId = User.GetStateId();

                if (vm.Model.StateId != null)
                {
                    filter = filter.And(i => i.District.Region.StateId == vm.Model.StateId);
                }

                if (vm.Model.RegionId != null)
                {
                    filter = filter.And(i => i.District.RegionId == vm.Model.RegionId);
                }

                if (vm.Model.DistrictId != null)
                {
                    filter = filter.And(i => i.DistrictId == vm.Model.DistrictId);
                }
                if (vm.Model.SupervisorId != null)
                {
                    filter = filter.And(i => i.Enumerator.SupervisorId == vm.Model.SupervisorId);
                }
                if (vm.Model.Srn != null)
                {
                    filter = filter.And(i => i.Srn.Contains(vm.Model.Srn));
                }

                if (vm.Model.PhoneNumber != null)
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.Model.PhoneNumber));
                }

                if (!string.IsNullOrEmpty(vm.Model.Name))
                {
                    var names = vm.Model.Name.ToLower().Split(' ');
                    foreach (var name in names)
                    {
                        filter = filter.And(h => h.FirstName.ToLower().Contains(name)
                       || h.LastName.ToLower().Contains(name)
                       || h.OtherNames.ToLower().Contains(name)
                      );
                    }
                }

                vm.Model.HouseholdsList = await _context.Households
                    .Include(r => r.CreatedBy)
                    .Include(r => r.ModifiedBy)
                    .Include(r => r.IdentityType)
                    .Include(r => r.IsApplicantHead)
                    .Include(r => r.District.Region.State)
                    .Where(r => r.SupervisorId == vm.Model.SupervisorId)
                    .Where(filter)
                    .OrderByDescending(i => i.Id)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }
    }
}
