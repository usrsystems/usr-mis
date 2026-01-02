

namespace USR.WEB.Areas.Partners.Controllers
{
    [Area("Partners")]
    [Authorize]
    [Permission("FIRM DCT MANAGEMENT")]
    public class SupervisorsController : Controller
    {

        private readonly IEmailService _emailService;
        private readonly GenericService _genericService;
        private readonly ILogService LogService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly EnumeratorService _enumeratorService;
        private readonly IDBService _dbService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        public SupervisorsController(ApplicationDbContext context, EnumeratorService enumeratorService, IEmailService emailService, GenericService genericService, ILogService logService, IConfiguration configuration, IUserService userService, IDBService dbService, UserManager<ApplicationUser> userManager)
        {
            _enumeratorService = enumeratorService;
            _emailService = emailService;
            _genericService = genericService;
            LogService = logService;
            _context = context;
            _config = configuration;
            _userService = userService;
            _dbService = dbService;
            _userManager = userManager;

        }

        [Permission("FIRM DCT MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(EnumeratorsListViewModel vm)
        {
            var accessLevel = User.GetAccessLevelId();
            var partnerId = User.GetPartnerId();
            Expression<Func<EnumerationTeamUsersView, bool>> filter = x => x.PartnerId == partnerId;


            if (!string.IsNullOrEmpty(vm.Username))
                filter = filter.And(i => i.Username == vm.Username);
            if (vm.AccessTypeId != null)
                filter = filter.And(i => i.AccessTypeId == vm.AccessTypeId);
            if (!string.IsNullOrEmpty(vm.Email))
                filter = filter.And(i => i.Email.Contains(vm.Email));
            if (!string.IsNullOrEmpty(vm.PhoneNumber))
                filter = filter.And(i => i.PhoneNumber == vm.PhoneNumber);

            if (!string.IsNullOrEmpty(vm.RoleId))
                filter = filter.And(i => i.RoleId == vm.RoleId);
            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h => h.FirstName.ToLower().Contains(name) || h.LastName.ToLower().Contains(name) || h.MiddleName.ToLower().Contains(name));
                }
            }


            vm.PageSize ??= 10;
            vm.Page ??= 1;

            vm.Enumerators = await _context.EnumerationTeamUsersView
                .Where(filter)
                .OrderByDescending(i => i.CreatedOn).ToPagedListAsync(vm.Page.Value, vm.PageSize.Value);


            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RoleId);
            ViewData["AccessTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.AccessTypeId);

            return View(vm);
        }


    }
}
