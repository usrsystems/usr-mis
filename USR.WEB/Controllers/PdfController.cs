using Microsoft.AspNetCore.Mvc;
using PuppeteerSharp;

namespace USR.WEB.Controllers {
    public class PdfController : Controller {
        public async Task<IActionResult> IndexAsync() {
            return View();
        }
    }
}