using USR.ViewModels.Account;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IUnitOfWork _uow;

        public RolesController(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager, IUnitOfWork uow)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _uow = uow;
        }

        [Permission("USER GROUPS:VIEW")]
        public async Task<IActionResult> Index(UserGroupViewModel vm)
        {

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            Expression<Func<UserGroupView, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(x => x.Name.Contains(vm.Name));
            }

            vm.UserRoles = await _context.UserGroupView.Where(filter).ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        [Permission("USER GROUPS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["AccessLevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessLevels").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }

        [HttpPost]
        [Permission("USER GROUPS:ENTRY")]
        public async Task<IActionResult> Create(RolesViewModel vm)
        {
            var role = new ApplicationRole
            {
                Name = vm.Name,
                AccessLevelId = vm.AccessLevelId,
                CreatedById = User.GetUserId(),
                CreatedOn = DateTime.UtcNow,

            };
            await _roleManager.CreateAsync(role);

            TempData["Message"] = "User Group created successfully";

            return RedirectToAction(nameof(Index));
        }

        [Permission("USER GROUPS:MODIFIER")]

        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.Roles.SingleAsync(i => i.Id == id);
            var vm = new RolesViewModel
            {
                Name = role.Name,
                Id = role.Id
            };
            ViewData["AccessLevelId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "AccessLevels").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", role.AccessLevelId);

            return View(vm);
        }

        [HttpPost]
        [Permission("USER GROUPS:MODIFIER")]
        public async Task<IActionResult> Edit(RolesViewModel vm)
        {
            var role = await _roleManager.Roles.SingleAsync(i => i.Id == vm.Id);
            role.Name = vm.Name;
            role.AccessLevelId = vm.AccessLevelId;
            role.ModifiedById = User.GetUserId();
            role.ModifiedOn = DateTime.UtcNow;
            await _roleManager.UpdateAsync(role);
            TempData["Message"] = "User Group updated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}