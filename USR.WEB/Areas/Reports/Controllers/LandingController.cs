namespace USR.Web.Areas.Reports.Controllers
{
    [Authorize]
    [Area("Reports")]
    public class LandingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
