using USR.Business.Models;

namespace USR.Web.Areas.Registration.Controllers
{
    [Authorize]
    [Area("Registration")]
    public class RegistrationPointsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        public RegistrationPointsController(ApplicationDbContext context, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("REGISTRATION POINTS:VIEW")]
        public async Task<IActionResult> Index(RegistrationCentreListViewModel vm)
        {
            Expression<Func<RegistrationCentre, bool>> filter = x => true;
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var accessLevel = User.GetAccessLevelId();
            Expression<Func<State, bool>> statesFilter = x => true;
            switch (accessLevel)
            {
                case "S":
                    vm.StateId = User.GetStateId();
                    statesFilter = statesFilter.And(i => i.Id == vm.StateId);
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

            ViewData["StateId"] = new SelectList(await _context.States.Where(statesFilter).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            if (!string.IsNullOrEmpty(vm.Name))
                filter = filter.And(i => i.Name.Contains(vm.Name));
            if (!string.IsNullOrEmpty(vm.Code))
                filter = filter.And(i => i.Code.Contains(vm.Code));

            vm.Centres = await _context.RegistrationCentres
                .Include(r => r.CreatedBy)
                .Include(r => r.Supervisor)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District.Region.State)
                .Include(r => r.Community)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }



        [Permission("REGISTRATION POINTS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            return View();
        }

        [Permission("REGISTRATION POINTS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RcCreateViewModel vm)
        {
            var registrationCentre = new RegistrationCentre();
            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RcCreateViewModel, RegistrationCentre>();
            }).CreateMapper().Map(vm, registrationCentre);

            if (ModelState.IsValid)
            {
                registrationCentre.CreatedOn = DateTime.UtcNow;
                registrationCentre.CreatedById = User.GetUserId();
                await _genericService.AddAsync(registrationCentre);

                TempData["message"] = "Registration Point created successfully";
                return RedirectToAction(nameof(Index));
            }

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");

            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Where(i => i.Role.Name == "Supervisor").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);

            return View(vm);
        }


        [Permission("REGISTRATION POINTS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationCentre = await _context.RegistrationCentres.Include(i => i.District.Region).SingleOrDefaultAsync(i => i.Id == id);
            if (registrationCentre == null)
            {
                return NotFound();
            }
            var vm = new RcCreateViewModel();
            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RegistrationCentre, RcCreateViewModel>();
            }).CreateMapper().Map(registrationCentre, vm);

            var community = await _context.Communities.Where(i => i.Id == registrationCentre.CommunityId).FirstOrDefaultAsync();

            vm.StateId = registrationCentre.District.Region.StateId;
            vm.RegionId = registrationCentre.District.RegionId;
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.Id == vm.CommunityId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Include(x => x.RegistrationCentre).Where(i => i.Role.Name == "Supervisor" && i.RegistrationCentre.CommunityId == vm.CommunityId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");

            return View(vm);
        }

        [Permission("REGISTRATION POINTS:MODIFIER")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RcCreateViewModel vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var registrationCentre = await _context.RegistrationCentres.FindAsync(vm.Id);

                   var updateregistrationcentre = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<RcCreateViewModel, RegistrationCentre>();
                    }).CreateMapper().Map(vm, registrationCentre);


                    updateregistrationcentre.ModifiedOn = DateTime.UtcNow;
                    updateregistrationcentre.SupervisorId = vm.SupervisorId;
                    updateregistrationcentre.ModifiedById = User.GetUserId();

                    await _genericService.UpdateAsync(updateregistrationcentre);
                    TempData["message"] = "Registeration Point updated successfully";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await RegistrationCentreExists(vm.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators.Include(x=>x.RegistrationCentre).Where(i => i.Role.Name == "Supervisor" && i.RegistrationCentre.CommunityId==vm.CommunityId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.SupervisorId);
            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["RegionId"] = new SelectList(await _context.Regions.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.Id == vm.CommunityId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.CommunityId);

            return View(vm);
        }

        [Permission("REGISTRATION POINTS:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationCentre = await _context.RegistrationCentres
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registrationCentre == null)
            {
                return NotFound();
            }

            return View(registrationCentre);
        }





        [Permission("REGISTRATION POINTS:MODIFIER")]
        public async Task<IActionResult> Close(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationpoint = await _context.RegistrationPeriodCentres
                .Include(x => x.Centre.Community)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registrationpoint == null)
            {
                return NotFound();
            }

            return View();
        }

        [HttpPost]
        [Permission("REGISTRATION POINTS:MODIFIER")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(ClosePointViewModel vm, int id)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            var registrationPeriod = await _context.RegistrationPeriodCentres
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registrationPeriod == null)
            {
                return NotFound();
            }

            var registrationplan = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "RCS" && x.Code == "Closed").FirstOrDefaultAsync();
            registrationPeriod.StatusId = registrationplan.Id;
            await _genericService.UpdateAsync(registrationPeriod);
            TempData["Message"] = "Registration Point closed successfully";
            return RedirectToAction(nameof(Index));
        }


        [Permission("REGISTRATION POINTS:MODIFIER")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registrationCentre = await _context.RegistrationCentres.FindAsync(id);
            _context.RegistrationCentres.Remove(registrationCentre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> RegistrationCentreExists(int id)
        {
            return await _context.RegistrationCentres.AnyAsync(e => e.Id == id);
        }
    }
}
