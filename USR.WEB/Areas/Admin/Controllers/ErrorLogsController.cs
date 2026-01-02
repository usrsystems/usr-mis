using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using USR.Services;

namespace USR.WEB.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    [Permission("SECURITY:ERROR LOGS")]
    public class ErrorLogsController : Controller
    {
        protected readonly IGenericService GenericService;
        private readonly ILogService LogService;

        public ErrorLogsController(IGenericService genericService, ILogService logService)
        {
            GenericService = genericService;
            LogService = logService;
        }

        public IActionResult Index(int? page)
        {
            return View();
        }

        public IActionResult Test()
        {
            return RedirectToAction("Index");
        }
    }
}