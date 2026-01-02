//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace USR.WEB.Controllers
//{
//    public class SeedController : Controller
//    {
//        private readonly ISeederService _seeder;
//        public SeedController(ISeederService seeder) {
//            _seeder = seeder;
//        }

//        // GET: SeedController
//        public async Task<ActionResult> Index(int count = 5)
//        {
//            await _seeder.SeedHouseholds(count);
//            return Ok($"Seeding of {count} households successful");
//        }
//    }
//}
