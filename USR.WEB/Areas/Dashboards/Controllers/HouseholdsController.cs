namespace USR.Web.Areas.Dashboards.Controllers
{
    [Area("Dashboards")]
    [Authorize]
    public class HouseholdsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public HouseholdsController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("DASHBOARDS:HOUSEHOLDS")]
        public async Task<IActionResult> Index(HouseholdsDashboardsViewModel vm)
        {
            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions
                    .Where(i => i.Id == vm.RegionId)
                    .Select(i => (int?)i.StateId)
                    .FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts
                    .Where(i => i.Id == vm.DistrictId)
                    .Select(i => i.RegionId)
                    .FirstOrDefaultAsync();
                vm.StateId = await _context.Regions
                    .Where(i => i.Id == vm.RegionId)
                    .Select(i => (int?)i.StateId)
                    .FirstOrDefaultAsync();
            }


            ViewData["Category"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "RegistrationsDashboards")
                .Select(i => new { i.Code, i.Description })
                .ToListAsync(), "Code", "Description", vm.Category);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States
                .Where(i => i.Id == userStateId || accessLevel.Equals("N"))
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                ViewData["RegionId"] = new SelectList(await _context.Regions
                    .Where(i => i.StateId == vm.StateId)
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.RegionId);
            }
            if (vm.RegionId != null)
            {
                ViewData["DistrictId"] = new SelectList(await _context.Districts
                    .Where(i => i.RegionId == vm.RegionId)
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.DistrictId);
            }
            var parameterList = new
            {
                TypeId = 1,
                StateId = vm.StateId,
                RegionId = vm.RegionId,
                DistrictId = vm.DistrictId
            };
            if (string.IsNullOrEmpty(vm.Category) || vm.Category.Equals("Registrations"))
            {
                var series = new List<HouseholdSeries>();

                Expression<Func<AuditTrail, bool>> statesFilter = x => true;

                var rs = await _genericService.QueryAsync<StateData>("DashboardRegistration", parameterList, commandTimeout: 0);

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
                if (vm.StateId != null)
                    statesFilter = statesFilter.And(i => i.Id == vm.StateId);

                if (vm.RegionId != null)
                {
                    var region = await _context.Regions
                        .Where(i => i.Id == vm.RegionId)
                        .Select(i => i.Name)
                        .FirstOrDefaultAsync();
                    await _context.States.OrderBy(i => i.Name).ForEachAsync(i => i.Name = region + ", " + i.Name);
                }
                if (vm.DistrictId != null)
                {
                    var district = await _context.Districts
                        .Where(i => i.Id == vm.DistrictId)
                        .Select(i => i.Name)
                        .FirstOrDefaultAsync();
                    await _context.States.OrderBy(i => i.Name).ForEachAsync(i => i.Name = district + ", " + i.Name);
                }


                var data = new
                {
                    Data = series,
                    States = await _context.States.OrderBy(i => i.Name).Select(i => i.Name).ToArrayAsync()
                };
                ViewBag.Data = JsonConvert.SerializeObject(data);
                return View(vm);
            }

            else switch (vm.Category)
                {
                    case "Health":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<HealthData>("DashboardRegistrationHealth", parameterList);
                            ViewBag.Data = JsonConvert.SerializeObject(rs.Data);
                            return View("Health", vm);
                        }
                    case "Education":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<EducationData>("DashboardRegistrationEducation", parameterList);
                           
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
                            ViewBag.Data = JsonConvert.SerializeObject(returnData);
                            return View("Education", vm);
                        }
                    case "Employment":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<EmploymentData>("DashboardRegistrationEmployment",
                                parameterList);
                            var activities = new List<HouseholdSeries>();
                            activities.Add(new HouseholdSeries
                            {
                                name = "No.",
                                data = new[] { rs.Data.WageLabor, rs.Data.InKind, rs.Data.NonFarmOwn, rs.Data.InKind,
                            rs.Data.Farming, rs.Data.Herding, rs.Data.HuntingFishing, rs.Data.FamilyFarm, rs.Data.Unpaid }
                            });
                            var returnData = new
                            {
                                rs = rs.Data,
                                activities
                            };
                            ViewBag.Data = JsonConvert.SerializeObject(returnData);
                            return View("Employment", vm);
                        }
                    case "Assets":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<AssetsData>("DashboardRegistrationLand",
                                parameterList);
                            var tenure = new List<HouseholdSeries>();
                            tenure.Add(new HouseholdSeries
                            {
                                name = "No.",
                                data = new[] { rs.Data.Owned, rs.Data.Rented, rs.Data.Free, rs.Data.Community,
                            rs.Data.NGOs, rs.Data.Other}
                            });
                            var rs2 = await _genericService.QuerySingleOrDefaultAsync<AssetsData>("DashboardRegistrationAssets",
                                parameterList);

                            var returnData = new
                            {
                                rs = rs.Data,
                                assets = rs2.Data,
                                tenure
                            };
                            ViewBag.Data = JsonConvert.SerializeObject(returnData);
                            return View("Assets", vm);
                        }
                    case "Services":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<ServicesData>("DashboardRegistrationServices",
                                parameterList);
                            var returnData = new
                            {
                                rs = rs.Data
                            };
                            ViewBag.Data = JsonConvert.SerializeObject(returnData);
                            return View("Services", vm);
                        }
                    case "Housing":
                        {
                            var rs = await _genericService.QuerySingleOrDefaultAsync<HousingData>("DashboardRegistrationHousing",
                                parameterList);
                            var water = new List<HouseholdSeries>();
                            water.Add(new HouseholdSeries
                            {
                                name = "No.",
                                data = new[] { rs.Data.HomePiped, rs.Data.CompoundPiped, rs.Data.PublicTap, rs.Data.TubeWell,
                            rs.Data.Well, rs.Data.Spring, rs.Data.WaterCatchment, rs.Data.Rainwater, rs.Data.DonkeyCarts,
                            rs.Data.Tanker, rs.Data.SurfaceWater, rs.Data.WaterOther }
                            });
                            var cooking = new List<HouseholdSeries>();
                            cooking.Add(new HouseholdSeries
                            {
                                name = "No.",
                                data = new[] { rs.Data.Wood, rs.Data.Gas, rs.Data.Electricity, rs.Data.Biogas,
                            rs.Data.Solar, rs.Data.Dung, rs.Data.EnergyOther}
                            });

                            var returnData = new
                            {
                                rs = rs.Data,
                                water,
                                cooking
                            };
                            ViewBag.Data = JsonConvert.SerializeObject(returnData);
                            return View("Housing", vm);
                        }
                }

            return View(vm);
        }
        //public async Task<JsonResult> Filter(HouseholdsDashboardsViewModel vm)
        //{
        //    string id = vm.Id;
        //    if (string.IsNullOrEmpty(vm.Id))
        //    {
        //        var series = new List<HouseholdSeries>();
        //        var states = await _context.States.OrderBy(i => i.Name).ToListAsync();

        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //            _state_id=vm.StateId,
        //            _region_id = vm.RegionId,
        //            _district_id =vm.DistrictId
        //        };

        //        var rs = _genericService.Query<StateData>("dashboard_registration", parameterList);

        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Households",
        //            data = rs.Data.Select(i => i.Households).ToArray()
        //        });
        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Members",
        //            data = rs.Data.Select(i => i.Members).ToArray()
        //        });
        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Male",
        //            data = rs.Data.Select(i => i.Male).ToArray()
        //        });
        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Female",
        //            data = rs.Data.Select(i => i.Female).ToArray()
        //        });
        //        vm.Data = series;
        //        vm.States = states.Select(i => i.Name).ToArray();
        //    }
        //    else if(id.Equals("health"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<HealthData>("dashboard_registration_health", parameterList);
        //        return Json(rs.Data);
        //    }
        //    else if (id.Equals("education"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<EducationData>("dashboard_registration_education", parameterList);

        //        var series = new List<HouseholdSeries>();
        //        var education = new List<HouseholdSeries>();
        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Male",
        //            data = new[] {rs.Data.NeverAttendedSchoolMale,rs.Data.AttendingSchoolMale,rs.Data.AttendingSchoolMalePast}
        //        });
        //        series.Add(new HouseholdSeries
        //        {
        //            name = "Female",
        //            data = new[] { rs.Data.NeverAttendedSchoolFemale, rs.Data.AttendingSchoolFemale, rs.Data.AttendingSchoolFemalePast }
        //        });

        //        education.Add(new HouseholdSeries
        //        {
        //            name = "No.",
        //            data = new[] {rs.Data.PreSchool, rs.Data.LowerPrimary, rs.Data.UpperPrimary , rs.Data.Secondary , rs.Data.PostSecondary }
        //        });
        //        //education.Add(new HouseholdSeries
        //        //{
        //        //    name = "Lower Primary",
        //        //    data = new[] { rs.Data.LowerPrimary }
        //        //});
        //        //education.Add(new HouseholdSeries
        //        //{
        //        //    name = "Upper Primary",
        //        //    data = new[] { rs.Data.UpperPrimary }
        //        //});
        //        //education.Add(new HouseholdSeries
        //        //{
        //        //    name = "Secondary",
        //        //    data = new[] { rs.Data.Secondary }
        //        //});
        //        //education.Add(new HouseholdSeries
        //        //{
        //        //    name = "Post Secondary",
        //        //    data = new[] { rs.Data.PostSecondary }
        //        //});
        //        var returnData = new
        //        {
        //            series,
        //            rs= rs.Data,
        //            education
        //        };

        //        return Json(returnData);
        //    }
        //    else if (id.Equals("employment"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<EmploymentData>("dashboard_registration_employment",
        //            parameterList);
        //        var activities = new List<HouseholdSeries>();
        //        activities.Add(new HouseholdSeries
        //        {
        //            name = "No.",
        //            data = new[] { rs.Data.WageLabor, rs.Data.InKind, rs.Data.NonFarmOwn, rs.Data.InKind,
        //                rs.Data.Farming, rs.Data.Herding, rs.Data.HuntingFishing, rs.Data.FamilyFarm, rs.Data.Unpaid }
        //        });
        //        var returnData = new
        //        {
        //            rs = rs.Data,
        //            activities
        //        };
        //        return Json(returnData);
        //    }
        //    else if (id.Equals("assets"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<AssetsData>("dashboard_registration_land",
        //            parameterList);
        //        var tenure = new List<HouseholdSeries>();
        //        tenure.Add(new HouseholdSeries
        //        {
        //            name = "No.",
        //            data = new[] { rs.Data.Owned, rs.Data.Rented, rs.Data.Free, rs.Data.Community,
        //                rs.Data.NGOs, rs.Data.Other}
        //        });
        //         var rs2 = _genericService.QuerySingleOrDefault<AssetsData>("dashboard_registration_assets",
        //            parameterList);

        //        var returnData = new
        //        {
        //            rs = rs.Data,
        //            assets=rs2.Data,
        //            tenure
        //        };
        //        return Json(returnData);
        //    }
        //    else if (id.Equals("services"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<ServicesData>("dashboard_registration_services",
        //            parameterList);
        //        var returnData = new
        //        {
        //            rs=rs.Data
        //        };
        //        return Json(returnData);
        //    }
        //    else if (id.Equals("housing"))
        //    {
        //        var parameterList = new
        //        {
        //            _type_id = 1,
        //        };
        //        var rs = _genericService.QuerySingleOrDefault<HousingData>("dashboard_registration_housing",
        //            parameterList);
        //        var water = new List<HouseholdSeries>();
        //        water.Add(new HouseholdSeries
        //        {
        //            name = "No.",
        //            data = new[] { rs.Data.HomePiped, rs.Data.CompoundPiped, rs.Data.PublicTap, rs.Data.TubeWell,
        //                rs.Data.Well, rs.Data.Spring, rs.Data.WaterCatchment, rs.Data.Rainwater, rs.Data.DonkeyCarts,
        //                rs.Data.Tanker, rs.Data.SurfaceWater, rs.Data.WaterOther }
        //        });
        //        var cooking = new List<HouseholdSeries>();
        //        cooking.Add(new HouseholdSeries
        //        {
        //            name = "No.",
        //            data = new[] { rs.Data.Wood, rs.Data.Gas, rs.Data.Electricity, rs.Data.Biogas,
        //                rs.Data.Solar, rs.Data.Dung, rs.Data.EnergyOther}
        //        });

        //        var returnData = new
        //        {
        //            rs=rs.Data,
        //            water,
        //            cooking
        //        };
        //        return Json(returnData);
        //    }

        //    return Json(vm);
        //}

    }
}