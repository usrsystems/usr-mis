

using System.Linq.Expressions;

namespace USR.WEB.Areas.Performance.Controllers
{

    [Authorize]
    [Area("Performance")]
    public class HouseholdsRegistrationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IExportService _exportService;
        public HouseholdsRegistrationController(ApplicationDbContext context, IExportService exportService, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
            _exportService = exportService;
        }

        [Permission("HOUSEHOLDS REGISTRATIONS:VIEW")]
        public async Task<IActionResult> Index(RegPerformanceViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
                vm.StateId = User.GetStateId();
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(i => i.Id == vm.RegionId).Select(i => i.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(d => d.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "ProductivityReportGroup")
                .Select(i => new { i.Code, i.Description })
                .ToListAsync(), "Code", "Description", vm.TypeId);

            ViewData["PartnerId"] = new SelectList(await _context.Partners
                .Include(x => x.PartnerType)
                .Include(x => x.Status)
                .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
                .Select(i => new { i.Id, i.PartnerName })
                .ToListAsync(), "Id", "PartnerName", vm.PartnerId);

            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPlanId);

            try
            {
                vm.TypeId = vm.TypeId ?? "Community";

                var parameterList = new
                {
                    GroupType = vm.TypeId,
                    StateId = vm.StateId,
                    DistrictId = vm.DistrictId,
                    RegionId = vm.RegionId,
                    CommunityId = vm.CommunityId,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate,
                    PartnerId = vm.PartnerId
                };
                if (vm.TypeId != null &&  vm.TypeId.Equals("State"))
                {
                    var response = await  _genericService.QueryAsync<HouseholdsByState>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if(response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By State";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {
                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                TotalHouseholds = i.Registered,
                                TotalPopulation = i.TotalPopulation,
                                AverageHouseholdSize = i.AverageHouseholdSize
                            });
                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "PerformanceExport/households-registrations",
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri() ,
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };

                            byte[] pdf = await _exportService.ExportPageToPdf(data);

                            return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }

                        vm.HouseholdsByStates = response.Data.ToPagedList(page,pageSize);
                    }
                    else
                    {
                        TempData["Error"] = response.Msg;
                    }

                    return View("State", vm);
                }
                if (vm.TypeId != null &&  vm.TypeId.Equals("Region"))
                {
                    var response = await _genericService.QueryAsync<HouseholdsByRegion>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if (response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By Region";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {

                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                Region = i.Region,
                                TotalHouseholds = i.Registered,
                                TotalPopulation = i.TotalPopulation,
                                AverageHouseholdSize = i.AverageHouseholdSize
                            });

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "PerformanceExport/households-registrations",
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri(),
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };

                            byte[] pdf = await _exportService.ExportPageToPdf(data);

                            return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }
                        vm.HouseholdsByRegions = response.Data.ToPagedList(page, pageSize);
                    }
                    else
                    {
                        TempData["Error"] = response.Msg;
                    }

                    return View("Region", vm);
                }

                if (vm.TypeId != null &&  vm.TypeId.Equals("District"))
                {
                    var response = await _genericService.QueryAsync<HouseholdsByDistrict>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if (response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By Districts";

                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {

                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                Region = i.Region,
                                District = i.District,
                                TotalHouseholds = i.Registered
                            });

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "PerformanceExport/households-registrations",
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri(),
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };

                            byte[] pdf = await _exportService.ExportPageToPdf(data);

                            return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }

                        vm.HouseholdsByDistricts = response.Data.ToPagedList(page, pageSize);
                    }
                    else
                    {
                        TempData["Error"] = response.Msg;
                    }

                    return View("Districts", vm);
                }
                else 
                {
                    var response = await _genericService.QueryAsync<HouseholdsByCommunity>("GetHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if (response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By Community";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {

                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                Region = i.Region,
                                District = i.District,
                                Community = i.Community,
                                TotalHouseholds = i.Registered
                            });

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<RegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "PerformanceExport/households-registrations",
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri(),
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };

                            byte[] pdf = await _exportService.ExportPageToPdf(data);

                            return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }

                        vm.HouseholdsByCommunitys = response.Data.ToPagedList(page, pageSize);
                    }
                    else
                    {
                        TempData["Error"] = response.Msg;
                    }

                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }


        public async Task<IActionResult> HouseholdsDetails(int id, HouseholdsListViewModel vm)
        {
            Expression<Func<Household, bool>> filter = x => x.Id > 0;

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            filter = filter.And(b => b.TypeId == 1);

            var accessLevel = User.GetAccessLevelId();
            if (accessLevel.Equals("S"))
            {
               
                vm.StateId = User.GetStateId();
                filter = filter.And(b => b.District.Region.StateId == vm.StateId);
            }
            if (accessLevel.Equals("R"))
            {
                vm.RegionId = User.GetUserRegionId();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                filter = filter.And(b => b.District.Region.Id == vm.RegionId);
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(d => d.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(d => d.Id == vm.RegionId).Select(d => d.StateId).FirstOrDefaultAsync();
                filter = filter.And(b => b.District.Id == vm.DistrictId);
            }

            if (vm.StartDate != null)
            {
                filter = filter.And(b => ((DateTime)b.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(b => ((DateTime)b.SurveyDate).Date >= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(b => b.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
            }

            if (vm.CommunityId != null)
            {
                filter = filter.And(b => b.CommunityId== vm.CommunityId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(b => b.District.Region.Id == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(b => b.District.Id == vm.DistrictId);
            }

            

            if (vm.SupervisorId != null)
            {
                filter = filter.And(b => b.Enumerator.SupervisorId == vm.SupervisorId);

                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }

            if (vm.Srn != null)
            {
                filter = filter.And(b => b.Srn.Contains(vm.Srn));
            }

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(b => b.PhoneNumber.Contains(vm.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(b => b.ApplicantFullName.Contains(vm.Name));
            }

            var reportTitle = "Households Report";
            if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
            {

                vm.HouseholdsList = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(filter).OrderByDescending(c => c.Id).ToListAsync();
                var data = vm.HouseholdsList.Select(i => new
                {
                    Srn = i.Srn,
                    UniqueIDType = i.IdentityNumber,
                    TypeOfID = i.IdentityType?.Description ?? "",
                    ApplicantFullName = i.ApplicantFullName,
                    MainPhoneNumber = i.PhoneNumber,
                    IsApplicantHead = i.IsApplicantHead?.Description ?? "",
                    WelfareScore = i.WelfareScore,
                    State = i.District.Region.State.Name?? "",
                    District = i.District.Name ?? "",
                    SurveyDate = i.SurveyDate?.ToString("yyyy-MM-dd") ?? "",
                    CreatedBy = i.CreatedBy?.DisplayName ?? "",
                });

                return _exportService.ExportToExcel(data, reportTitle);
            }

                vm.Households = await _context.Households
               .Include(r => r.CreatedBy)
               .Include(r => r.ModifiedBy)
               .Include(r => r.IdentityType)
               .Include(r => r.IsApplicantHead)
               .Include(r => r.District.Region.State)
               .Where(filter)
               .OrderByDescending(i => i.Id)
               .ToPagedListAsync(page, pageSize);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);

           
            return View(vm);
        }
    }
}
