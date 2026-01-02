
using USR.Services;
using USR.ViewModels.Reports;
using USR.ViewModels.Reports.Grievances;

namespace USR.Web.Areas.Reports.Controllers {
    [Authorize]
    [Area("Reports")]
    [Permission("REPORTS:GRIEVANCES")]
    public class GrievancesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IConfiguration _config;
       private readonly IExportService _exportService;

        public GrievancesController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, IExportService exportService)
        {
            _context = context;
            _genericService = genericService;
            _config = configuration;
            _exportService = exportService;
        }
        public async Task<IActionResult> Index(GrievancesListViewModel vm, int Id)
        {
            vm.ReportTypeId ??= 2;
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["AdmissibilityId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Admissibility").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.GrievanceCategoryId);
            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans.Include(x => x.Status).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPlanId);
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "GRC").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewData["Title"] = "Grievances Report";
            ViewData["ChartTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "CT").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description", vm.ChartTypeId);

            ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 2, Name = "Summary" }, new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);

            var accessLevel = User.GetAccessLevelId();
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new MultiSelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateIds);

            if (accessLevel.Equals("S"))
            {
                vm.StateIds = new List<int> { User.GetStateId() ?? 0 };
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionIds = new List<int> { User.GetUserRegionId() ?? 0 };
                vm.StateIds = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select(r => r.StateId ?? 0).ToListAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictIds = new List<int> { User.GetDistrictId() ?? 0 };
                vm.RegionIds = await _context.Districts.Where(d => vm.DistrictIds.Contains(d.Id)).Select(d => d.RegionId ?? 0).ToListAsync();
                vm.StateIds = await _context.Regions.Where(r => vm.RegionIds.Contains(r.Id)).Select(r => r.StateId ?? 0).ToListAsync();
            }

            if (vm.StateIds != null && vm.StateIds.Count > 0)
            {
                ViewData["DistrictId"] = new MultiSelectList(await _context.Districts
                    .Where(i => vm.StateIds.Contains(i.Region.StateId ?? 0) && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.DistrictIds);
            }


            if (vm.ReportTypeId != null)
            {
                var parameterList = new {
                    StateIds = JsonConvert.SerializeObject(vm.StateIds),
                    DistrictIds = JsonConvert.SerializeObject(vm.DistrictIds),
                    RegistrationPlanId = vm.RegistrationPlanId,
                    StatusId = vm.StatusId,
                    SexId = vm.SexId,
                    AdmissibilityId = vm.AdmissibilityId
                };

                if (vm.ReportTypeId == 1) {
                    var rs = await _genericService.QueryAsync<Detailed>("GetGrievancesDetails", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                        
                }
                else
                {
                    var rs = await _genericService.QueryAsync<Summary>("GetGrievancesSummary", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    }
                    else
                   {
                        TempData["Error"] = rs.Msg;

                    }
                        
                }

                ViewData["Title"] = vm.ReportTypeId == 1 ? "Detailed Grievances Report" : "Summary Grievances Report";
            }

            return View(vm);
        }

        public async Task<IActionResult> Additional (USR.ViewModels.Grievances.GrievancesListViewModel vm)
        {
            Expression<Func<Grievance, bool>> filter = x => true;

            var userId = User.GetUserId();

            var userRoleId = await _context.Users.Where(c => c.Id == userId).Select(c => c.RoleId).FirstOrDefaultAsync();

            var nationalRoleId = await _context.Roles.Where(c => c.Name == "GRM Officer (National Level)").Select(c => c.Id).FirstOrDefaultAsync();

            var _allocatedTasks = await _context.GrievanceActions.Where(c => c.AllocatedToId == userId).Select(c => c.GrievanceId).ToListAsync();

            /*Limit to cases allocated to user*/
            if (userRoleId == nationalRoleId)
                filter = filter.And(c => c.ApprovedById != null && c.RejectionReasonId == null && _allocatedTasks.Contains(c.Id));

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var districts = _context.Districts.AsQueryable();
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                districts = districts.Where(i => i.Region.StateId == User.GetStateId());
                filter = filter.And(i => i.District.Region.StateId == User.GetStateId());
            }
            if (accessLevel.Equals("R"))
            {
                filter = filter.And(i => i.District.RegionId == User.GetUserRegionId());
                districts = districts.Where(i => i.RegionId == User.GetUserRegionId());
            }
            if (accessLevel.Equals("D"))
            {
                filter = filter.And(i => i.DistrictId == User.GetDistrictId());
                districts = districts.Where(i => i.Id == User.GetDistrictId());
            }


            ViewData["DistrictId"] = new SelectList(districts, "Id", "Name", vm.DistrictId);
            ViewData["GrievanceCategoryId"] = new SelectList(_context.GrievanceCategories, "Id", "Name", vm.GrievanceCategoryId);
            ViewData["GrievanceCommunicationModeId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "GrievanceCommunicationModes"), "Id", "Description", vm.GrievanceCommunicationModeId);
            ViewData["SexId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex"), "Id", "Description", vm.SexId);
            ViewData["StatusId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "GRC"), "Id", "Description", vm.StatusId);
            ViewData["GrievanceStatusId"] = new SelectList(_context.SystemCodeDetailView.Where(i => i.ParentCode == "Grievance Status"), "Id", "Description", vm.GrievanceStatusId);

            if (!string.IsNullOrEmpty(vm.ReceiverName))
                filter = filter.And(i => i.ReceiverName.ToLower().Contains(vm.ReceiverName.ToLower()));

            if (!string.IsNullOrEmpty(vm.ReceiverAddress))
                filter = filter.And(i => i.ReceiverAddress.ToLower().Contains(vm.ReceiverAddress.ToLower()));

            if (!string.IsNullOrEmpty(vm.ReceiverTelephone))
                filter = filter.And(i => i.ReceiverTelephone.Contains(vm.ReceiverTelephone));

            if (!string.IsNullOrEmpty(vm.GrievanceNumber))
                filter = filter.And(i => i.GrievanceNumber.Contains(vm.GrievanceNumber));

            if (!string.IsNullOrEmpty(vm.NationalId))
                filter = filter.And(i => i.NationalId.Contains(vm.NationalId));

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }
            if (vm.GrievanceCategoryId != null)
            {
                filter = filter.And(i => i.GrievanceCategoryId == vm.GrievanceCategoryId);
            }
            if (vm.GrievanceCommunicationModeId != null)
            {
                filter = filter.And(i => i.GrievanceCommunicationModeId == vm.GrievanceCommunicationModeId);
            }


            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }


            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            if (vm.GrievanceStatusId != null)
            {
                filter = filter.And(i => i.GrievanceStatusId == vm.GrievanceStatusId);
            }

            if (vm.IsHousehold == 1)
            {
                filter = filter.And(i => i.Household == null);
            }
            else if (vm.IsHousehold == 2)
            {
                filter = filter.And(i => i.Household != null);
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            if (vm.SexId == 1)
            {
                filter = filter.And(i => string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else if (vm.SexId == 2)
            {
                filter = filter.And(i => !string.IsNullOrWhiteSpace(i.CreatedById));
            }
            else
            {
                filter = filter.And(i => i.Id > 0);
            }

            var data = _context.Grievances
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.District)
                .Include(r => r.GrievanceCategory)
                .Include(r => r.Sex)
                .Include(r => r.Status)
                .Include(r => r.Reason)
                .Include(r => r.RejectionReason)
                .Include(r => r.GrievanceStatus)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .AsQueryable();
            if (vm.ExportOption != null)
            {
                if (vm.ExportOption.Equals("excel"))
                {
                    var reportTitle = "Grievances";
                    var dataExport = await data.Select(i => new
                    {
                        i.GrievanceNumber,
                        i.DateReceived,
                        i.ReceiverName,
                        i.ReceiverAddress,
                        i.ReceiverTelephone,
                        i.District.Name,
                        GrievanceCategory = i.GrievanceCategory.Name,
                        Status = i.Status.Description,
                        GrievanceStatus = i.GrievanceStatus.Description,
                        SLADays = i.GrievanceCategory.SLA,
                        GrievanceCode = i.GrievanceStatus.Code
                    }).ToListAsync();
                    vm.ExportOption = null;
                    return _exportService.ExportToExcel(dataExport, reportTitle);
                }
                else if (vm.ExportOption.Equals("pdf"))
                {
                    vm.GrievancesList = await data.ToListAsync();
                    var dataExport = new ReportGenerateViewModel<USR.ViewModels.Grievances.GrievancesListViewModel>
                    {
                        User = User.GetDisplayName(),
                        DateGenerated = DateTime.Now.ToString("F"),
                        Model = vm
                    };

                    byte[] pdf = await _exportService.ExportViewToPdf(dataExport, "PerformanceExport/Grievances");
                    return File(pdf, "application/pdf", $"Grievances-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                }
            }
            vm.Grievances = await data.ToPagedListAsync(page, pageSize);

            return View(vm);
        }
       
    }
}
