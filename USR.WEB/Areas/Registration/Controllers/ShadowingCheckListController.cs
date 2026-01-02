using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ShadowingCheckList;

namespace USR.WEB.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class ShadowingCheckListController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IMapper _mapper;
        private readonly IRazorViewRenderer _viewRender;
        private readonly IConfiguration _config;
        private readonly IPdfService _pdfService;
        private readonly IQRCodeGenerationService _qrService;
        private readonly IExportService _exportService;
        public ShadowingCheckListController(ApplicationDbContext context, GenericService genericService,
                IMapper mapper, IRazorViewRenderer viewRender, IExportService exportService, IPdfService pdfService, IQRCodeGenerationService qrService, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _mapper = mapper;
            _viewRender = viewRender;
            _pdfService = pdfService;
            _qrService = qrService;
            _config = configuration;
            _exportService = exportService;
        }

        public async Task<IActionResult> Index(EnumeratorShadowingCheckListViewModel vm)
        {
            Expression<Func<EnumeratorShadowingCheckListView, bool>> filter = x => true;

            var accessLevel = User.GetAccessLevelId();

            var partnerId = User.GetPartnerId();

            if (partnerId != null)
            {
                filter = filter.And(i => i.PartnerId == partnerId);
                vm.PartnerId = partnerId;
            }

            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;


            var parameterList = new
            {
                UserId = User.GetUserId(),
                PartnerId = vm.PartnerId,
                EnumeratorId = vm.EnumeratorId,
                EnumeratorName = vm.EnumeratorName
            };

            var response = await _genericService.QueryAsync<EnumeratorShadowingCheckListView>("GetEnumeratorShadowingCheckLists", parameterList, 0).ConfigureAwait(false);
            if (response.Code == 200)
            {

                vm.ShadowingCheckLists = response.Data.ToPagedList(page, pageSize);
            }
            else
            {
                TempData["Error"] = "There was an issue retrieving shadowing list \n" + response.Msg;
                TempData["KEY"] = "Error";
                return View(vm);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType).Where(i => i.PartnerType.Code == "DATACOLLECTION" || i.PartnerType.Code== "QUALITYASSURANCE").ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Include(x => x.UserType).Where(i => i.UserType.Code == "Supervisors").ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.ToListAsync(), "Id", "Name", vm.EnumerationAreaId);

            return View(vm);
        }

        public async Task<IActionResult> EnumeratorShadowing(EnumeratorShadowingCheckListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.EnumeratorShadowingCheckLists = await _context.EnumeratorShadowingCheckLists
                .Include(x => x.Enumerator)
                .Include(x => x.AgreedToProvideInfo)
                .Include(x => x.EnumeratorIntroduced)
                .Include(x => x.ExplainedObjective)
                .Include(x => x.AllowedQuestions)
                .Include(x => x.AnsweredQuestionsWell)
                .Include(x => x.AppliedHouseholdDefinition)
                .Include(x => x.RespondentIsAdult)
                .Include(x => x.RespondentIsHouseholdMember)
                .Include(x => x.AskedForIDDocuments)
                .Include(x => x.UsedIDCardsForData)
                .Include(x => x.AskedAllQuestions)
                .Include(x => x.EffortToGetPhoneNumber)
                .Include(x => x.AskedLeadingQuestions)
                .Include(x => x.VerifiedAssets)
                .Include(x => x.PleasantThroughout)
                .Include(x => x.RespondentUncomfortable)
                .Include(x => x.ReadBiometricConsentScript)
                .Include(x => x.ProvidedReceipt)
                .Include(x => x.SatisfiedWithDataQuality)
                .Include(x => x.EnumeratorAssessmentRating)
                .Where(x=>x.EnumeratorId==  vm.Id)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            vm.Enumerator = await _context.Enumerators.Where(x => x.Id == vm.Id).FirstOrDefaultAsync();

            return View(vm);
        }

        public async Task<IActionResult> QAEnumeratorShadowing(EnumeratorShadowingCheckListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            vm.QAEnumeratorShadowingCheckLists = await _context.ThirdPartyEnumeratorShadowingCheckLists
                .Include(x => x.Enumerator)
                .Include(x => x.AgreedToProvideInfo)
                .Include(x => x.EnumeratorIntroduced)
                .Include(x => x.ExplainedObjective)
                .Include(x => x.AllowedQuestions)
                .Include(x => x.AnsweredQuestionsWell)
                .Include(x => x.AppliedHouseholdDefinition)
                .Include(x => x.RespondentIsAdult)
                .Include(x => x.RespondentIsHouseholdMember)
                .Include(x => x.AskedForIDDocuments)
                .Include(x => x.UsedIDCardsForData)
                .Include(x => x.AskedAllQuestions)
                .Include(x => x.EffortToGetPhoneNumber)
                .Include(x => x.AskedLeadingQuestions)
                .Include(x => x.VerifiedAssets)
                .Include(x => x.PleasantThroughout)
                .Include(x => x.RespondentUncomfortable)
                .Include(x => x.ReadBiometricConsentScript)
                .Include(x => x.ProvidedReceipt)
                .Include(x => x.SatisfiedWithDataQuality)
                .Include(x => x.EnumeratorAssessmentRating)
                .Where(x => x.EnumeratorId == vm.Id)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            vm.Enumerator = await _context.Enumerators.Where(x => x.Id == vm.Id).FirstOrDefaultAsync();

            return View(vm);
        }

        public async Task<IActionResult> Details(EnumeratorShadowingCheckListViewModel vm)
        {

            vm.EnumeratorShadowingCheckList = await _context.EnumeratorShadowingCheckLists
                .Include(x => x.Enumerator)
                .Include(x => x.AgreedToProvideInfo)
                .Include(x => x.EnumeratorIntroduced)
                .Include(x => x.ExplainedObjective)
                .Include(x => x.AllowedQuestions)
                .Include(x => x.AnsweredQuestionsWell)
                .Include(x => x.AppliedHouseholdDefinition)
                .Include(x => x.RespondentIsAdult)
                .Include(x => x.RespondentIsHouseholdMember)
                .Include(x => x.AskedForIDDocuments)
                .Include(x => x.UsedIDCardsForData)
                .Include(x => x.AskedAllQuestions)
                .Include(x => x.EffortToGetPhoneNumber)
                .Include(x => x.AskedLeadingQuestions)
                .Include(x => x.VerifiedAssets)
                .Include(x => x.PleasantThroughout)
                .Include(x => x.RespondentUncomfortable)
                .Include(x => x.ReadBiometricConsentScript)
                .Include(x => x.ProvidedReceipt)
                .Include(x => x.EnumeratorAssessmentRating)
                .Include(x => x.SatisfiedWithDataQuality)
                .Where(x=>x.Id==vm.Id)
                .FirstOrDefaultAsync();

            return View(vm);
        }


    }
}
