using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using USR.Business.Models;
using USR.ViewModels.ThirdParty;

namespace USR.WEB.Areas.ThirdParty.Controllers
{

    [Area("ThirdParty")]
    [Authorize]
    [Permission("THIRD PARTY")]
    public class ThirdPartyProductivityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly GenericService _genericService;
        private readonly IExportService _exportService;
        public ThirdPartyProductivityController(ApplicationDbContext context, IExportService exportService, GenericService genericService)
        {
            _context = context;
            _genericService = genericService;
            _exportService = exportService;

        }
        public async Task<IActionResult> Index(ThirdPartyRegPerformanceViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "ProductivityReportGroup").Select(i => new { i.Code, i.Description }).ToListAsync(), "Code", "Description", vm.TypeId);


            ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPeriodId);

            try
            {
                vm.TypeId = vm.TypeId ?? "Community";

                var parameterList = new
                {
                    GroupType = vm.TypeId,
                    RegistrationCentreId = vm.RegistrationCentreId,
                    StateId = vm.StateId,
                    DistrictId = vm.DistrictId,
                    RegionId = vm.RegionId,
                    CommunityId = vm.CommunityId,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate
                };
                if (vm.TypeId != null && vm.TypeId.Equals("State"))
                {
                    var response = await _genericService.QueryAsync<HouseholdsByState>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if (response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By State";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {
                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                TotalHouseholds = i.Registered
                            });
                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "ThirdPartyPerformanceExport/households-registrations",
                                User = User.GetDisplayName(),
                                Source = this.GetBaseUri(),
                                Method = "POST",
                                DateGenerated = DateTime.Now.ToString("F"),
                                Model = vm
                            };

                            byte[] pdf = await _exportService.ExportPageToPdf(data);

                            return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                        }

                        vm.HouseholdsByStates = response.Data.ToPagedList(page, pageSize);
                    }
                    else
                    {
                        TempData["Error"] = response.Msg;
                    }

                    return View("State", vm);
                }
                if (vm.TypeId != null && vm.TypeId.Equals("Region"))
                {
                    var response = await _genericService.QueryAsync<HouseholdsByRegion>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
                    if (response.Code == 200)
                    {
                        var reportTitle = "Households Statistics By Region";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {

                            var data = response.Data.ToList().Select(i => new
                            {
                                State = i.State,
                                Region = i.Region,
                                TotalHouseholds = i.Registered
                            });

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(data, reportTitle);
                        }
                        if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                        {
                            var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "ThirdPartyPerformanceExport/households-registrations",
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

                if (vm.TypeId != null && vm.TypeId.Equals("District"))
                {
                    var response = await _genericService.QueryAsync<HouseholdsByDistrict>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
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
                            var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "ThirdPartyPerformanceExport/households-registrations",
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
                    var response = await _genericService.QueryAsync<HouseholdsByCommunity>("GetThirdPartyHHRegistrationSummaryByGeoLocation", parameterList, commandTimeout: 0);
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
                            var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                            {
                                Url = this.GetBaseUri() + "ThirdPartyPerformanceExport/households-registrations",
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

        [HttpGet]
        public async Task<IActionResult> DailyPerformance(RegPerformanceViewModel vm)
        {
            try
            {
                ViewBag.PageSize = this.GetPager(vm.PageSize);

                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);

                ViewData["Title"] = "Daily Productivity Registration Report";

                ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

                ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

                ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

                ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.Where(x=>x.RegistrationClosedOn != null).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.EnumerationAreaId);


                var accessLevel = User.GetAccessLevelId();

                var userStateId = User.GetStateId();

                if (accessLevel.Equals("S"))
                {
                    vm.StateId = User.GetStateId();
                }
                if (accessLevel.Equals("R"))
                {
                    vm.RegionId = User.GetUserRegionId();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictId = User.GetDistrictId();
                    vm.RegionId = await _context.Districts.Where(d => d.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (vm.StateId != null)
                {
                    ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);
                }

                if (vm.RegionId != null)
                {
                    ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.DistrictId);
                }

                var partnerId = User.GetPartnerId();

                if (partnerId != null)
                {
                    vm.PartnerId = partnerId;
                }


                if (vm.ReportTypeId != null)
                {

                    var parameterList = new
                    {
                        GroupType = vm.TypeId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate,
                        PartnerId = vm.PartnerId,
                        EnumerationAreaId = vm.EnumerationAreaId
                    };

                    var rs = await _genericService.QueryAsync<dynamic>("GetDataCollectionDailyProductivity", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        var json = JsonConvert.SerializeObject(rs.Data);
                        var reportTitle = "Households Daily Productivity Report";
                        if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                        {
                            DataTable dataTable = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                            vm.ExportOption = null;
                            return _exportService.ExportToExcel(dataTable, reportTitle);
                        }

                        ViewBag.Data = json;
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }

            return View(vm);
        }
        public async Task<IActionResult> HouseholdsDetails(int id, ThirdPartyHouseholdsListViewModel vm)
        {
            Expression<Func<ThirdPartyHousehold, bool>> filter = x => x.Id > 0;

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
                vm.RegionId = await _context.Districts.Where(b => b.Id.Equals(vm.DistrictId)).Select(b => b.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id.Equals(vm.RegionId)).Select(r => r.StateId).FirstOrDefaultAsync();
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

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

            if (vm.CommunityId != null)
            {
                filter = filter.And(b => b.CommunityId == vm.CommunityId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(b => b.District.Region.Id == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                    vm.RegistrationCentreId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(b => b.District.Id == vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

           

            if (vm.SupervisorId != null)
            {
                filter = filter.And(b => b.Enumerator.SupervisorId == vm.SupervisorId);

                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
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

                vm.HouseholdsList = await _context.ThirdPartyHouseholds
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(x=>x.ThirdPartySampleDetail)
                .ThenInclude(x=>x.Household)
                .Include(r => r.District.Region.State)
                .Where(filter).OrderByDescending(c => c.Id).ToListAsync();
                var data = vm.HouseholdsList.Select(i => new
                {
                    UniqueIDType = i.IdentityNumber,
                    TypeOfID = i.IdentityType?.Description ?? "",
                    ApplicantFullName = i.ApplicantFullName,
                    MainPhoneNumber = i.PhoneNumber,
                    IsApplicantHead = i.IsApplicantHead?.Description ?? "",
                    WelfareScore = i.WelfareScore,
                    State = i.District.Region.State.Name ?? "",
                    District = i.District.Name ?? "",
                    SurveyDate = i.SurveyDate?.ToString("yyyy-MM-dd") ?? "",
                    CreatedBy = i.CreatedBy?.DisplayName ?? "",
                });

                return _exportService.ExportToExcel(data, reportTitle);
            }

            vm.Households = await _context.ThirdPartyHouseholds
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(x=>x.ThirdPartySampleDetail)
                .ThenInclude(x=>x.Household)
                .Include(r => r.District.Region.State)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);


            return View(vm);
        }
        public async Task<IActionResult> EnumeratorsProductivity(ThirdPartyRegPerformanceViewModel vm)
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
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);

            ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);

            ViewData["RegistrationPeriodId"] = new SelectList(await _context.RegistrationPlans.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationPeriodId);

            try
            {
                if (vm.RegistrationPeriodId != null)
                {
                    var parameterList = new
                    {
                        TypeId = vm.ReportTypeId,
                        CentreId = vm.RegistrationCentreId,
                        RegistrationPeriodId = vm.RegistrationPeriodId,
                        StateId = vm.StateId,
                        DistrictId = vm.DistrictId,
                        RegionId = vm.RegionId,
                        CommunityId = vm.CommunityId,
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate

                    };

                    if (vm.ReportGroupTypeId == 2)
                    {
                        if (vm.ReportTypeId == 1)
                        {
                            var response = await _genericService.QueryAsync<DetailSupervisorPerformanceViewModel>("GetThirdPartyHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {

                                var reportTitle = "Detailed Supervisor Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.ToList().Select(i => new
                                    {
                                        SupervisorName = i.ApplicantName,
                                        SupervisedOn = i.SupervisedOn
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }

                                vm.DetailSupervisorPerformanceStarts = response.Data.ToPagedList(page, pageSize);
                                return View("Supervisors", vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<SummarySupervisorPerformanceViewModel>("GetThirdPartyHHRegSupervisorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                var reportTitle = "Summary Supervisor Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.ToList().Select(i => new
                                    {
                                        SupervisorName = i.FullName,
                                        TotalEnumeratorsSupervised = i.TotalEnumeratorsSupervised,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageHouseholdPerDay = i.AverageHouseholdsPerDay,
                                        TotalActivityDays = i.TotalActivityDays,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }

                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }

                                vm.SupervisorPerformanceStarts = response.Data.ToPagedList(page, pageSize);
                                return View("Supervisors", vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }

                    }
                    else
                    {
                        if (vm.ReportTypeId == 2)
                        {
                            var response = await _genericService.QueryAsync<SummaryEnumeratorPerformanceViewModel>("GetThirdPartyHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {
                                var reportTitle = "Summary Enumerator Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.ToList().Select(i => new
                                    {
                                        EnumeratorName = i.FullName,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageHouseholdPerDay = i.AverageHouseholdsPerDay,
                                        TotalActivityDays = i.TotalActivityDays,
                                        AverageMinutesPerHousehold = i.AverageMinutesPerHousehold,
                                        TotalMinutesTaken = i.TotalMinutes,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }
                                vm.EnumeratorPerformanceStarts = response.Data.ToPagedList(page, pageSize);
                                return View(vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                        else
                        {
                            var response = await _genericService.QueryAsync<DetailEnumeratorPerformanceViewModel>("GetThirdPartyHHRegEnumeratorPerformance", parameterList, commandTimeout: 0);
                            if (response.Code == 200)
                            {

                                var reportTitle = "Summary Enumerator Performance";
                                if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                                {
                                    var data = response.Data.ToList().Select(i => new
                                    {
                                        EnumeratorName = i.FullName,
                                        TotalHouseholds = i.TotalHouseholds,
                                        AverageMinutesPerHousehold = i.AverageMinutesPerHousehold,
                                        TotalMinutesTaken = i.TotalMinutes,
                                        RecommenedMinutesPerHousehold = i.RecommendedRegPerMinute,
                                        SurveyDate = i.SurveyDate,
                                        FailedValidationsChecks = i.Failed
                                    });
                                    vm.ExportOption = null;
                                    return _exportService.ExportToExcel(data, reportTitle);
                                }
                                if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
                                {
                                    var data = new ReportGenerateViewModel<ThirdPartyRegPerformanceViewModel>
                                    {
                                        Url = this.GetBaseUri() + "PerformanceExport/performance-tracking",
                                        User = User.GetDisplayName(),
                                        Source = this.GetBaseUri(),
                                        Method = "POST",
                                        DateGenerated = DateTime.Now.ToString("F"),
                                        Model = vm
                                    };

                                    byte[] pdf = await _exportService.ExportPageToPdf(data);

                                    return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
                                }


                                vm.DetailEnumeratorPerformanceStarts = response.Data.ToPagedList(page, pageSize);
                                return View(vm);
                            }
                            else
                            {
                                TempData["Error"] = response.Msg;
                                return View(vm);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }


        public async Task<IActionResult> EnumeratorHouseholds(int id, ThirdPartyHouseholdsListViewModel vm)
        {
            Expression<Func<ThirdPartyHousehold, bool>> filter = x => true;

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
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (vm.StartDate != null)
            {

                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                    vm.RegistrationCentreId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
            }

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
          

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                     h.FirstName.ToLower().Contains(name)
                   || h.LastName.ToLower().Contains(name)
                   || h.OtherNames.ToLower().Contains(name)
               );
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            var query = _context.ThirdPartyHouseholds
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(r => r.EnumeratorId == id)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .AsQueryable();

            var reportTitle = "Enumerator Registered Households";
            if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
            {

                var exportdata = (await query.ToListAsync()).Select(i => new
                {
                    IdentityNumber = i.IdentityNumber,
                    IdentityType = i.IdentityType.Description ?? "",
                    ApplicantFullName = i.ApplicantFullName,
                    IsApplicantHead = i.IsApplicantHead.Description ?? "",
                    PhoneNumber = i.PhoneNumber,
                    WelfareScore = i.WelfareScore,
                    StateName = i.District.Region.State.Name ?? "",
                    RegionName = i.District.Region.Name ?? "",
                    DistrictName = i.District.Name ?? "",
                    SurveyDate = i.SurveyDate,
                    RecordAge = i.RecordAge
                });

                vm.ExportOption = null;
                return _exportService.ExportToExcel(exportdata, reportTitle);
            }
            if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
            {
                vm.EnumeratorId = id;
                var exportdata = new ReportGenerateViewModel<ThirdPartyHouseholdsListViewModel>
                {
                    Url = this.GetBaseUri() + "PerformanceExport/EnumeratorsHouseholdsReport",
                    User = User.GetDisplayName(),
                    Source = this.GetBaseUri(),
                    Method = "POST",
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = vm
                };

                byte[] pdf = await _exportService.ExportPageToPdf(exportdata);

                return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }


            vm.Households = await query.ToPagedListAsync(page, pageSize);


            return View(vm);
        }



        public async Task<IActionResult> SupervisorHouseholds(int id, ThirdPartyHouseholdsListViewModel vm)
        {
            Expression<Func<ThirdPartyHousehold, bool>> filter = x => true;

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
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();
                vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
            }

            if (vm.StartDate != null)
            {

                filter = filter.And(i => ((DateTime)i.SurveyDate).Date >= vm.StartDate);
            }
            if (vm.EndDate != null)
            {
                filter = filter.And(i => ((DateTime)i.SurveyDate).Date <= vm.EndDate);
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);
            var userStateId = User.GetStateId();
            ViewData["StateId"] = new SelectList(await _context.States.Where(i => i.Id == userStateId || accessLevel.Equals("N")).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.StateId);

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.District.Region.StateId == vm.StateId);

                ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || User.GetUserRegionId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegionId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.StateId == vm.StateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.District.RegionId == vm.RegionId);

                ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || User.GetDistrictId() == null)).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                        vm.DistrictId);

                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.District.RegionId == vm.RegionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name",
                    vm.RegistrationCentreId);
            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.DistrictId == vm.DistrictId);
                ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationCentres.Where(i => i.DistrictId == vm.DistrictId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.RegistrationCentreId);
            }

           

            if (vm.SupervisorId != null)
            {
                filter = filter.And(i => i.Enumerator.SupervisorId == vm.SupervisorId);
                ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators.OrderBy(i => i.FirstName).Where(i => i.SupervisorId == vm.SupervisorId).Select(i => new { i.Id, i.FullName }).ToListAsync(), "Id", "FullName", vm.EnumeratorId);
            }
            

            if (vm.PhoneNumber != null)
            {
                filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var names = vm.Name.ToLower().Split(' ');
                foreach (var name in names)
                {
                    filter = filter.And(h =>
                     h.FirstName.ToLower().Contains(name)
                   || h.LastName.ToLower().Contains(name)
                   || h.OtherNames.ToLower().Contains(name)
               );
                }
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.StatusId);
            var query = _context.ThirdPartyHouseholds
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.IdentityType)
                .Include(r => r.IsApplicantHead)
                .Include(r => r.District.Region.State)
                .Where(r => r.SupervisorId == id)
                .OrderByDescending(i => i.Id)
                .Where(filter)
                .AsQueryable();

            var reportTitle = "Supervisor Supervised Households";
            if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
            {

                var exportdata = (await query.ToListAsync()).Select(i => new
                {
                    IdentityNumber = i.IdentityNumber,
                    IdentityType = i.IdentityType.Description ?? "",
                    ApplicantFullName = i.ApplicantFullName,
                    IsApplicantHead = i.IsApplicantHead.Description,
                    PhoneNumber = i.PhoneNumber,
                    WelfareScore = i.WelfareScore,
                    StateName = i.District.Region.State.Name ?? "",
                    RegionName = i.District.Region.Name ?? "",
                    DistrictName = i.District.Name ?? "",
                    SurveyDate = i.SurveyDate,
                    RecordAge = i.RecordAge,
                    SupervisedOn = i.SupervisedOn
                });

                vm.ExportOption = null;
                return _exportService.ExportToExcel(exportdata, reportTitle);
            }
            if (vm.ExportOption != null && vm.ExportOption.Equals("pdf"))
            {
                vm.EnumeratorId = id;
                var exportdata = new ReportGenerateViewModel<ThirdPartyHouseholdsListViewModel>
                {
                    Url = this.GetBaseUri() + "PerformanceExport/supervisors-households",
                    User = User.GetDisplayName(),
                    Source = this.GetBaseUri(),
                    Method = "POST",
                    DateGenerated = DateTime.Now.ToString("F"),
                    Model = vm
                };

                byte[] pdf = await _exportService.ExportPageToPdf(exportdata);

                return File(pdf, "application/pdf", $"{reportTitle}-{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }

            vm.Households = await query.ToPagedListAsync(page, pageSize);
            return View(vm);
        }


        
        public async Task<IActionResult> DailyPerformance(ThirdPartyRegPerformanceViewModel vm)
        {
            try
            {
                ViewBag.PageSize = this.GetPager(vm.PageSize);

                ViewBag.ReportTypeId = new SelectList(new List<FilterParameter> { new FilterParameter { Id = 1, Name = "Detailed" } }, "Id", "Name", vm.ReportTypeId);

                ViewData["Title"] = "Daily Productivity Registration Report";


                var accessLevel = User.GetAccessLevelId();

                var userStateId = User.GetStateId();

                if (accessLevel.Equals("S"))
                {
                    vm.StateId = User.GetStateId();
                }
                if (accessLevel.Equals("R"))
                {
                    vm.RegionId = User.GetUserRegionId();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
                if (accessLevel.Equals("D"))
                {
                    vm.DistrictId = User.GetDistrictId();
                    vm.RegionId = await _context.Districts.Where(r => r.Id == vm.DistrictId).Select(r => r.RegionId).FirstOrDefaultAsync();
                    vm.StateId = await _context.Regions.Where(r => r.Id == vm.RegionId).Select(r => r.StateId).FirstOrDefaultAsync();
                }
               
                var parameterList = new
                {
                    GroupType = vm.TypeId,
                    EnumerationAreaId = vm.EnumerationAreaId,
                    StateId = vm.StateId,
                    DistrictId = vm.DistrictId,
                    RegionId = vm.RegionId,
                    CommunityId = vm.CommunityId,
                    StartDate = vm.StartDate,
                    EndDate = vm.EndDate
                };

                var rs = await _genericService.QueryAsync<dynamic>("GetThirdPartyRegistrationDailyProductivity", parameterList, commandTimeout: 0);
                if (rs.Code == 200)
                {
                    var json = JsonConvert.SerializeObject(rs.Data);

                    var reportTitle = "Households Daily Productivity Report";

                    if (vm.ExportOption != null && vm.ExportOption.Equals("excel"))
                    {
                        DataTable dataTable = (DataTable)JsonConvert.DeserializeObject(json, (typeof(DataTable)));

                        vm.ExportOption = null;
                        return _exportService.ExportToExcel(dataTable, reportTitle);
                    }

                    ViewBag.Data = json;
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.Message;
            }


            ViewData["StateId"] = new SelectList(await _context.States.ToListAsync(), "Id", "Name", vm.StateId);
            ViewData["ReportGroupTypeId"] = this.GetProductivityReportGroupType(vm.ReportGroupTypeId);
            ViewData["ReportTypeId"] = this.GetReportType(vm.ReportTypeId);
            ViewData["EnumerationAreaId"] = new SelectList(await _context.EnumerationAreas.Where(i => i.RegistrationClosedOn != null).ToListAsync(), "Id", "Name", vm.EnumerationAreaId);
            return View(vm);
        }
    }
}
