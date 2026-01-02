
using BoldReports.Models.ReportViewer;
using USR.ViewModels.Reports;
using USR.ViewModels.Reports.DataSharing;
using Summary = USR.ViewModels.Reports.Summary;

namespace USR.Web.Areas.Reports.Controllers
{
    [Area("Reports")]
    [Authorize]
    [Permission("REPORTS:DATA SHARING")]
    public class DataRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _environment;
        private readonly IDataRequestService _dataRequestService;
        private readonly UserManager<ApplicationUser> _userManager;
        private static Partner _partner;

        public DataRequestsController(ApplicationDbContext context,
                                      IEmailService emailService,
                                      IGenericService genericService,
                                      IConfiguration config,
                                      IWebHostEnvironment environment,
                                      IDataRequestService dataRequestService,
                                      UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _emailService = emailService;
            _genericService = genericService;
            _config = config;
            _environment = environment;
            _dataRequestService = dataRequestService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(DataRequestListViewModel vm)
        {
            vm.ReportTypeId ??= 2;
            //check if logged in user is partner
            var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();
            _partner = await _context.Partners.FirstOrDefaultAsync(p => p.Email == currentUser.UserName);
            vm.PartnerId ??= _partner?.Id;

            ViewData["PartnerId"] = new SelectList(await _context.Partners.Select(i => new { i.Id, i.PartnerName }).ToListAsync(), "Id", "PartnerName", vm.PartnerId);
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestStatus").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 2, Name = "Summary" }, new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);
            ViewData["Title"] = "Data Requests Report";

            if (vm.ReportTypeId != null)
            {
                List<ReportParameter> parameters = new List<ReportParameter>();
                parameters.Add(new ReportParameter()
                {
                    Name = "UserDisplayName",
                    Values = new List<string>() { User.GetDisplayName() }
                });

                if (vm.PartnerId != null)
                {
                    parameters.Add(new ReportParameter()
                    {
                        Name = "PartnerId",
                        Values = new List<string>() { string.Join(",", vm.PartnerId) }
                    });
                }
                if (vm.StatusId != null)
                {
                    parameters.Add(new ReportParameter()
                    {
                        Name = "StatusId",
                        Values = new List<string>() { string.Join(",", vm.StatusId) }
                    });
                }

                var parameterList = new
                {
                    PartnerId = vm.PartnerId,
                    StatusId = vm.StatusId
                };
                if (vm.ReportTypeId == 1)
                {
                    var rs = await _genericService.QueryAsync<Detailed>("DataSharingDetails", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    else
                        TempData["Error"] = rs.Msg;
                }
                else
                {
                    var rs = await _genericService.QueryAsync<Summary>("DataSharingSummary", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                    else
                        TempData["Error"] = rs.Msg;
                }

                ViewData["Title"] =
                    vm.ReportTypeId == 1 ? "Data Requests Detailed Report" : "Data Requests Summary Report";
            }

            return View(vm);
        }
    }
}
