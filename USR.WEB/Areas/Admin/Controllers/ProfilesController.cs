using  USR.ViewModels;
using ProfilesViewModel = USR.ViewModels.ProfilesViewModel;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("USER PROFILES:VIEW")]
    public class ProfilesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfilesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("admin/profiles/{id?}")]
        public async Task<ActionResult> Index(string id)
        {
            var rolesArray = await _context.Roles
                .Select(i => new { i.Id, i.Name })
                .OrderBy(r => r.Name).ToListAsync();

            var vm = new ProfilesViewModel();
            id = string.IsNullOrEmpty(id) ? rolesArray.First().Id : id;
            ViewBag.RoleId = new SelectList(rolesArray, "Id", "Name", id);
            vm.SystemTasks = await _context.SystemTasks
                .Include("Children.Children.Children")
                .OrderBy(i => i.Order)
                .Where(t => t.ParentId == null)
                .ToListAsync();
            vm.RoleProfileIds = await _context.RoleProfiles.Where(r => r.RoleId == id).Select(r => r.TaskId).ToListAsync();

            return View(vm);
        }

        [Route("admin/profiles/save", Name = "ProfilesSave")]
        [Permission("USER PROFILES:MODIFIER")]
        public async Task<ActionResult> Save(ProfilesViewModel model)
        {
            if (model == null || model.RoleId == null)
            {
                return RedirectToAction("Index", new { id = model.RoleId });
            }
            _context.RoleProfiles.RemoveRange(await _context.RoleProfiles.Where(d => d.RoleId == model.RoleId).ToListAsync());
            var profile = await _context.Roles.FindAsync(model.RoleId);
            profile.ReviewedOn = DateTime.UtcNow;
            if (model.Ids != null && model.Ids.Count() > 0)
            {
                foreach (var taskId in model.Ids)
                {
                    var roleProfile = new RoleProfile
                    {
                        TaskId = taskId,
                        RoleId = model.RoleId
                    };
                    await _context.RoleProfiles.AddAsync(roleProfile);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Profile Updated";

            return RedirectToAction("Index", new { id = model.RoleId });
        }
    }
}