using ElmahCore;

namespace USR.Api.Controllers.v1
{
    /// <summary>
    ///
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    [ApiController]
    public class EnrolmentController(UserManager<ApplicationUser> userManager, GenericService genericService, ApplicationDbContext context) : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly GenericService _genericService = genericService;
        private readonly ApplicationDbContext _context = context;


        [HttpPost]
        [Route("/api/v{version:apiVersion}/Enrolment/FeedBackUpdate")]
        public async Task<IActionResult> FeedBackUpdate([FromBody] List<EnrolmentViewModel> model)
        {
            var apiStatusList = new List<ApiStatus>();
            try
            {
                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || !user.IsApproved)
                {
                    apiStatusList.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiStatusList);
                }

                if (model is { Count: > 0 })
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Records = model.Count,
                        FeedbackJson = JsonConvert.SerializeObject(model),
                    };
                    var apiDbFeedback = await _genericService.QueryAsync<FeedBackResponse>("AddEditIBRFeedback", parameterList, 0).ConfigureAwait(false);
                    if (apiDbFeedback.Code == 200)
                    {
                        if (apiDbFeedback.Data.Any(x => x.FeedbackId is null))
                        {
                            var feedback = apiDbFeedback.Data.Select(x => new ApiFeedBackResponse
                            {
                                Code = "500",
                                Description = x.Description,
                                StatusId = 500,
                                HouseholdSrn = x.HouseholdSrn,
                                BeneficiaryNo = x.BeneficiaryNo
                            });
                            return Ok(feedback);
                        }

                        apiStatusList.Add(new ApiStatus { Code = "200", Description = "Success", StatusId = 200 });
                        return Ok(apiStatusList);
                    }

                    apiStatusList.Add(new ApiStatus { Code = "Enrolment Update could not be Saved", Description = "The enrolment Updates details could not be saved" + apiDbFeedback.Msg, StatusId = 400 });
                    return Ok(apiStatusList);
                }

                apiStatusList.Add(new ApiStatus { Code = "Empty Enrolment Updates", Description = "The enrolment Updates details could not be saved. Please provide enrolment data updates", StatusId = 400 });
                return Ok(apiStatusList);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiStatusList.Add(new ApiStatus { Code = "Updates Not Saved", Description = "The enrolment Updates details could not be saved:" + ex.Message, StatusId = 400 });
                return Ok(apiStatusList);
            }
        }


        [HttpPost]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Enrolment/EnrolledIndividualBeneficiaries")]
        public async Task<IActionResult> EnrolledIndividualBeneficiaries([FromBody] List<IndividualEnrolmentViewModel> model)
        {
            var apiStatusList = new List<ApiStatus>();  // List to collect all feedback errors
            try
            {

                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || !user.IsApproved)
                {
                    apiStatusList.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiStatusList);
                }

                if (model is { Count: > 0 })
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Records = model.Count,
                        BeneficiariesJson = JsonConvert.SerializeObject(model),
                    };
                    var apiDbFeedback = await _genericService.QueryAsync<FeedBackResponse>("AddEditIndividualBeneEnrolmentFeedback", parameterList, 0).ConfigureAwait(false);
                    if (apiDbFeedback.Code == 200)
                    {
                        if (apiDbFeedback.Data.Any(x => x.FeedbackId is null))
                        {
                            var feedback = apiDbFeedback.Data.Select(x => new ApiFeedBackResponse
                            {
                                Code = "500",
                                Description = x.Description,
                                StatusId = 500,
                                HouseholdSrn = x.HouseholdSrn,
                                BeneficiaryNo = x.BeneficiaryNo
                            });
                            return Ok(feedback);
                        }

                        apiStatusList.Add(new ApiStatus { Code = "200", Description = "Success", StatusId = 200 });
                        return Ok(apiStatusList);
                    }

                    apiStatusList.Add(new ApiStatus { Code = "Individual Beneficiaries Enrolment Update could not be Saved", Description = "The enrolment Updates details could not be saved" + apiDbFeedback.Msg, StatusId = 400 });
                    return Ok(apiStatusList);
                }

                apiStatusList.Add(new ApiStatus { Code = "Empty Individual Beneficiaries Enrolment Updates", Description = "The enrolment Updates details could not be saved. Please provide enrolment data updates", StatusId = 400 });
                return Ok(apiStatusList);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiStatusList.Add(new ApiStatus { Code = "Individual Beneficiaries Updates Not Saved", Description = "The enrolment Updates details could not be saved:" + ex.Message, StatusId = 400 });
                return Ok(apiStatusList);
            }
        }


        /// <summary>
        /// Enroll the household beneficiaries.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Enrolment/EnrolledHouseholdBeneficiaries")]
        public async Task<IActionResult> EnrolledHouseholdBeneficiaries([FromBody] List<HouseholdEnrolmentViewModel> model)
        {
            var apiStatusList = new List<ApiStatus>();  // List to collect all feedback errors

            try
            {

                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || !user.IsApproved)
                {
                    apiStatusList.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiStatusList);
                }

                if (model is { Count: > 0 })
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Records = model.Count,
                        HouseholdBeneficiariesJson = JsonConvert.SerializeObject(model),
                    };
                    var apiDbFeedback = await _genericService.QueryAsync<FeedBackResponse>("AddEditHHBeneficiariesEnrolmentFeedback", parameterList, 0).ConfigureAwait(false);
                    if (apiDbFeedback.Code == 200)
                    {
                        if (apiDbFeedback.Data.Any(x => x.FeedbackId is null))
                        {
                            var feedback = apiDbFeedback.Data.Select(x => new ApiFeedBackResponse
                            {
                                Code = "500",
                                Description = x.Description,
                                StatusId = 500,
                                HouseholdSrn = x.HouseholdSrn,
                                BeneficiaryNo = x.BeneficiaryNo
                            });
                            return Ok(feedback);
                        }

                        apiStatusList.Add(new ApiStatus { Code = "200", Description = "Success", StatusId = 200 });
                        return Ok(apiStatusList);
                    }

                    apiStatusList.Add(new ApiStatus { Code = "Household Beneficiaries Enrolment Update could not be Saved", Description = "The enrolment Updates details could not be saved" + apiDbFeedback.Msg, StatusId = 400 });
                    return Ok(apiStatusList);
                }

                apiStatusList.Add(new ApiStatus { Code = "Empty Household Beneficiaries Enrolment Updates", Description = "The enrolment Updates details could not be saved. Please provide enrolment data updates", StatusId = 400 });
                return Ok(apiStatusList);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiStatusList.Add(new ApiStatus { Code = "Household Beneficiaries Updates Not Saved", Description = "The enrolment Updates details could not be saved:" + ex.Message, StatusId = 400 });
                return Ok(apiStatusList);
            }
        }


        /// <summary>
        /// Beneficiaries the status updates.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Enrolment/BeneficiariesStatusUpdates")]
        public async Task<IActionResult> BeneficiariesStatusUpdates([FromBody] List<HouseholdEnrolmentUpdatesViewModel>? model)
        {
            var apiStatusList = new List<ApiStatus>();  // List to collect all feedback errors


            try
            {

                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || !user.IsApproved)
                {
                    apiStatusList.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiStatusList);
                }

                if (model is { Count: > 0 })
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Records = model.Count,
                        BeneficiariesStatusJson = JsonConvert.SerializeObject(model),
                    };
                    var apiDbFeedback = await _genericService.QueryAsync<FeedBackResponse>("AddEditBeneEnrolmentStatusUpdate", parameterList, 0).ConfigureAwait(false);
                    if (apiDbFeedback.Code == 200)
                    {
                        if (apiDbFeedback.Data.Any(x => x.FeedbackId is null))
                        {
                            var feedback = apiDbFeedback.Data.Select(x => new ApiFeedBackResponse
                            {
                                Code = "500",
                                Description = x.Description,
                                StatusId = 500,
                                HouseholdSrn = x.HouseholdSrn,
                                BeneficiaryNo = x.BeneficiaryNo
                            });
                            return Ok(feedback);
                        }

                        apiStatusList.Add(new ApiStatus { Code = "200", Description = "Success", StatusId = 200 });
                        return Ok(apiStatusList);
                    }
                    apiStatusList.Add(new ApiStatus { Code = "Household Beneficiaries Enrolment Update could not be Saved", Description = "The enrolment Updates details could not be saved" + apiDbFeedback.Msg, StatusId = 400 });
                    return Ok(apiStatusList);
                }
                apiStatusList.Add(new ApiStatus { Code = "Empty Household Beneficiaries Enrolment Updates", Description = "The enrolment Updates details could not be saved. Please provide enrolment data updates", StatusId = 400 });
                return Ok(apiStatusList);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiStatusList.Add(new ApiStatus { Code = "Household Beneficiaries Updates Not Saved", Description = "The enrolment Updates details coould not be saved:" + ex.Message, StatusId = 400 });
                return Ok(apiStatusList);
            }
        }

        /// <summary>
        /// Gets the beneficiary programmes.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        [Route("/api/v{version:apiVersion}/Enrolment/GetBeneficiaryProgrammes")]
        public async Task<IActionResult> GetBeneficiaryProgrammes([FromBody] EnrolledBeneficiary? model)
        {
            var apiStatusList = new List<ApiStatus>();  // List to collect all feedback errors

            try
            {

                var userId = User.GetUserId();
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.IsApproved)
                {
                    apiStatusList.Add(new ApiStatus { Code = "Unauthorized", Description = "Your  account has not been approved.Kindly contact system administrator to have your account approved" });
                    return Ok(apiStatusList);
                }

                if (model != null)
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        BeneficiariesEnrollmentJson = JsonConvert.SerializeObject(model),
                    };
                    var apiDbFeedback = await _genericService.QueryAsync<BeneficiaryEnrolledProgrammes>("GetEnrolledBeneficiaryProgrammes", parameterList, 0).ConfigureAwait(false);
                    if (apiDbFeedback.Code == 200)
                    {
                        return Ok(apiDbFeedback.Data);
                    }

                    apiStatusList.Add(new ApiStatus { Code = "Enrolled  Beneficiary", Description = "The Enrolled Beneficiary Details could not be found" + apiDbFeedback.Msg, StatusId = 400 });
                    return Ok(apiStatusList);
                }

                apiStatusList.Add(new ApiStatus { Code = "Empty Enrolled Beneficiary Details", Description = "The Enrolled Beneficiary Details could not be found", StatusId = 400 });
                return Ok(apiStatusList);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                apiStatusList.Add(new ApiStatus { Code = "Enrolled  Beneficiary Error", Description = "The Enrolled Beneficiary Details could not be found:" + ex.Message, StatusId = 400 });
                return Ok(apiStatusList);
            }
        }
    }
}
