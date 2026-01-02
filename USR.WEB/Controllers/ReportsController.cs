using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using USR.Web.Areas.Identity;
using USR.Web.Models;

namespace USR.Web.Controllers
{
    [AllowAnonymous]
    public class ReportsController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public ReportsController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            return View();
        }
      
    }
}
