using DbLocalizationProvider.Sync;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Mono.TextTemplating;
using Syncfusion.DocIO.DLS;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Numerics;
using USR.Business.Models;
using USR.ViewModels.Registration;
using static Syncfusion.XlsIO.Parser.Biff_Records.MsoDrawing.MsofbtDgg;

namespace USR.Web.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    [Permission("REGISTRATION PLANS:VIEW")]
    public class RegistrationPlansController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly ISelectHelperService _selectHelperService;
        private readonly IEmailService _emailService;

        public RegistrationPlansController(ApplicationDbContext context, GenericService genericService, ISelectHelperService selectHelperService, IEmailService emailService)
        {
            _context = context;
            _genericService = genericService;
            _selectHelperService = selectHelperService;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index(RegistrationPlanListVm vm)
        {
            Expression<Func<RegistrationPlanView, bool>> filter = i => true;
            if (!string.IsNullOrEmpty(vm.PlanName))
            {
                var soundexValue = SoundIndexFunctions.Soundex(vm.PlanName);
                filter = filter.And(i => SoundIndexFunctions.Soundex(i.Name) == soundexValue);
            }


            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, vm.DistrictId, null);
            ViewBag.PageSize = this.GetPager(vm.PageSize ?? 10);

            vm.RegistrationPlansWithQADates = await _context.RegistrationPlansView
                .Where(filter)
                .OrderByDescending(r => r.Id)
                .ToPagedListAsync(vm.Page ?? 1, vm.PageSize ?? 10);

            return View(vm);
        }

        // GET: Admin/RegistrationPeriods/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _context.RegistrationPlansView.FirstOrDefaultAsync(rp => rp.Id == id);
            if (plan == null) return NotFound();
            var activeClustersNo = await _context.Clusters.Where(i => i.Status.Code == "Active").CountAsync();

            var planClusters = await _context.RegistrationPlanClustersView.Where(i => i.RegistrationPlanId == plan.Id).ToListAsync();

            return View(new RegistrationPlanDetailsVm
            {
                RegistrationPlan = plan,
                ActiveClustersNo = activeClustersNo,
                PlanClusters = planClusters
            });
        }

        public async Task<ActionResult> RegistrationPlansPerformance(int id, RegistrationPlansPerformanceViewModel vm)
        {
            var pageSize = vm.PageSize ?? 20;
            var page = vm.Page ?? 1;

            vm.PlanPerformances = await _context.RegistrationPlanPerformances
                 .Include(r => r.CreatedBy)
                 .Include(r => r.ModifiedBy)
                 .Include(r => r.RegistrationPeriod)
                 .Where(r => r.RegistrationPeriodId == id)
                 .OrderByDescending(r => r.Id)
                 .ToPagedListAsync(page, pageSize);

            return View(vm);
        }

        public async Task<IActionResult> AddPlansPerformance(int id, RegistrationPlanPerformance vm)
        {
            vm.RegistrationPeriodId = id;

            var colorcodes = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ProductivityGroup").ToListAsync();

            ViewData["ColorCodesId"] = new SelectList(colorcodes, "Id", "Description");

            return View(vm);
        }

        [Permission("REGISTRATION PLANS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPlansPerformance(RegistrationPlanPerformance vm)
        {
            if (ModelState.IsValid)
            {
                vm.CreatedOn = DateTime.UtcNow;
                vm.CreatedById = User.GetUserId();
                vm.RegistrationPeriodId = vm.RegistrationPeriodId;
                vm.Id = 0;

                await _genericService.AddAsync(vm);
                TempData["Message"] = "Registration Plan performance created successfully";
                return RedirectToAction("RegistrationPlansPerformance", new { id = vm.RegistrationPeriodId });
            }
            return View(vm);
        }

        [Permission("REGISTRATION PLANS:ENTRY")]
        public async Task<IActionResult> Create()
        {
            var clusters = await _context.Clusters
                .OrderByDescending(i => i.Id)
                .Where(i => i.Status.Code == "Active")
                .ToListAsync();
            ViewData["ClusterIds"] = new MultiSelectList(clusters.Select(i => new { i.Id, i.ClusterName }).ToList(), "Id", "ClusterName");

            ViewData["PartnerId"] = await _context.Partners.Include(x => x.PartnerType)
               .Where(i => i.PartnerType.Code == "DATACOLLECTION")
               .Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            ViewData["QAPartnerId"] = await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "QUALITYASSURANCE")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            ViewData["ClusterStates"] = await _context.ClusterDistrictsView
                .Select(cd => new
                {
                    cd.ClusterId,
                    cd.StateId,
                    cd.StateName
                })
                .Distinct()
                .ToListAsync();

            return View(new CreateRegistrationPlanVm { AvailableClusters = clusters });
        }

        [Permission("REGISTRATION PLANS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRegistrationPlanVm vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var parameters = new
                    {
                        Name = vm.Name,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate,
                        ClustersJson = System.Text.Json.JsonSerializer.Serialize(vm.Clusters),
                        StatesJson = System.Text.Json.JsonSerializer.Serialize(vm.States),
                        UserId = User.GetUserId()
                    };
                    var res = await _genericService.QueryAsync<int>("CreateRegistrationPlan", parameters);
                    if (res.Code == 200)
                    {
                        TempData["Success"] = "Registration Plan created successfully";
                        return RedirectToAction(nameof(Details), new { id = res.Data });
                    }
                    else
                    {
                        TempData["Error"] = res.Msg;
                    }
                }
                vm.AvailableClusters = await _context.Clusters
                    .OrderByDescending(i => i.Id)
                    .Where(i => i.Status.Code == "Active")
                    .ToListAsync();
                ViewData["ClusterIds"] = new MultiSelectList(vm.AvailableClusters.Select(i => new { i.Id, i.ClusterName }).ToList(), "Id", "ClusterName", vm.ClusterIds);
                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(vm);
            }
        }

        [Permission("PLAN CLUSTERS:ENTRY")]
        public async Task<IActionResult> AddClusters(int id)
        {
            var registrationPlan = await _context.RegistrationPlans
                .Include(i => i.RegistrationPlanClusters)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (registrationPlan == null) return NotFound();
            ViewData["ClusterIds"] = new MultiSelectList(await _context.Clusters
                .Where(i => i.Status.Code == "Active")
                .Where(i => !registrationPlan.RegistrationPlanClusters.Select(rpc => rpc.ClusterId).Contains(i.Id))
                .Select(i => new { i.Id, i.ClusterName })
                .OrderByDescending(i => i.Id).ToListAsync(), "Id", "ClusterName");
            return View(new AddPlanClustersVm { RegistrationPlan = registrationPlan });
        }

        [Permission("PLAN CLUSTERS:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddClusters(int id, AddPlanClustersVm vm)
        {
            var registrationPlan = await _context.RegistrationPlans
                .Include(i => i.RegistrationPlanClusters)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (registrationPlan == null) return NotFound();
            foreach (var cluster in vm.Clusters)
            {
                if (cluster.StartDate >= cluster.EndDate)
                {
                    ModelState.AddModelError("", "Cluster start dates must be earlier than end dates");
                    break;
                }
                if (cluster.StartDate < registrationPlan.StartDate)
                {
                    ModelState.AddModelError("", $"Cluster start dates should be within overall plan dates ({registrationPlan.StartDate.ToString("dd/MM/yyyy")} - {registrationPlan.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
                else if (cluster.EndDate > registrationPlan.EndDate)
                {
                    ModelState.AddModelError("", $"Cluster end dates should be within overall plan dates ({registrationPlan.StartDate.ToString("dd/MM/yyyy")} - {registrationPlan.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
            }
            if (ModelState.IsValid)
            {
                var alreadyAddedClusters = registrationPlan.RegistrationPlanClusters.Select(i => i.ClusterId).ToList();
                vm.Clusters = vm.Clusters.Where(i => !alreadyAddedClusters.Contains(i.Id)).ToList();
                var activeStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "ClusterStatus" && i.Code == "Active")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                int clusterCount = 0;
                foreach (var cluster in vm.Clusters)
                {
                    clusterCount += 1;
                    var AddClusterPlan = await _genericService.QuerySingleOrDefaultAsync<IdNameCode>("AddPopulateClusterEnumerationAreas", new
                    {
                        PlanId = registrationPlan.Id,
                        CLusterId = cluster.Id,
                        StartDate = cluster.StartDate,
                        EndDate = cluster.EndDate,
                        StatusId = activeStatusId,
                        UserId = User.GetUserId()


                    });
                    if (AddClusterPlan.Code == 200 && AddClusterPlan.Data != null)
                    {
                        TempData["Message"] = $"{clusterCount} Cluster(s) added successfully";
                        
                    }
                }

            }
            return RedirectToAction(nameof(Details), new { id = registrationPlan.Id });
        }

        [Permission("PLAN STATES:ENTRY")]
        public async Task<IActionResult> AddPlanStates(int id, int? PlanClusterId)
        {
            var registrationPlan = await _context.RegistrationPlans
                .Include(i => i.RegistrationPlanClusters.Where(rpc => rpc.Id == PlanClusterId)).ThenInclude(i => i.Cluster)
                .FirstOrDefaultAsync(i => i.Id == id);
            var planCluster = registrationPlan.RegistrationPlanClusters.FirstOrDefault();
            if (registrationPlan == null) return NotFound();
            ViewData["PartnerId"] = await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            ViewData["QAPartnerId"] = await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "QUALITYASSURANCE")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            var existingPlanStates = await _context.RegistrationPlanStates
                .Where(rps => rps.RegistrationPlanId == id)
                .Select(rps => rps.StateId).ToListAsync();
            Expression<Func<RegistrationPlanCluster, bool>> filter = i => true;
            if (planCluster != null)
                filter = filter.And(i => i.Id == PlanClusterId);
            else
                filter = filter.And(rpc => rpc.RegistrationPlanId == id);

            var statesFromAssociatedClusters = await _context.RegistrationPlanClusters
                .Where(filter)
                .SelectMany(rpc => rpc.Cluster.ClusterCommunities)
                .Select(cc => cc.Community.District.Region.State)
                .Distinct().ToListAsync();
            ViewData["StateIds"] = new MultiSelectList(statesFromAssociatedClusters.Where(state => !existingPlanStates.Contains(state.Id))
                .Select(i => new { i.Id, i.Name })
                .ToList(), "Id", "Name");
            return View(new AddPlanStatesVm { RegistrationPlan = registrationPlan, ClusterName = (planCluster != null) ? planCluster.Cluster.ClusterName : null });
        }

        [Permission("PLAN STATES:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPlanStates(int id, AddPlanStatesVm vm)
        {
            var registrationPlan = await _context.RegistrationPlans.Include(i => i.RegistrationPlanStates).FirstOrDefaultAsync(i => i.Id == id);
            if (registrationPlan == null) return NotFound();
            var existingPlanStates = await _context.RegistrationPlanStates
                .Where(rps => rps.RegistrationPlanId == id)
                .Select(rps => rps.StateId).ToListAsync();
            var statesFromAssociatedClusters = await _context.RegistrationPlanClusters
                .Where(rpc => rpc.RegistrationPlanId == id)
                .SelectMany(rpc => rpc.Cluster.ClusterCommunities)
                .Select(cc => cc.Community.District.Region.State)
                .Distinct().ToListAsync();
            
            foreach (var state in vm.States)
            {
                if (state.StartDate >= state.EndDate)
                {
                    ModelState.AddModelError("", "State start dates must be earlier than end dates");
                    break;
                }
                if (state.StartDate < registrationPlan.StartDate)
                {
                    ModelState.AddModelError("", $"State start dates should be within overall registration plan dates ({registrationPlan.StartDate.ToString("dd/MM/yyyy")} - {registrationPlan.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
                else if (state.EndDate > registrationPlan.EndDate)
                {
                    ModelState.AddModelError("", $"State end dates should be within overall registration plan dates ({registrationPlan.StartDate.ToString("dd/MM/yyyy")} - {registrationPlan.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
            }
            var activeStatusId = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ClusterStatus" && i.Code == "Active")
                .Select(i => i.Id)
                .FirstOrDefaultAsync();
            if (ModelState.IsValid)
            {
                var alreadyAddedStateIds = registrationPlan.RegistrationPlanStates.Select(i => i.StateId).ToList();

                vm.States = vm.States.Where(i => !alreadyAddedStateIds.Contains(i.Id)).ToList();

                var statesToAdd = new List<RegistrationPlanState>();

                foreach (var state in vm.States)
                {
                    statesToAdd.Add(new RegistrationPlanState
                    {
                        RegistrationPlanId = registrationPlan.Id,
                        StateId = state.Id,
                        PartnerId = state.PartnerId,
                        QAPartnerId = state.QAPartnerId,
                        StartDate = state.StartDate,
                        EndDate = state.EndDate,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    });

                }

                await _genericService.AddRangeAsync(statesToAdd);

                //Call procedure to Generate all the districts and communities 

                var AddClusterPlan = await _genericService.QuerySingleOrDefaultAsync<IdNameCode>("AddStatePopulateClusterEnumerationAreas", new
                {
                    PlanId = registrationPlan.Id,
                    UserId = User.GetUserId()
                });



                TempData["Message"] = $"{statesToAdd.Count} Registration Plan State(s) added successfully";
                return RedirectToAction(nameof(States), new { id = registrationPlan.Id });
            }
            ViewData["StateIds"] = new MultiSelectList(statesFromAssociatedClusters.Where(state => !existingPlanStates.Contains(state.Id)).Select(i => new { i.Id, i.Name }).ToList(), "Id", "Name", vm.StateIds);
            ViewData["PartnerId"] = await _context.Partners.Include(x => x.PartnerType) .Where(i => i.PartnerType.Code == "DATACOLLECTION").Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            ViewData["QAPartnerId"] = await _context.Partners.Include(x => x.PartnerType).Where(i => i.PartnerType.Code == "QUALITYASSURANCE") .Select(i => new { i.Id, i.PartnerName }).ToListAsync();
            return View(new AddPlanStatesVm { RegistrationPlan = registrationPlan });
        }

        [Permission("PLAN CLUSTERS:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationPeriod = await _context.RegistrationPlans.FindAsync(id);
            if (registrationPeriod == null)
            {
                return NotFound();
            }
            return View(new EditRegistrationPlanVm
            {
                Name = registrationPeriod.Name,
                StartDate = registrationPeriod.StartDate,
                EndDate = registrationPeriod.EndDate,
                EffectiveDate = registrationPeriod.EffectiveDate
            });
        }

        // POST: Admin/RegistrationPeriods/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN CLUSTERS:MODIFIER")]
        public async Task<IActionResult> Edit(int id, EditRegistrationPlanVm vm)
        {
            var registrationPlan = await _context.RegistrationPlans.FindAsync(id);
            if (registrationPlan == null) return NotFound();
            bool hasError = false;
            if (registrationPlan.StartDate > registrationPlan.EndDate)
            {
                hasError = true;
                TempData["Info"] = "End date cannot be earlier than Start Date";
            }
            if (ModelState.IsValid && !hasError)
            {
                try
                {
                    new MapperConfiguration(cfg => cfg.CreateMap<EditRegistrationPlanVm, RegistrationPlan>()).CreateMapper().Map(vm, registrationPlan);
                    registrationPlan.ModifiedOn = DateTime.UtcNow;
                    registrationPlan.ModifiedById = User.GetUserId();
                    await _genericService.UpdateAsync(registrationPlan);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await RegistrationPeriodExists(registrationPlan.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["Message"] = "Registration Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            // ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails.Where(i => i.SystemCode.Code == "RCS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", registrationPlan.StatusId);
            return View(registrationPlan);
        }

        [Permission("REGISTRATION PLANS:CLOSE")]
        public async Task<IActionResult> Close(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registrationPeriod = await _context.RegistrationPlans
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registrationPeriod == null)
            {
                return NotFound();
            }

            var vm = new ClosePlanViewModel
            {
                RegistrationPlan = registrationPeriod,
                Registered = await _context.Households.CountAsync(i => i.TypeId == 1 && i.  RegistrationPlanId == id),
                PendingReview = await _context.Households.CountAsync(i => i.TypeId == 1 && i.RegistrationPlanId == id && i.Status.Code == "AR"),
            };
            return View(vm);
        }

        [HttpPost]
        [Permission("REGISTRATION PLANS:CLOSE")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(ClosePlanViewModel vm, int id)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            var registrationPeriod = await _context.RegistrationPlans
                .Include(i => i.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registrationPeriod == null)
            {
                return NotFound();
            }

            var registrationPlanState = await _context.EnumerationAreas
                .Where(e => e.StatusId == 3)
                .Join(
                    _context.RegistrationPlanDistricts,
                    ea => ea.RegistrationPlanDistrictId,
                    rpd => rpd.Id,
                    (ea, rpd) => new { ea, rpd }
                )
                .Join(
                    _context.RegistrationPlanStates,
                    combined => combined.rpd.RegistrationPlanStateId,
                    rps => rps.Id,
                    (combined, rps) => new { combined.ea, combined.rpd, rps }
                )
                .Where(result => result.rps.RegistrationPlanId == id)
                .Select(result => result.rps)
                .FirstOrDefaultAsync();

            //if (registrationPeriod != null)
            //{
            //    TempData["Error"] = "Plan cannot be closed as there are open registration areas in the plan.";
            //    return RedirectToAction(nameof(Index));
            //}
            //else
            //{

                var statuses = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "RCS" && (x.Code == "Closed" || x.Code == "Open")).ToListAsync();
                var statusToSet = registrationPeriod.Status.Code == "Open" ? "Closed" : "Open";

                registrationPeriod.StatusId = statuses.Where(i => i.Code == statusToSet).Select(i => i.Id).FirstOrDefault();
                registrationPeriod.ModifiedById = User.GetUserId();
                registrationPeriod.ModifiedOn = DateTime.UtcNow;
                registrationPeriod.Notes = vm.Notes;
                await _genericService.UpdateAsync(registrationPeriod);
                TempData["Message"] = $"Registration period {(statusToSet == "Closed" ? "closed" : "reopened")} successfully";
                return RedirectToAction(nameof(Index));
            //}
        }

        private async Task<bool> RegistrationPeriodExists(int id)
        {
            return await _context.RegistrationPlans.AnyAsync(e => e.Id == id);
        }

        public async Task<IActionResult> States(int? id, int? PlanClusterId)
        {
            if (id == null) return NotFound();
            var registrationPlan = await _context.RegistrationPlans
                .Include(i => i.RegistrationPlanClusters.Where(rpc => rpc.Id == PlanClusterId)).ThenInclude(i => i.Cluster)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (registrationPlan == null) return NotFound();
            if (PlanClusterId != null && registrationPlan.RegistrationPlanClusters.Count == 0)
                return NotFound();
            ViewData["RegistrationPlanName"] = registrationPlan.Name;
            ViewData["RegistrationPlanId"] = registrationPlan.Id;
            Expression<Func<RegistrationPlanState, bool>> filter = i => i.RegistrationPlanId == id;
            var accessLevel = User.GetAccessLevelId();
            var existingPlanStates = _context.RegistrationPlanClusters
                .Where(rpc => rpc.Id == PlanClusterId)
                .SelectMany(rpc => rpc.Cluster.ClusterCommunities)
                .Select(cc => cc.Community.District.Region.StateId)
                .Distinct();

            if (accessLevel.Equals("S"))
                filter = filter.And(i => i.StateId == User.GetStateId());
            else if (accessLevel.Equals("R"))
                filter = filter.And(i => i.State.Regions.Any(r => r.Id == User.GetUserRegionId()));
            else if (accessLevel.Equals("D"))
                filter = filter.And(i => i.State.Regions.Any(r => r.Districts.Any(d => d.Id == User.GetDistrictId())));
            int totalStatesInClusters;
            bool clusterLevel = false;
            if (PlanClusterId != null)
            {
                var query = _context.RegistrationPlanClusters
                    .Where(rpc => rpc.Id == PlanClusterId)
                    .SelectMany(rpc => rpc.Cluster.ClusterCommunities)
                    .Select(cc => cc.Community.District.Region.StateId)
                    .Distinct();
                filter = filter.And(i => query.Contains(i.StateId));
                totalStatesInClusters = await query.CountAsync();
                clusterLevel = true;
            }
            else
            {
                totalStatesInClusters = await _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == id)
                    .SelectMany(rpc => rpc.Cluster.ClusterCommunities)
                    .Select(cc => cc.Community.District.Region.StateId)
                    .Distinct().CountAsync();
            }
            ViewData["ClusterId"] = new SelectList(await _context.RegistrationPlanClusters
                .Where(rpc => rpc.RegistrationPlanId == id)
                .Select(i => new { i.Id, i.Cluster.ClusterName })
                .OrderByDescending(i => i.Id).ToListAsync(), "Id", "ClusterName", PlanClusterId);

            return View(new PlanStatesListVm
            {
                RegistrationPlanStatesWithQADates = await _context.RegistrationPlanStates
                    .Include(i => i.State)
                    .Include(i => i.Partner)
                    .Include(i => i.QAPartner)
                    .Include(i => i.Status)
                    .Include(i => i.CreatedBy)
                    .Where(filter)
                    .Select(rps => new RegistrationPlanStateVm
                    {
                        Id = rps.Id,
                        State = rps.State,
                        Partner = rps.Partner,
                        QAPartner = rps.QAPartner,
                        Status = rps.Status,
                        CreatedBy = rps.CreatedBy,
                        StartDate = rps.StartDate,
                        EndDate = rps.EndDate,

                        // QA Start: earliest EA QAStartDate under this state
                        QAStartDate = _context.EnumerationAreas
                            .Where(ea => ea.RegistrationPlanDistrict.RegistrationPlanStateId == rps.Id && ea.QAStartDate != null)
                            .Min(ea => (DateTime?)ea.QAStartDate),

                                        // QA End: add 10% of collection days
                                        QAEndDate = _context.EnumerationAreas
                            .Where(ea => ea.RegistrationPlanDistrict.RegistrationPlanStateId == rps.Id && ea.QAStartDate != null)
                            .Min(ea => (DateTime?)ea.QAStartDate) != null
                                ? _context.EnumerationAreas
                                    .Where(ea => ea.RegistrationPlanDistrict.RegistrationPlanStateId == rps.Id && ea.QAStartDate != null)
                                    .Min(ea => (DateTime?)ea.QAStartDate)
                                      .Value.AddDays(
                                          (int)Math.Ceiling(
                                              EF.Functions.DateDiffDay(rps.RegistrationPlan.StartDate, rps.RegistrationPlan.EndDate) * 0.1
                                          )
                                      )
                                : null
                                    })
                    .OrderByDescending(i => i.Id)
                    .ToListAsync(),
                TotalStatesInClusters = totalStatesInClusters,
                ClusterLevel = clusterLevel
            });
        }
        public async Task<IActionResult> Districts(int? id, RegistrationPlanDistrictsVm vm)
        {
            if (id == null) return NotFound();
            HttpContext.Session.SetString("sId", id.ToString());

            var planState = await _context.RegistrationPlanStates
                .Include(i => i.RegistrationPlan)
                .Include(i => i.State)
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync();
            if (planState == null) return NotFound();

            var page = vm.Page ?? 1;

            var pageSize = vm.PageSize ?? 10;

            vm.Plan = planState.RegistrationPlan;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.StateId = planState.StateId;

            //var stateIds = planStates.Select(ps => ps.StateId).ToList();

            Expression<Func<RegistrationPlanDistrictsView, bool>> filter = i => i.RegistrationPlanStateId == id;
            // Commented out access level control. Was denying QADMs display of districts
            //var accessLevel = User.GetAccessLevelId();

            //if (accessLevel.Equals("S"))
            //    vm.StateId = User.GetStateId();
            //if (accessLevel.Equals("R"))
            //{
            //    //vm.StateId = GetStateIdByRegionId(User.GetUserRegionId());
            //    vm.RegionId = User.GetUserRegionId();
            //}
            //if (accessLevel.Equals("D"))
            //{
            //    //vm.StateId = GetStateIdByDistrictId(User.GetDistrictId());
            //    vm.DistrictId = User.GetDistrictId();
            //}


            var userName = User.GetUserEmail();
            var userProfile = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(i => i.Email == userName);
            var roleName = userProfile.Role.NormalizedName;
            ViewBag.RoleName = roleName;

            if (vm.DistrictId != null)
            { 
                vm.RegistrationPlanDistricts = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanStateId == id)
                .Where(i => i.DistrictId == vm.DistrictId)
                .OrderByDescending(i => i.RegistrationPlanDistrictId)
                .ToPagedListAsync(page, pageSize);
            } else
            {
                vm.RegistrationPlanDistricts = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanStateId == id)
                .OrderByDescending(i => i.RegistrationPlanDistrictId)
                .ToPagedListAsync(page, pageSize);
            }

                var clustersInPlan = await _context.RegistrationPlanClusters
                .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId)
                .Select(rpc => rpc.ClusterId)
                .ToListAsync(); 


            if (vm.StateId != null)
            {
                vm.TotalDistrictsInClusterState = await _context.ClusterDistrictsView
                .Where(i => i.StateId == vm.StateId)
                .Where(i => clustersInPlan.Contains(i.ClusterId))
                .Select(i => i.DistrictId)
                .Distinct()
                .CountAsync();
               
                vm.AddedDistricts = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanStateId == id && i.StateId == vm.StateId)
                .Select(i => i.DistrictId)
                .Distinct().CountAsync();
            }
            else
            {
                vm.TotalDistrictsInClusters = await _context.ClusterDistrictsView
                    .Where(i => clustersInPlan.Contains(i.ClusterId))
                    .Where(i => i.StateId == vm.StateId)
                    .Select(i => i.DistrictId)
                    .Distinct()
                    .CountAsync();

                vm.AddedDistricts = await _context.RegistrationPlanDistrictsView
                    .Where(i => i.RegistrationPlanStateId == id)
                    .Where(i => i.StateId == vm.StateId)
                    .Select(i => i.DistrictId)
                    .Distinct().CountAsync();
            }
            ViewData = await _selectHelperService.setGeolocations(ViewData, vm.StateId, vm.RegionId, null, null);
            return View(vm);


        }

        [Permission("PLAN DISTRICTS:ENTRY")]
        public async Task<IActionResult> AddDistricts(int id) // RegistrationPlanStateId
        {
            var planState = await _context.RegistrationPlanStates
                .Include(i => i.RegistrationPlan)
                .Include(i => i.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planState == null) return NotFound();

            Expression<Func<ClusterCommunity, bool>> filter = x => true;
            var accessLevel = User.GetAccessLevelId();
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                if (User.GetStateId() != id)
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.District.Region.StateId == User.GetStateId());
            }
            else if (accessLevel.Equals("R"))
            {
                if (!await _context.Regions.AnyAsync(i => i.StateId == planState.StateId && i.Id == User.GetUserRegionId()))
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.District.RegionId == User.GetUserRegionId());
            }
            else if (accessLevel.Equals("D"))
            {
                if (!await _context.Districts.AnyAsync(i => i.Region.StateId == planState.StateId && i.Id == User.GetDistrictId()))
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.DistrictId == User.GetDistrictId());
            }

            ViewData["RegionId"] = new SelectList(await _context.ClusterCommunities
                .Where(i => i.Community.District.Region.StateId == planState.StateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(filter)
                .Select(i => new
                {
                    i.Community.District.Region.Id,
                    i.Community.District.Region.Name
                }).Distinct().ToListAsync(), "Id", "Name");
            var existingDistricts = _context.RegistrationPlanDistricts.Where(i => i.RegistrationPlanStateId == id).Select(i => i.DistrictId);
            var elligibleDistricts = await _context.ClusterCommunities
                .Where(i => i.Community.District.Region.StateId == planState.StateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !existingDistricts.Contains(i.Community.DistrictId))
                .Where(filter)
                .Include(i => i.Community.District.Region)
                .Select(i => i.Community.District).Distinct().ToListAsync();
            var elligibleRegions = elligibleDistricts.Select(i => new { i.RegionId, i.Region.Name }).Distinct().ToList();
            ViewData["RegionId"] = new SelectList(elligibleRegions, "RegionId", "Name");
            return View(new AddPlanDistrictsVm { RegistrationPlanState = planState });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:ENTRY")]
        public async Task<IActionResult> AddDistricts(int? id, AddPlanDistrictsVm vm)
        {
            var planState = await _context.RegistrationPlanStates
                .Include(i => i.RegistrationPlan)
                .Include(i => i.State)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planState == null) return NotFound();
            vm.RegistrationPlanState = planState;
            Expression<Func<ClusterCommunity, bool>> filter = x => true;
            var accessLevel = User.GetAccessLevelId();
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                if (User.GetStateId() != id)
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.District.Region.StateId == User.GetStateId());
            }
            else if (accessLevel.Equals("R"))
            {
                if (!await _context.Regions.AnyAsync(i => i.StateId == planState.StateId && i.Id == User.GetUserRegionId()))
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.District.RegionId == User.GetUserRegionId());
            }
            else if (accessLevel.Equals("D"))
            {
                if (!await _context.Districts.AnyAsync(i => i.Region.StateId == planState.StateId && i.Id == User.GetDistrictId()))
                {
                    TempData["Error"] = "You don't have permission to add a district to this state";
                    return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
                }
                filter = filter.And(i => i.Community.DistrictId == User.GetDistrictId());
            }
            // Ensure they can only add unadded districts
            var existingDistricts = _context.RegistrationPlanDistricts.Where(i => i.RegistrationPlanStateId == id).Select(i => i.DistrictId);
            vm.DistrictIds = await _context.ClusterCommunities
                .Include(i => i.Community.District.Region)
                .Where(i => i.Community.District.Region.StateId == planState.StateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(filter)
                .Where(i => !existingDistricts.Contains(i.Community.DistrictId))
                .Where(i => vm.DistrictIds.Contains(i.Community.DistrictId))
                .Select(i => i.Community.DistrictId).Distinct().ToListAsync();
            vm.Districts = vm.Districts.Where(i => vm.DistrictIds.Contains(i.Id)).ToList();
            foreach (var district in vm.Districts)
            {
                if (district.StartDate >= district.EndDate)
                {
                    ModelState.AddModelError("", "District start dates must be earlier than end dates");
                    break;
                }
                if (district.StartDate < planState.StartDate)
                {
                    ModelState.AddModelError("", $"District start dates should be within state plan dates ({planState.StartDate.ToString("dd/MM/yyyy")} - {planState.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
                else if (district.EndDate > district.EndDate)
                {
                    ModelState.AddModelError("", $"District end dates should be within state plan dates ({planState.StartDate.ToString("dd/MM/yyyy")} - {planState.EndDate.ToString("dd/MM/yyyy")})");
                    break;
                }
            }

            if (ModelState.IsValid)
            {
                var activeStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "ClusterStatus" && i.Code == "Active")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                var districtsToAdd = new List<RegistrationPlanDistrict>();
                foreach (var district in vm.Districts)
                {
                    districtsToAdd.Add(new RegistrationPlanDistrict
                    {
                        DistrictId = district.Id,
                        RegistrationPlanStateId = planState.Id,
                        StartDate = district.StartDate,
                        EndDate = district.EndDate,
                        StatusId = activeStatusId,
                        CreatedById = User.GetUserId(),
                        CreatedOn = DateTime.Now
                    });
                }
                await _genericService.AddRangeAsync(districtsToAdd);
                TempData["Success"] = $"{districtsToAdd.Count} District(s) added successfully";
                return RedirectToAction(nameof(Districts), new { id = planState.RegistrationPlanId });
            }
            var elligibleDistricts = await _context.ClusterCommunities
                .Include(i => i.Community.District.Region)
                .Where(i => i.Community.District.Region.StateId == planState.StateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(filter)
                .Where(i => !existingDistricts.Contains(i.Community.DistrictId))
                .Select(i => i.Community.District).Distinct().ToListAsync();
            ViewData["RegionId"] = new SelectList(elligibleDistricts
                .Select(i => new { i.RegionId, i.Region.Name }).ToList(), "RegionId", "Name", vm.RegionId);
            if (vm.RegionId != null)
                ViewData["DistrictIds"] = new MultiSelectList(elligibleDistricts
                    .Where(i => i.RegionId == vm.RegionId)
                    .Select(i => new { i.Id, i.Name }).ToList(), "Id", "Name", vm.DistrictIds);
            return View(vm);
        }

        [HttpGet]
        [Route("Registration/RegistrationPlan/GetAddablePlanDistricts/{planStateId}/{regionId}/{accessLevel}")]
        public async Task<JsonResult> GetAddablePlanDistricts(int planStateId, int regionId, string accessLevel)
        {
            if (regionId < 1 || planStateId < 1) return Json(new { });
            var planState = await _context.RegistrationPlanStates
                .Include(i => i.RegistrationPlan)
                .Include(i => i.State)
                .FirstOrDefaultAsync(i => i.Id == planStateId);
            if (planState == null) return Json(new { });
            Expression<Func<ClusterCommunity, bool>> filter = x => x.Community.District.RegionId == regionId;
            ViewData["UserAccessLevel"] = accessLevel;
            if (accessLevel.Equals("S"))
            {
                if (User.GetStateId() != planStateId) return Json(new { });
                filter = filter.And(i => i.Community.District.Region.StateId == User.GetStateId());
            }
            else if (accessLevel.Equals("R"))
            {
                if (!await _context.Regions.AnyAsync(i => i.StateId == planState.StateId && i.Id == User.GetUserRegionId()))
                    return Json(new { });
                filter = filter.And(i => i.Community.District.RegionId == User.GetUserRegionId());
            }
            else if (accessLevel.Equals("D"))
            {
                if (!await _context.Districts.AnyAsync(i => i.Region.StateId == planState.StateId && i.Id == User.GetDistrictId()))
                    return Json(new { });
                filter = filter.And(i => i.Community.DistrictId == User.GetDistrictId());
            }
            var existingDistricts = _context.RegistrationPlanDistricts.Where(i => i.RegistrationPlanStateId == planStateId).Select(i => i.DistrictId);
            var eligibleDistricts = await _context.ClusterCommunities
                .Where(i => i.Community.District.Region.StateId == planState.StateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == planState.RegistrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(i => !existingDistricts.Contains(i.Community.DistrictId))
                .Where(filter)
                .Include(i => i.Community.District.Region)
                .Select(i => new { id = i.Community.DistrictId, name = i.Community.District.Name }).Distinct().ToListAsync();
            return Json(eligibleDistricts);
        }

        [HttpGet]
        [Route("Registration/RegistrationPlan/GetPlanRegions/{registrationPlanId}/{stateId}/{accessLevel?}")]
        public async Task<JsonResult> GetPlanRegions(int stateId, int registrationPlanId, string accessLevel)
        {
            if (stateId < 1 || registrationPlanId < 1) return Json(new { });
            if (accessLevel.Equals("S") && stateId != User.GetStateId())
                return Json(new { });
            Expression<Func<ClusterCommunity, bool>> filter = i => true;
            if (accessLevel.Equals("R"))
                filter = filter.And(i => i.Community.District.RegionId == User.GetUserRegionId());
            if (accessLevel.Equals("D"))
                filter = filter.And(i => i.Community.DistrictId == User.GetDistrictId());
            var elligibleRegions = await _context.ClusterCommunities
                .Where(i => i.Community.District.Region.StateId == stateId)
                .Where(i => _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == registrationPlanId && rpc.Status.Code == "Active")
                    .Select(rpc => rpc.ClusterId).Contains(i.ClusterId))
                .Where(filter)
                .Select(i => new
                {
                    id = i.Community.District.Region.Id,
                    name = i.Community.District.Region.Name
                }).Distinct().ToListAsync();
            return Json(elligibleRegions);
        }

        [Permission("PLAN CLUSTERS:MODIFIER")]
        public async Task<IActionResult> EditPlanCluster(int id)
        {
            var planCluster = await _context.RegistrationPlanClusters
                .Include(i => i.Cluster)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planCluster == null) return NotFound();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planCluster.StatusId);
            var vm = new EditPlanClusterVm { RegistrationPlanCluster = planCluster };
            new MapperConfiguration(cfg => cfg.CreateMap<RegistrationPlanCluster, EditPlanClusterVm>()).CreateMapper().Map(planCluster, vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN CLUSTERS:MODIFIER")]
        public async Task<IActionResult> EditPlanCluster(int id, EditPlanClusterVm vm)
        {
            var planCluster = await _context.RegistrationPlanClusters
                .Include(i => i.RegistrationPlan)
                .Include(i => i.Cluster)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planCluster == null) return NotFound();
            if (vm.StartDate > vm.EndDate)
                ModelState.AddModelError("", "Cluster start dates must be earlier than end dates");
            if (vm.StartDate < planCluster.RegistrationPlan.StartDate)
                ModelState.AddModelError("", $"Cluster start dates should be within overall plan dates ({planCluster.RegistrationPlan.StartDate.ToString("dd/MM/yyyy")} - {planCluster.RegistrationPlan.EndDate.ToString("dd/MM/yyyy")})");
            else if (vm.EndDate > planCluster.RegistrationPlan.EndDate)
                ModelState.AddModelError("", $"Cluster end dates should be within overall plan dates ({planCluster.RegistrationPlan.StartDate.ToString("dd/MM/yyyy")} - {planCluster.RegistrationPlan.EndDate.ToString("dd/MM/yyyy")})");

            if (ModelState.IsValid)
            {
                new MapperConfiguration(cfg => cfg.CreateMap<EditPlanClusterVm, RegistrationPlanCluster>()).CreateMapper().Map(vm, planCluster);
                await _genericService.UpdateAsync(planCluster);
                TempData["Success"] = "Registration Plan Cluster updated successfully";
                return RedirectToAction(nameof(Details), new { id = planCluster.RegistrationPlanId });
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planCluster.StatusId);
            vm.RegistrationPlanCluster = planCluster;
            return View(vm);
        }

        [Permission("PLAN STATES:MODIFIER")]
        public async Task<IActionResult> EditPlanState(int id)
        {
            var planState = await _context.RegistrationPlanStates
                .Include(i => i.State)
                .Include(i => i.Partner)
                .Include(i => i.QAPartner)
                .Include(i => i.Status)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planState == null) return NotFound();
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", planState.PartnerId);
            ViewData["QAPartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "QUALITYASSURANCE")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", planState.QAPartnerId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planState.StatusId);
            var vm = new MapperConfiguration(cfg => cfg.CreateMap<RegistrationPlanState, EditPlanStateVm>()).CreateMapper().Map<EditPlanStateVm>(planState);
            vm.RegistrationPlanState = planState;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN STATES:MODIFIER")]
        public async Task<IActionResult> EditPlanState(int id, EditPlanStateVm vm)
        {
            var planState = await _context.RegistrationPlanStates.Include(i => i.RegistrationPlan).FirstOrDefaultAsync(i => i.Id == id);
            if (planState == null) return NotFound();
            vm.RegistrationPlanState = planState;
            if (vm.StartDate > vm.EndDate)
                ModelState.AddModelError("", "State start dates must be earlier than end dates");
            if (vm.StartDate < planState.RegistrationPlan.StartDate)
                ModelState.AddModelError("", $"State start dates should be within overall registration plan dates ({planState.RegistrationPlan.StartDate.ToString("dd/MM/yyyy")} - {planState.RegistrationPlan.EndDate.ToString("dd/MM/yyyy")})");
            if (vm.EndDate > planState.RegistrationPlan.EndDate)
                ModelState.AddModelError("", $"State end dates should be within overall registration plan dates ({planState.RegistrationPlan.StartDate.ToString("dd/MM/yyyy")} - {planState.RegistrationPlan.EndDate.ToString("dd/MM/yyyy")})");
            if (ModelState.IsValid)
            {
                var partnerChanged = false;
                var QaPartnerChanged = false;
                if (vm.PartnerId != planState.PartnerId) partnerChanged = true;
                if (vm.QAPartnerId != planState.QAPartnerId) QaPartnerChanged = true;
                new MapperConfiguration(cfg => cfg.CreateMap<EditPlanStateVm, RegistrationPlanState>()).CreateMapper().Map(vm, planState);
                await _genericService.UpdateAsync(planState);
                TempData["Success"] = "Registration Plan State updated successfully";
                var unassignedStatus = await _context.SystemCodeDetailView
                        .Where(i => i.ParentCode == "AssignedStatus" && i.Code == "Unassigned")
                        .Select(i => i.Id).FirstOrDefaultAsync();
                if (partnerChanged)
                {
                    await _context.EnumerationAreas
                        .Where(e => e.RegistrationPlanDistrict.RegistrationPlanStateId == planState.Id)
                        .ExecuteUpdateAsync(e => e.SetProperty(x => x.PartnerId, vm.PartnerId));
                    // Unassign data collection teams from EA
                    await _context.EnumerationTeamAreas
                        .Where(e => e.EnumerationArea.RegistrationPlanDistrict.RegistrationPlanStateId == planState.Id)
                        .Where(e => e.Status.Code == "Assigned" && e.EnumerationTeam.Partner.PartnerType.Code == "DATACOLLECTION")
                        .ExecuteUpdateAsync(e => e.SetProperty(x => x.StatusId, unassignedStatus));
                }
                if (vm.QAPartnerId != null)
                {
                    await _context.EnumerationAreas
                        .Where(e => e.RegistrationPlanDistrict.RegistrationPlanStateId == planState.Id)
                        .ExecuteUpdateAsync(e => e.SetProperty(x => x.QAPartnerId, vm.QAPartnerId));
                    // Unassign QA teams from EA
                    await _context.EnumerationTeamAreas
                        .Where(e => e.EnumerationArea.RegistrationPlanDistrict.RegistrationPlanStateId == planState.Id)
                        .Where(e => e.Status.Code == "Assigned" && e.EnumerationTeam.Partner.PartnerType.Code == "QUALITYASSURANCE")
                        .ExecuteUpdateAsync(e => e.SetProperty(x => x.StatusId, unassignedStatus));
                    // TODO unassign households of outgoing QA firm team members
                }
                return RedirectToAction(nameof(States), new { id = planState.RegistrationPlanId });
            }
            ViewData["PartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            ViewData["QAPartnerId"] = new SelectList(await _context.Partners.Include(x => x.PartnerType)
                .Where(i => i.PartnerType.Code == "QUALITYASSURANCE")
                .Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.QAPartnerId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            return View(vm);
        }

        [Permission("PLAN DISTRICTS:MODIFIER")]
        public async Task<IActionResult> EditPlanDistrict(int id)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.Approval)
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.StatusId);

            var planPopulation = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanDistrictId == id) // Filter by DistrictId
                .Select(i => i.TotalPopulation) // Select the TotalPopulation
                .FirstOrDefaultAsync();
            ViewData["planPopulation"] = planPopulation;

            var vm = new EditPlanDistrictVm { RegistrationPlanDistrict = planDistrict };
            new MapperConfiguration(cfg => cfg.CreateMap<RegistrationPlanDistrict, EditPlanDistrictVm>()).CreateMapper().Map(planDistrict, vm);
            var isInitialPlan = planDistrict.StartDate == null;
            if (!isInitialPlan)
            {
                vm.ProposedStartDate = planDistrict.StartDate;
                vm.ProposedEndDate = planDistrict.EndDate;
                vm.ProposedHouseholdPopulation = planDistrict.HouseholdPopulation;
            }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:MODIFIER")]
        public async Task<IActionResult> EditPlanDistrict(int id, EditPlanDistrictVm vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.Approval)
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var pendingPlanChange = await _context.DistrictPlanChanges
                .Where(i => i.RegistrationPlanDistrictId == id)
                .Where(i => i.ApprovalStatus.Code == "Pending Approval")
                .AnyAsync();
            if (pendingPlanChange)
            {
                TempData["Error"] = "There is a pending plan change request. Ask the Ops manager, specialist or FMS liaison to review it first";
                return RedirectToAction("Districts", new { id = planDistrict.RegistrationPlanStateId });
            }
            var isInitialPlan = planDistrict.StartDate == null;
            if (ModelState.IsValid)
            {
                if (isInitialPlan)
                {
                    planDistrict.ApprovalId = null; // No approval necessary for initial plan
                    planDistrict.StartDate = vm.StartDate;
                    planDistrict.EndDate = vm.EndDate;
                    planDistrict.HouseholdPopulation = vm.HouseholdPopulation;
                }
                else
                {
                    var planChange = new DistrictPlanChange
                    {
                        RegistrationPlanDistrictId = planDistrict.Id,
                        StartDate = vm.ProposedStartDate.Value,
                        EndDate = vm.ProposedEndDate.Value,
                        HouseholdPopulation = vm.ProposedHouseholdPopulation.Value,
                        ApprovalStatusId = await _context.SystemCodeDetailView
                            .Where(i => i.ParentCode == "PlanStatus" && i.Code == "Pending Approval")
                            .Select(i => i.Id)
                            .FirstOrDefaultAsync(),
                        Comments = vm.Comments
                    };
                    await _genericService.AddAsync(planChange);
                }
                planDistrict.StatusId = vm.StatusId;

                await _genericService.UpdateAsync(planDistrict);
                TempData["Success"] = isInitialPlan ? "District Plan updated successfully" : "District Plan change saved successfully, awaiting approval";
                return RedirectToAction(nameof(Districts), new { id = planDistrict.RegistrationPlanState.Id });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }

        [Permission("PLAN DISTRICTS:APPROVE")]
        public async Task<IActionResult> ApprovePlanDistrict(int id)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var pendingPlanChange = await _context.DistrictPlanChanges
                .Where(i => i.RegistrationPlanDistrictId == id)
                .Where(i => i.ApprovalStatus.Code == "Pending Approval")
                .FirstOrDefaultAsync();
            if (pendingPlanChange == null)
            {
                TempData["Error"] = "The plan district has no pending change to approve";
                return RedirectToAction("Districts", new { id = planDistrict.RegistrationPlanStateId });
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.StatusId);

            ViewData["ApprovalId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PlanStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.ApprovalId);

            var planPopulation = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanDistrictId == id) // Filter by DistrictId
                .Select(i => i.TotalPopulation) // Select the TotalPopulation
                .FirstOrDefaultAsync();
            ViewData["planPopulation"] = planPopulation;

            var vm = new ApprovePlanDistrictVm {
                RegistrationPlanDistrict = planDistrict,
                DistrictPlanChange = pendingPlanChange
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:MODIFIER")]
        public async Task<IActionResult> ApprovePlanDistrict(int id, ApprovePlanDistrictVm vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            var pendingPlanChange = await _context.DistrictPlanChanges
                .Where(i => i.RegistrationPlanDistrictId == id)
                .Where(i => i.ApprovalStatus.Code == "Pending Approval")
                .FirstOrDefaultAsync();
            if (pendingPlanChange == null)
            {
                TempData["Error"] = "The plan district has no pending change to approve";
                return RedirectToAction("Districts", new { id = planDistrict.RegistrationPlanStateId });
            }
            if (ModelState.IsValid)
            {
                var approvedStatusId = await _context.SystemCodeDetailView
                    .Where(i => i.ParentCode == "PlanStatus" && i.Code == "Approved")
                    .Select(i => i.Id)
                    .FirstOrDefaultAsync();
                pendingPlanChange.ApprovalStatusId = vm.ApprovalId;
                pendingPlanChange.ApprovedById = User.GetUserId();
                pendingPlanChange.ApprovedOn = DateTime.Now;
                pendingPlanChange.ApprovalRemarks = vm.Comments;
                if (vm.ApprovalId == approvedStatusId)
                {
                    planDistrict.StartDate = pendingPlanChange.StartDate;
                    planDistrict.EndDate = pendingPlanChange.EndDate;
                    planDistrict.HouseholdPopulation = pendingPlanChange.HouseholdPopulation;
                    TempData["Success"] = "Plan District Approved successfully";
                }
                else
                    TempData["Success"] = "Plan District Approval Status Updated";
                await _context.SaveChangesAsync();
                // Send email to district manager informing them of the approval decision

                return RedirectToAction(nameof(Districts), new { id = planDistrict.RegistrationPlanState.Id });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            ViewData["ApprovalId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PlanStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }



        [Permission("PLAN DISTRICTS:APPROVE")]
        public async Task<IActionResult> RequestPlanChangeDistrict(int id)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.StatusId);

            ViewData["ApprovalId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PlanStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.ApprovalId);

            var planPopulation = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanDistrictId == id) // Filter by DistrictId
                .Select(i => i.TotalPopulation) // Select the TotalPopulation
                .FirstOrDefaultAsync();
            ViewData["planPopulation"] = planPopulation;

            var vm = new ApprovePlanDistrictVm { RegistrationPlanDistrict = planDistrict };
            new MapperConfiguration(cfg => cfg.CreateMap<RegistrationPlanDistrict, ApprovePlanDistrictVm>()).CreateMapper().Map(planDistrict, vm);
            vm.Comments = "";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:MODIFIER")]
        public async Task<IActionResult> RequestPlanChangeDistrict(int id, ApprovePlanDistrictVm vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            if (ModelState.IsValid)
            {
                var users = await (from user in _context.Users
                join role in _context.Roles on user.RoleId equals role.Id
                where user.DistrictId == planDistrict.DistrictId
                && role.NormalizedName == "DATA COLLECTION FIRM DISTRICT MANAGER"
                select new
                {
                    User = user,
                    Role = role,
                    Email = user.Email
                }).ToListAsync();


                foreach (var user in users)
                {
                    if (!string.IsNullOrEmpty(user.Email)) // Ensure the email is not null or empty
                    {
                        await _emailService.SendEmailAsync(user.Email, "Plan Request Change", $"Please refer to the following:" + vm.Comments);

                    }
                }

             
                TempData["Success"] = "Plan change request email sent!";
                return RedirectToAction(nameof(Districts), new { id = planDistrict.RegistrationPlanState.Id });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            ViewData["ApprovalId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "PlanStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }


        [Permission("PLAN DISTRICTS:MODIFIER QA")]
        public async Task<IActionResult> EditQAPlanDistrict(int id)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", planDistrict.StatusId);

            var planPopulation = await _context.RegistrationPlanDistrictsView
                .Where(i => i.RegistrationPlanDistrictId == id) // Filter by DistrictId
                .Select(i => i.TotalPopulation) // Select the TotalPopulation
                .FirstOrDefaultAsync();
            ViewData["planPopulation"] = planPopulation;

            var vm = new EditQAPlanDistrictVm { RegistrationPlanDistrict = planDistrict };
            if (planDistrict.QAStartDate != null)
            {
                vm.ProposedQAStartDate = planDistrict.QAStartDate;
                vm.ProposedQAEndDate = planDistrict.QAEndDate;
            }
            new MapperConfiguration(cfg => cfg.CreateMap<RegistrationPlanDistrict, EditQAPlanDistrictVm>()).CreateMapper().Map(planDistrict, vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("PLAN DISTRICTS:MODIFIER")]
        public async Task<IActionResult> EditQAPlanDistrict(int id, EditQAPlanDistrictVm vm)
        {
            var planDistrict = await _context.RegistrationPlanDistricts
                .Include(i => i.RegistrationPlanState.RegistrationPlan)
                .Include(i => i.District)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (planDistrict == null) return NotFound();

            if (vm.EndDate < vm.QAStartDate)
            {
                ModelState.AddModelError("QAStartDate", "Quality Assurance Start date cannot be earler than Enumeration Area End Date");
                TempData["Error"] = "Quality Assurance Start date cannot be earler than Enumeration Area End Date";
            }

            if (vm.QAEndDate < vm.QAStartDate)
            {
                ModelState.AddModelError("QAStartDate", "QA end date cannot be earler than QA Start Date");
                TempData["Error"] = "Quality Assurance end date cannot be earler than Quality Assurance Start Date";
            }


            if (ModelState.IsValid)
            {
                new MapperConfiguration(cfg => cfg.CreateMap<EditQAPlanDistrictVm, RegistrationPlanDistrict>()).CreateMapper().Map(vm, planDistrict);
                await _genericService.UpdateAsync(planDistrict);
                TempData["Success"] = "Plan District Quality Assurance updated successfully";
                return RedirectToAction(nameof(Districts), new { id = planDistrict.RegistrationPlanState.Id });
            }
            vm.RegistrationPlanDistrict = planDistrict;
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetails
                .Where(i => i.SystemCode.Code == "ClusterStatus")
                .Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

            return View(vm);
        }


        // Cluster communities in any
        private IQueryable<RegistrationPlanCluster> getPlanClusterActiveClusters (int RegistrationPlanId)
        {
            return _context.RegistrationPlanClusters
                    .Where(rpc => rpc.RegistrationPlanId == RegistrationPlanId && rpc.Status.Code == "Active");
        }

        public int GetStateIdByDistrictId(int? districtId)
        {
            return (int)_context.Districts
                .Where(d => d.Id == districtId)
                .Select(d => d.Region.StateId)
                .FirstOrDefault();
        }

        public int GetStateIdByRegionId(int? regionId)
        {

            return (int)_context.Regions
                .Where(d => d.Id == regionId)
                .Select(d => d.StateId)
                .FirstOrDefault();

        }
    }
}
