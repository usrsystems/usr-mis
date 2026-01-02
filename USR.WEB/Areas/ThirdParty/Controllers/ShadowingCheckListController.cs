using Microsoft.AspNetCore.Mvc;
using USR.ViewModels.ShadowingCheckList;

namespace USR.WEB.Areas.ThirdParty.Controllers
{
    [Authorize]
    [Area("ThirdParty")]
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
        public ShadowingCheckListController(ApplicationDbContext context, GenericService genericService,IMapper mapper, IRazorViewRenderer viewRender, IExportService exportService, IPdfService pdfService, IQRCodeGenerationService qrService, IConfiguration configuration)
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
                filter = filter.And(i => i.PartnerId == partnerId);

            if (!string.IsNullOrEmpty(vm.EnumeratorName))
            {
                filter = filter.And(i => i.FullName.ToLower().Contains(vm.EnumeratorName.ToLower()));
            }

            if (vm.EnumeratorId != null)
            {
                filter = filter.And(i => i.Id == vm.EnumeratorId);
            }

            var pageSize = vm.PageSize ?? 20;

            var page = vm.Page ?? 1;

            vm.ShadowingCheckLists = await _context.EnumeratorShadowingCheckListView
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Include(x => x.UserType).Where(i => i.UserType.Code == "Supervisors").ToListAsync(), "Id", "FullName", vm.EnumeratorId);

            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.ToListAsync(), "Id", "Name", vm.EnumerationAreaId);

            return View(vm);
        }
        public async Task<IActionResult> EnumeratorShadowing(EnumeratorShadowingCheckListViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            var partnerId = User.GetPartnerId();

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
            var partnerId = User.GetPartnerId();

            vm.QAEnumeratorShadowingCheckList = await _context.ThirdPartyEnumeratorShadowingCheckLists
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
