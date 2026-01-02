using DocumentFormat.OpenXml.Office2010.Excel;
using System.Runtime.InteropServices;
using USR.ViewModels.IBR;
using USR.ViewModels.Reports;
using USR.ViewModels.TrackingNumbers;

namespace USR.WEB.Controllers
{
    [Route("PerformanceExport")]
    [AllowAnonymous]
    public class PerformanceExportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IQRCodeGenerationService _qrService;
        private readonly GenericService _genericService;
        public PerformanceExportController(ApplicationDbContext context, IQRCodeGenerationService qrService, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
            _qrService = qrService;
        }

        [HttpPost]
        [Route("/PerformanceExport/households-registrations")]
        public async Task<IActionResult> Index([FromBody] ReportGenerateViewModel<RegPerformanceViewModel> vm)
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
                        var response = await _genericService.QueryAsync<HouseholdsByState>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByStatesList = response.Data.ToList();
                        }

                    }
                    else if (vm.Model.TypeId != null && vm.Model.TypeId.Equals("Region"))
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByRegion>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByRegionsList = response.Data.ToList();
                        }
                    }
                    else if (vm.Model.TypeId != null && vm.Model.TypeId.Equals("District"))
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByDistrict>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                        if (response.Code == 200)
                        {
                            vm.Model.HouseholdsByDistrictsList = response.Data.ToList();
                        }
                    }
                    else
                    {
                        var response = await _genericService.QueryAsync<HouseholdsByCommunity>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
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
        [Route("/PerformanceExport/enumerator-household-size")]
        public async Task<IActionResult> EnumeratorHouseholdsSizeSummary([FromBody] ReportGenerateViewModel<EnumeratorStatisticViewViewModel> vm)
        {
            vm.Model.ReportGroupTypeId ??= 2;

            var parameterList = new
            {
                PartnerId = vm.Model.PartnerId
            };

            if (vm.Model.ReportGroupTypeId == 2)
            {
                var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeSummary>("GetEnumeratorHouseholdSizeSummary", parameterList, commandTimeout: 0);
                if (response.Code == 200)
                {
                    vm.Model.EnumeratorHouseholdSizeSummaryList = response.Data.ToList();
                }
                else
                {
                    TempData["Error"] = response.Msg;
                    return View(vm);
                }
            }
            else
            {
                var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeDetail>("GetEnumeratorHouseholdSizeDetails", parameterList, commandTimeout: 0);
                if (response.Code == 200)
                {
                    vm.Model.EnumeratorHouseholdsSizeDetailsList = response.Data.ToList();
                }
                else
                {
                    TempData["Error"] = response.Msg;
                    return View(vm);
                }
            }

            return View(vm);
        }



        [HttpPost]
        [Route("/PerformanceExport/performance-tracking")]
        public async Task<IActionResult> ProductivityReport([FromBody] ReportGenerateViewModel<RegPerformanceViewModel> vm)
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
                        EndDate = vm.Model.EndDate,
                        PartnerId = vm.Model.PartnerId
                    };

                    if (vm.Model.ReportGroupTypeId == 2)
                    {
                        if (vm.Model.ReportTypeId == 1)
                        {
                            ViewBag.Title = "Detailed Supervisor Performance Tracking";

                            var response = await _genericService.QueryAsync<DetailSupervisorPerformanceViewModel>("GetHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                vm.Model.DetailSupervisorPerformanceStatsList = response.Data.ToList();
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<SummarySupervisorPerformanceViewModel>("GetHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                ViewBag.Title = "Summary Supervisor Performance Tracking";
                                vm.Model.SupervisorPerformanceStatsList = response.Data.ToList();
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
                            var response = await _genericService.QueryAsync<SummaryEnumeratorPerformanceViewModel>("GetHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                ViewBag.Title = "Summary Enumerator Performance Tracking";

                                vm.Model.EnumeratorPerformanceStatsList = response.Data.ToList();
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<DetailEnumeratorPerformanceViewModel>("GetHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                ViewBag.Title = "Detailed Enumerator Performance Tracking";
                                vm.Model.DetailEnumeratorPerformanceStatsList = response.Data.ToList();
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
        [Route("/PerformanceExport/EnumeratorsHouseholdsReport")]
        public async Task<IActionResult> EnumeratorsHouseholdsReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {

            try
            {
                Expression<Func<Household, bool>> filter = x => true;

                if (vm.Model.StartDate != null)
                {

                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.Model.StartDate);
                }
                if (vm.Model.EndDate != null)
                {
                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.Model.EndDate);
                }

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
        [Route("/PerformanceExport/supervisors-households")]
        public async Task<IActionResult> SupervisorsHouseholdsReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            Expression<Func<Household, bool>> filter = x => true;
            try
            {
                if (vm.Model.StartDate != null)
                {

                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.Model.StartDate);
                }
                if (vm.Model.EndDate != null)
                {
                    filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.Model.EndDate);
                }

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
                    .OrderByDescending(i => i.Id).ToListAsync();
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/registered-households-report")]
        public async Task<IActionResult> RegisteredHouseholdsReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            Expression<Func<UsrHousehold, bool>> filter = x => true;
            try
            {
                
                if (vm.Model.StartDate != null)
                {

                    filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date >= vm.Model.StartDate);
                }
                if (vm.Model.EndDate != null)
                {
                    filter = filter.And(i => ((DateTime)i.Household.SurveyDate).Date <= vm.Model.EndDate);
                }
                if (vm.Model.StateId != null)
                {
                    filter = filter.And(i => i.Household.District.Region.StateId == vm.Model.StateId);
                }

                if (vm.Model.RegionId != null)
                {
                    filter = filter.And(i => i.Household.District.RegionId == vm.Model.RegionId);
                }

                if (vm.Model.DistrictId != null)
                {
                    filter = filter.And(i => i.Household.DistrictId == vm.Model.DistrictId);
                }
                if (vm.Model.SupervisorId != null)
                {
                    filter = filter.And(i => i.Household.Enumerator.SupervisorId == vm.Model.SupervisorId);
                }
                if (vm.Model.EnumeratorId != null)
                {
                    filter = filter.And(i => i.Household.EnumeratorId == vm.Model.EnumeratorId);
                }

                if (vm.Model.Srn != null)
                {
                    filter = filter.And(i => i.Household.Srn.Contains(vm.Model.Srn));
                }

                if (vm.Model.PhoneNumber != null)
                {
                    filter = filter.And(i => i.Household.PhoneNumber.Contains(vm.Model.PhoneNumber));
                }

                if (!string.IsNullOrEmpty(vm.Model.Name))
                {
                    var names = vm.Model.Name.ToLower().Split(' ');
                    foreach (var name in names)
                    {
                        filter = filter.And(h =>
                               h.Household.FirstName.ToLower().Contains(name)
                            || h.Household.LastName.ToLower().Contains(name)
                            || h.Household.OtherNames.ToLower().Contains(name)
                        );
                    }
                }
                vm.Model.UsrHouseholdsList = await _context.UsrHouseholds
                    .Include(r => r.Household.CreatedBy)
                    .Include(r => r.Household.ModifiedBy)
                    .Include(r => r.Household.IdentityType)
                    .Include(r => r.Household.IsApplicantHead)
                    .Include(r => r.Household.District.Region.State)
                    .Where(filter)
                    .OrderByDescending(i => i.Id)
                    .ToListAsync();
                return View(vm);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
                return View(vm);
            }
        }

        [HttpPost]
        [Route("/PerformanceExport/enumerator-statistics-report")]
        public async Task<IActionResult> EnumeratorStatisticsReport([FromBody] ReportGenerateViewModel<EnumeratorStatisticViewViewModel> vm)
        {
            try
            {
                Expression<Func<EnumeratorStatisticView, bool>> filter = x => true;

                if (vm.Model.FullName != null)
                {
                    filter = filter.And(i => i.FullName.Contains(vm.Model.FullName));
                }
                if (vm.Model.PhoneNumber != null)
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.Model.PhoneNumber));
                }
                if (vm.Model.Username != null)
                {
                    filter = filter.And(i => i.Username.Contains(vm.Model.Username));
                }

                vm.Model.EnumeratorStatisticsList = await _context.EnumeratorStatisticsView.Where(filter).ToListAsync();
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }

            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/HouseholdsWithWelfareScore")]
        public async Task<IActionResult> HouseholdsWithPMT([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            Expression<Func<Household, bool>> filter = x => true;
            if (vm.Model.StartDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.Model.StartDate);
            }
            if (vm.Model.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.Model.EndDate);
            }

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
            if (vm.Model.EnumeratorId != null)
            {
                filter = filter.And(i => i.EnumeratorId == vm.Model.EnumeratorId);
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
                    filter = filter.And(h =>
                        h.FirstName.ToLower().Contains(name)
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
                .Include(r => r.Community.District.Region.State)
                .Where(x => x.WelfareScore > 0)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/RegistrationEstimatesReport")]
        public async Task<IActionResult> RegistrationEstimates([FromBody] ReportGenerateViewModel<RegistrationEstimatesViewModel> vm)
        {
            vm.Model.RegistrationEstimatesList = await _context.RegistrationEstimatesView.ToListAsync();

            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/EnrolledBeneficiariesReport")]
        public async Task<IActionResult> EnrolledBeneficiariesReport([FromBody] ReportGenerateViewModel<BeneficiaryEnrollmentViewModel> vm)
        {
            vm.Model.BeneficiaryEnrollmentsList = await _context.EnrolledBeneficiaryView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/PrintTrackingNumberReport")]
        public async Task<IActionResult> PrintTrackingNumberReport([FromBody] ReportGenerateViewModel<RegistrationTrackingViewModel> vm)
        {
            return View(vm);
        }

     
        [HttpPost]
        [Route("/PerformanceExport/ExitedBeneficiariesReport")]
        public async Task<IActionResult> ExitedBeneficiariesReport([FromBody] ReportGenerateViewModel<BeneficiaryEnrollmentViewModel> vm)
        {
            vm.Model.BeneficiaryExitsList = await _context.ExitedBeneficiaryView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/BeneficiaryPaymentsReport")]
        public async Task<IActionResult> BeneficiaryPaymentsReport([FromBody] ReportGenerateViewModel<BeneficiaryEnrollmentViewModel> vm)
        {
            vm.Model.BeneficiaryPaymentsList = await _context.BeneficiaryPaymentsView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/BeneficiaryAnalysisReport")]
        public async Task<IActionResult> BeneficiaryAnalysisReport([FromBody] ReportGenerateViewModel<BeneficiaryEnrollmentViewModel> vm)
        {
            vm.Model.BeneficiariesAnalysisList = await _context.BeneficiaryAnalysisView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/DataRequestSharedHouseholdsReport")]
        public async Task<IActionResult> DataRequestSharedHouseholdsReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            vm.Model.DataRequestSharedHouseholdsList = await _context.DataRequestSharedHouseholdsView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/HouseholdsPendingSharingReport")]
        public async Task<IActionResult> HouseholdsPendingSharingReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            vm.Model.HouseholdsPendingSharingList = await _context.HouseholdsPendingSharingView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/HouseholdsSharedPendingFeedbackReport")]
        public async Task<IActionResult> HouseholdsSharedPendingFeedBackReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            vm.Model.SharedHouseholdsPendingFeedBackList = await _context.SharedHouseholdsPendingFeedBackView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/HouseholdsSharedWithFeedbackReport")]
        public async Task<IActionResult> HouseholdsSharedWithFeedBackReport([FromBody] ReportGenerateViewModel<HouseholdsListViewModel> vm)
        {
            vm.Model.SharedHouseholdsWithFeedBackList = await _context.SharedHouseholdsWithFeedBackView.ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/Grievances")]

        public async Task<IActionResult> Grievances([FromBody] ReportGenerateViewModel<USR.ViewModels.Grievances.GrievancesListViewModel> vm)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Model.ReceiverName))
                filter = filter.And(i => i.ReceiverName.ToLower().Contains(vm.Model.ReceiverName.ToLower()));

            if (!string.IsNullOrEmpty(vm.Model.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.ToLower().Contains(vm.Model.ReceiverAddress.ToLower()));

            if (!string.IsNullOrEmpty(vm.Model.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.Model.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.Model.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.Model.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.Model.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.Model.NationalId));

            if (vm.Model.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.Model.DistrictId);
            }
            if (vm.Model.GrievanceCategoryId != null)
            {
                filter = filter.And(i => i.GrievanceCategoryId == vm.Model.GrievanceCategoryId);
            }
            if (vm.Model.GrievanceCommunicationModeId != null)
            {
                filter = filter.And(i => i.GrievanceCommunicationModeId == vm.Model.GrievanceCommunicationModeId);
            }


            if (vm.Model.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Model.Srn));
            }


            if (vm.Model.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.Model.StatusId);
            }

            if (vm.Model.GrievanceStatusId != null)
            {
                filter = filter.And(i => i.GrievanceStatusId == vm.Model.GrievanceStatusId);
            }

            if (vm.Model.IsHousehold == 1)
            {
                filter = filter.And(i => i.Household == null);
            }
            else if (vm.Model.IsHousehold == 2)
            {
                filter = filter.And(i => i.Household != null);
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            if (vm.Model.SexId == 1)
            {
                filter = filter.And(i => string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else if (vm.Model.SexId == 2)
            {
                filter = filter.And(i => !string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            vm.Model.GrievancesList = await _context.Grievances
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
                .ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/DevicePositions")]
        public async Task<IActionResult> DevicePositions ([FromBody] ReportGenerateViewModel<DeviceListViewModel> model)
        {
            Expression<Func<LatestDevicePositionsView, bool>> filter = x => true;

            if (model.Model.EnumeratorId != null)
                filter = filter.And(b => b.EnumeratorId == model.Model.EnumeratorId);
            if (model.Model.DeviceId != null)
                filter = filter.And(b => b.DeviceId == model.Model.DeviceId);

            if (model.Model.StartDate != null)
                filter = filter.And(b => b.DeviceTime >= model.Model.StartDate);
            if (model.Model.EndDate != null)
                filter = filter.And(b => b.DeviceTime <= model.Model.EndDate);
            
            model.Model.LatestDevicePositionsList = await _context.LatestDevicePositionsView.Where(filter).ToListAsync();
            return View(model);
        }

        [HttpPost]
        [Route("/PerformanceExport/DataCollectionFirmDevices")]
        public async Task<IActionResult> DataCollectionFirmDevices ([FromBody] ReportGenerateViewModel<DataCollectionFirmDevicesViewModel> vm)
        { 
            Expression<Func<DataCollectionFirmDevice, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Model.Username))
                filter = filter.And(i => i.Partner.PartnerName == vm.Model.Username);
            if (!string.IsNullOrEmpty(vm.Model.Name))
                filter = filter.And(i => i.Device.Name == vm.Model.Name);
            if (!string.IsNullOrEmpty(vm.Model.Email))
                filter = filter.And(i => i.Partner.Email.Contains(vm.Model.Email));
            if (!string.IsNullOrEmpty(vm.Model.PhoneNumber))
                filter = filter.And(i => i.Partner.Telephone == vm.Model.PhoneNumber);


            if (vm.Model.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.Model.StatusId);
            }

            vm.Model.DataCollectionFirmDevicesList = await _context.DataCollectionFirmDevices.Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.Partner)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            return View(vm);
        }

        [HttpPost]
        [Route("/PerformanceExport/EnumeratorDevices")]
        public async Task<IActionResult> EnumeratorDevices ([FromBody] ReportGenerateViewModel<EnumeratorDevicesViewModel> vm)
        {
            Expression<Func<EnumeratorDevice, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Model.Username))
                filter = filter.And(i => i.Enumerator.Username == vm.Model.Username);
            if (!string.IsNullOrEmpty(vm.Model.Name))
                filter = filter.And(i => i.Device.Name == vm.Model.Name);
            if (!string.IsNullOrEmpty(vm.Model.Email))
                filter = filter.And(i => i.Enumerator.Email.Contains(vm.Model.Email));
            if (!string.IsNullOrEmpty(vm.Model.PhoneNumber))
                filter = filter.And(i => i.Enumerator.PhoneNumber == vm.Model.PhoneNumber);
            if (vm.Model.StateId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.Region.StateId == vm.Model.StateId);
            }

            if (vm.Model.RegionId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.District.RegionId == vm.Model.RegionId);
            }
            if (vm.Model.DistrictId != null)
            {
                filter = filter.And(i => i.Enumerator.RegistrationCentre.DistrictId == vm.Model.DistrictId);
            }
            if (vm.Model.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.Model.StatusId);
            }
            if (vm.Model.PartnerId != null)
            {
                filter = filter.And(i => i.Enumerator.Partner.Id == vm.Model.PartnerId);
            }

            vm.Model.EnumeratorDevicesList = await _context.EnumeratorDevices
                .Include(e => e.CreatedBy)
                .Include(e => e.Device.Type)
                .Include(e => e.Enumerator)
                .Include(e => e.ModifiedBy)
                .Include(e => e.Status)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .ToListAsync();
            return View(vm);
        }

       

        [HttpPost]
        [Route("/PerformanceExport/EnumeratorHouseholdsSizeDetails")]
        public async Task<IActionResult> EnumeratorHouseholdsSizeDetails ([FromBody] ReportGenerateViewModel<EnumeratorStatisticViewViewModel> vm)
        {
            var parameterList = new
            {
                vm.Model.PartnerId,
                Name = vm.Model.FullName,
                vm.Model.PhoneNumber,
                vm.Model.Username,
                vm.Model.NationalIdNo
            };
            var response = await _genericService.QueryAsync<EnumeratorHouseholdSizeDetail>("GetEnumeratorHouseholdSizeDetails", parameterList, commandTimeout: 0);
            if (response.Code == 200)
            {
                
                vm.Model.EnumeratorHouseholdsSizeDetailsList = response.Data.ToList();
            }
            else
            {
                TempData["Error"] = response.Msg;
                return View(vm);
            }
            return View(vm);
        }
    }
}
