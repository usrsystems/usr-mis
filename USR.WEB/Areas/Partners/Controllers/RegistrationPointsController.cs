namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM REGISTRATION POINT:MODIFIER")]
    public class RegistrationPointsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public RegistrationPointsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }



        [Permission("FIRM REGISTRATION POINT:VIEW")]
        public async Task<IActionResult> Index(RegistrationCentreListViewModel vm)
        {

            var partnerId = User.GetPartnerId();

            vm.PartnerId = partnerId;

            Expression<Func<RegistrationPeriodCentresView, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var accessLevel = User.GetAccessLevelId();

            Expression<Func<State, bool>> stateFilter = x => true;
            switch (accessLevel)
            {
                case "S":
                    vm.StateId = User.GetStateId();
                    stateFilter = stateFilter.And(i => i.Id == vm.StateId);
                    break;
                case "R":
                    vm.RegionId = User.GetUserRegionId();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                    break;
                case "D":
                    vm.DistrictId = User.GetDistrictId();
                    vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                    break;
            }
            if (vm.PartnerId != null)
            {
                filter = filter.And(i => i.PartnerId == vm.PartnerId);
            }

            ViewData["StateId"] = new SelectList(await _context.States.Where(stateFilter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }


            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Name.Contains(vm.Name));

            if (!string.IsNullOrEmpty(vm.Code))
                filter = filter.And(i => i.Code.Contains(vm.Code));

            vm.PartnerCentres = await _context.RegistrationPeriodCentresView.Where(x=>x.PartnerId == User.GetPartnerId()).ToPagedListAsync(page, pageSize);

            return View(vm);
        }

    }
}
