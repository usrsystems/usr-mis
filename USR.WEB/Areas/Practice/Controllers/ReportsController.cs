namespace USR.WEB.Areas.Practice.Controllers
{
    [Area("Practice")]
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly GenericService _genericService;
     
        public ReportsController(GenericService genericService)
        {
            _genericService = genericService;
        }

        public async Task<IActionResult> Index()
        {
            var parameterList = new
            {
                /*  TypeId,
               StateId  ,
               RegionId  ,
               DistrictId ,
               CentreId ,
               StatusId ,
               StartDate ,
               EndDate
             */
            };
            var rs = await _genericService.QueryAsync<dynamic>("HouseholdsSummary", parameterList);
            
            if (rs.Code == 200)
            {
                var data = rs.Data.ToList();
                ViewBag.Data = JsonConvert.SerializeObject(data);
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var parameterList = new
            {
                /*  TypeId,
                  StateId  ,
                  RegionId  ,
                  DistrictId ,
                  CentreId ,
                  StatusId ,
                  StartDate ,
                  EndDate
                */
            };
            var rs = await _genericService.QueryAsync<dynamic>("HouseholdSummary", parameterList,0);

            if (rs.Code == 200)
            {
                var data = rs.Data.ToList();
                ViewBag.Data = JsonConvert.SerializeObject(data);
            }
            else
                TempData["Error"] = rs.Msg;

            return View();
        }


    }

}