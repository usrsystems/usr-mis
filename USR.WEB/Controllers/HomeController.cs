using USR.ViewModels.Reports;

namespace USR.Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        protected readonly IGenericService _genericService;

        public HomeController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }
        public IActionResult Error(string? message)
        {
            ViewBag.ErrorMessage = message ?? "An unexpected error occurred. Please try again later.";
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(HomeViewModel vm)
        {

            var rs = await _genericService.QueryAsync<HomeViewModel>("GetLandingDashboardReport", null, commandTimeout: 0);
            if (rs.Code == 200)
            {
                vm.Registered = rs.Data.FirstOrDefault().Registered;
                vm.Updates = rs.Data.FirstOrDefault().Updates;
                vm.Complaints = rs.Data.FirstOrDefault().Complaints;
            }

            return View(vm);
        }

        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                }
            );

            return LocalRedirect(returnUrl);
        }
        [AllowAnonymous]
        [Route("get-captcha-image")]
        public IActionResult GetCaptchaImage()
        {
            int width = 200;
            int height = 70;
            var captchaCode = Captcha.GenerateCaptchaCode();
            var result = Captcha.GenerateCaptchaImage(width, height, captchaCode);
            HttpContext.Session.SetString("CaptchaCode", result.CaptchaCode);
            Stream s = new MemoryStream(result.CaptchaByteData);
            return new FileStreamResult(s, "image/png");
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Dashboards()
        {
            return View();
        }
        // public IActionResult Reports()
        //{
        //    return View();
        //}

    }
}
