using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace USR.Web.Controllers
{
    [AllowAnonymous]
    public class MobileAppController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
