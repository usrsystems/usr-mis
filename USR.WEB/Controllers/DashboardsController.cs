using USR.ViewModels.Dashboards;

namespace USR.Web.Controllers
{
    [AllowAnonymous]
    public class DashboardsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public DashboardsController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }


        [Route("public/dashboards/{id?}")]
        public async Task<IActionResult> Index(string id , HouseholdsDashboardsViewModel vm)
        {
            vm.Category = id;

            ViewData["Category"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "RegistrationsDashboards").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description", vm.Category);

            if (string.IsNullOrEmpty(vm.Category))
                return View(vm);
            if (vm.Category.Equals("registrations"))
                return View("Registrations", vm);
            if (vm.Category.Equals("health"))
                return View("Health", vm);
            if (vm.Category.Equals("education"))
                return View("Education", vm);
            if (vm.Category.Equals("employment"))
                return View("Employment", vm);
            if (vm.Category.Equals("assets"))
                return View("Assets", vm);
            if (vm.Category.Equals("services"))
                return View("Services", vm);
            if (vm.Category.Equals("housing"))
                return View("Housing", vm);
            return View(vm);
        }

        [Route("public/dashboards-new/{id?}")]
        public async Task<IActionResult> Dashboards(string id, HouseholdsDashboardsViewModel vm)
        {
            vm.Category = id;

            ViewData["Category"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "RegistrationsDashboards")
                .Select(i => new { i.Code, i.Description })
                .ToListAsync(), "Code", "Description", vm.Category);

            if (string.IsNullOrEmpty(vm.Category))
                return View(vm);
            if (vm.Category.Equals("health"))
                return View("Health", vm);
            if (vm.Category.Equals("education"))
                return View("Education", vm);
            if (vm.Category.Equals("employment"))
                return View("Employment", vm);
            if (vm.Category.Equals("assets"))
                return View("Assets", vm);
            if (vm.Category.Equals("services"))
                return View("Services", vm);
            if (vm.Category.Equals("housing"))
                return View("Housing", vm);
            return View(vm);
        }

        [Route("dashboards/filter/{id?}")]
        public async Task<JsonResult> Filter(string id, HouseholdsDashboardsViewModel vm)
        {

            var parameterList = new
            {
                TypeId = 1,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId
            };

            if (string.IsNullOrEmpty(id))
            {
                var series = new List<HouseholdSeries>();
                var states = await _context.States.OrderBy(i => i.Name).ToListAsync();

                var rs = await _genericService.QueryAsync<StateData>("DashboardRegistration", parameterList,commandTimeout:0);

                series.Add(new HouseholdSeries
                {
                    name = "Households",
                    data = rs.Data.Select(i => i.Households).ToArray()
                });
                series.Add(new HouseholdSeries
                {
                    name = "Members",
                    data = rs.Data.Select(i => i.Members).ToArray()
                });
                series.Add(new HouseholdSeries
                {
                    name = "Male",
                    data = rs.Data.Select(i => i.Male).ToArray()
                });
                series.Add(new HouseholdSeries
                {
                    name = "Female",
                    data = rs.Data.Select(i => i.Female).ToArray()
                });
                vm.Data = series;
                vm.States = states.Select(i => i.Name).ToArray();
            }
            else if (id.Equals("health"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<HealthData>("DashboardRegistrationHealth", parameterList, commandTimeout: 0);
                return Json(rs.Data);
            }
            else if (id.Equals("education"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<EducationData>("DashboardRegistrationEducation", parameterList, commandTimeout: 0);

                var series = new List<HouseholdSeries>();
                var education = new List<HouseholdSeries>();
                series.Add(new HouseholdSeries
                {
                    name = "Male",
                    data = new[] { rs.Data.NeverAttendedSchoolMale, rs.Data.AttendingSchoolMale, rs.Data.AttendingSchoolMalePast }
                });
                series.Add(new HouseholdSeries
                {
                    name = "Female",
                    data = new[] { rs.Data.NeverAttendedSchoolFemale, rs.Data.AttendingSchoolFemale, rs.Data.AttendingSchoolFemalePast }
                });

                education.Add(new HouseholdSeries
                {
                    name = "No.",
                    data = new[] { rs.Data.PreSchool, rs.Data.LowerPrimary, rs.Data.UpperPrimary, rs.Data.Secondary, rs.Data.PostSecondary }
                });

                //education.Add(new HouseholdSeries
                //{
                //    name = "Lower Primary",
                //    data = new[] { rs.Data.LowerPrimary }
                //});
                //education.Add(new HouseholdSeries
                //{
                //    name = "Upper Primary",
                //    data = new[] { rs.Data.UpperPrimary }
                //});
                //education.Add(new HouseholdSeries
                //{
                //    name = "Secondary",
                //    data = new[] { rs.Data.Secondary }
                //});
                //education.Add(new HouseholdSeries
                //{
                //    name = "Post Secondary",
                //    data = new[] { rs.Data.PostSecondary }
                //});

                var returnData = new
                {
                    series,
                    rs = rs.Data,
                    education
                };

                return Json(returnData);
            }
            else if (id.Equals("employment"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<EmploymentData>("DashboardRegistrationEmployment",
                    parameterList, commandTimeout: 0);
                var activities = new List<HouseholdSeries>
                {
                    new HouseholdSeries
                    {
                        name = "No.",
                        data = new[] { rs.Data.WageLabor, rs.Data.InKind, rs.Data.NonFarmOwn, rs.Data.InKind,
                            rs.Data.Farming, rs.Data.Herding, rs.Data.HuntingFishing, rs.Data.FamilyFarm, rs.Data.Unpaid }
                    }
                };
                var returnData = new
                {
                    rs = rs.Data,
                    activities
                };
                return Json(returnData);
            }
            else if (id.Equals("assets"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<AssetsData>("DashboardRegistrationLand",
                    parameterList, commandTimeout: 0);
                var tenure = new List<HouseholdSeries>
                {
                    new HouseholdSeries
                    {
                        name = "No.",
                        data = new[] { rs.Data.Owned, rs.Data.Rented, rs.Data.Free, rs.Data.Community,
                            rs.Data.NGOs, rs.Data.Other}
                    }
                };
                var rs2 = await _genericService.QuerySingleOrDefaultAsync<AssetsData>("DashboardRegistrationAssets",
                   parameterList, commandTimeout: 0);

                var returnData = new
                {
                    rs = rs.Data,
                    assets = rs2.Data,
                    tenure
                };
                return Json(returnData);
            }
            else if (id.Equals("services"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<ServicesData>("DashboardRegistrationServices",
                    parameterList, commandTimeout: 0);
                var returnData = new
                {
                    rs = rs.Data
                };
                return Json(returnData);
            }
            else if (id.Equals("housing"))
            {
                var rs = await _genericService.QuerySingleOrDefaultAsync<HousingData>("DashboardRegistrationHousing",
                    parameterList, commandTimeout: 0);
                var water = new List<HouseholdSeries>
                {
                    new HouseholdSeries
                    {
                        name = "No.",
                        data = new[] { rs.Data.HomePiped, rs.Data.CompoundPiped, rs.Data.PublicTap, rs.Data.TubeWell,
                            rs.Data.Well, rs.Data.Spring, rs.Data.WaterCatchment, rs.Data.Rainwater, rs.Data.DonkeyCarts,
                            rs.Data.Tanker, rs.Data.SurfaceWater, rs.Data.WaterOther }
                    }
                };
                var cooking = new List<HouseholdSeries>
                {
                    new HouseholdSeries
                    {
                        name = "No.",
                        data = new[] { rs.Data.Wood, rs.Data.Gas, rs.Data.Electricity, rs.Data.Biogas,
                            rs.Data.Solar, rs.Data.Dung, rs.Data.EnergyOther}
                    }
                };

                var returnData = new
                {
                    rs = rs.Data,
                    water,
                    cooking
                };
                return Json(returnData);
            }

            return Json(vm);
        }

    }
}