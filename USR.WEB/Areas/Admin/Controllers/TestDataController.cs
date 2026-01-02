using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using USR.Business;
using USR.Business.Models;
using USR.Services;
using USR.Services.Extensions;
using USR.Web.Services;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TestDataController : Controller
    {
        private readonly TestDataDbContext _testContext;
        private readonly IPdfService _pdfService;
        private readonly IRazorViewRenderer _viewRender;
        private readonly ApplicationDbContext _context;
        public TestDataController(TestDataDbContext testContext, IPdfService pdfService,IRazorViewRenderer viewRender,ApplicationDbContext context)
        {
            _testContext = testContext;
            _pdfService = pdfService;
            _viewRender = viewRender;
            _context = context;
        }

        // GET: Admin/States
        public async Task<IActionResult> Index()
        {
            var data = _context.EnumeratorTestData.Include(i=>i.Enumerator);
            return View(data);
        }

        // GET: Admin/States/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var vm = new TestDataViewModel
            {
                Households = await _testContext.USRHouseholdsTemplate.Take(1).ToListAsync(),
                Members = await _testContext.USRHouseholdMembersTemplate.Take(3).ToListAsync(),
            };

            return View(vm);
        }
        public async Task<IActionResult> Generate()
        {
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i=>i.FirstName)
                .Where(i => i.Role.Name == "Enumerator").Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Generate(EnumeratorTestData vm)
        {
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName");
            var data = new EnumeratorTestData
            {
                EnumeratorId = vm.EnumeratorId,
                Day = vm.Day,
            };
            _context.EnumeratorTestData.Add(data);
            await _context.SaveChangesAsync();
            var houseHolds = await _testContext.USRHouseholdsTemplate
                .Where(i => i.Generated != true).Take(vm.Number).ToListAsync();
            data.Number = houseHolds.Count();

            houseHolds.ForEach(i => i.Generated = true);
            var list = houseHolds.Select(household => 
                new EnumeratorTestDataDetail {
                    EnumeratorTestDataId = data.Id,
                    HouseholdId = household.Id}).ToList();
            foreach (var household in houseHolds)
            {
                var count = int.Parse(household.MembersCount);
                var members = await _testContext.USRHouseholdMembersTemplate
                    .Where(i => i.Generated != true).Take(count).ToListAsync();
                list.AddRange(members.Select(member => new EnumeratorTestDataDetail
                {
                    HouseholdId = household.Id, MemberId = member.Id, 
                    EnumeratorTestDataId = data.Id
                }));

                members.ForEach(i => i.Generated = true);
                members.ForEach(i => i.HouseholdId = household.Id);
                _testContext.USRHouseholdMembersTemplate.UpdateRange(members);
                var firstMember = members.First();
                household.FirstName = firstMember.FirstName;
                household.MiddleName = firstMember.MiddleName;
                household.LastName = firstMember.LastName;
                household.OtherNames = firstMember.OtherNames;
                household.IdentityNumber = firstMember.IdentityNumber;
                household.IdentityType = firstMember.IdentityType;

               await _testContext.SaveChangesAsync();
            }

            await _context.EnumeratorTestDataDetail.AddRangeAsync(list);
            await _context.SaveChangesAsync();
            _testContext.USRHouseholdsTemplate.UpdateRange(houseHolds);
            
            await _testContext.SaveChangesAsync();

            TempData["Success"] = "Test data generated successfully";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Export(int? id)
        {
            var testData = await _context.EnumeratorTestData.FindAsync(id);
            var householdIds = await _context.EnumeratorTestDataDetail.Where(i => i.EnumeratorTestDataId == id && i.MemberId==0)
                .Select(i => i.HouseholdId).ToListAsync();
            var memberIds = await _context.EnumeratorTestDataDetail.Where(i => i.EnumeratorTestDataId == id && i.MemberId != 0)
                .Select(i => i.MemberId).ToListAsync();
           
            var households = await _testContext.USRHouseholdsTemplate.Where(i=> householdIds.Contains(i.Id)).ToListAsync();
            var members = await _testContext.USRHouseholdMembersTemplate.Where(i => memberIds.Contains(i.Id)).ToListAsync();
            var vm = new TestDataViewModel
            {
                Households = households,
                Members = members,
            };
            var html = await _viewRender.RenderViewToStringAsync("/Areas/Admin/Views/TestData/Export.cshtml", vm).ConfigureAwait(false);

            byte[] pdf = _pdfService.Convert(html, DinkToPdf.PaperKind.A3);
            var user = await _context.Enumerators.Select(i => new { i.Id, i.FullName }).FindAsync(testData.EnumeratorId);
            return File(pdf, "application/pdf", $"Test Data-{user}.pdf");
            return View(vm);
        }
    }
}
