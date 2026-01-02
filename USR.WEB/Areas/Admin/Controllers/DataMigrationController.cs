namespace USR.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DataMigrationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogService _logService;
        private readonly IEnumeratorService _enumeratorService;
        private readonly IExcelService _excelService;
        private readonly IGenericService _genericService;
        private readonly IExportService _exportService;

        public DataMigrationController(ApplicationDbContext context, IExportService exportService,
            IExcelService excelService, IConfiguration configuration, ILogService logService,
            IGenericService genericService, IEnumeratorService enumeratorService)
        {
            _context = context;
            _config = configuration;
            _logService = logService;
            _genericService = genericService;
            _enumeratorService = enumeratorService;
            _excelService = excelService;
            _exportService = exportService;
        }

        public async Task<IActionResult> Index(MigrationViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.Imports = await _context.ScopeDataImports
                .Include(i => i.FileType)
                .Include(i => i.CreatedBy)
                .Include(i => i.ApprovedBy)
                .Include(i => i.Status)
                .OrderBy(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var parameterList = new
            {
                UserId = User.GetUserId(),
            };
            var rs = await _genericService.QueryAsync<int>("GetCleanRecords", parameterList, 0);
            if (rs.Code == 200)
            {
                vm.Clean = rs.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            var result = await _genericService.QueryAsync<int>("GetHHWithExceptionRecords", parameterList, 0);
            if (result.Code == 200)
            {
                vm.TotalExceptions = result.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            return View(vm);
        }


        public IActionResult Welfare()
        {
            for (int i = 0; i < 21; i++)
            {
                //string jobId = BackgroundJob.Schedule(() => RunWelfare(), TimeSpan.Zero);
            }

            TempData["Success"] = "Welfare score being computed in the background, check after some time for progress";
            return RedirectToAction(nameof(PmtProgress));
        }

        public async Task<IActionResult> Sync()
        {
            var parameterList = new
            {
                UserId = User.GetUserId(),
            };
            var rs = await _genericService.QueryAsync<int>("SynchUsrDatabase", parameterList, 0);
            if (rs.Code == 200)
            {
                TempData["Message"] = "Data moved to USR Database successfully";
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> PmtProgress(PmtProgressVm vm)
        {
            vm.Total = await _context.Households.CountAsync();
            vm.Remaining = await _context.Households.CountAsync(i => i.WelfareScore == null);

            return View(vm);
        }

        public async Task RunWelfare()
        {
            var approvedStatus = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "HRS" && i.Code == "A")
               .FirstOrDefaultAsync();

            var ptmmodel = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PMTRegionModel" && i.Code == "National")
           .FirstOrDefaultAsync();


            var households = await _context.Households.Where(x => x.WelfareScore == null && x.StatusId == approvedStatus.Id).ToListAsync();

            if (households.Any())
            {
                foreach (var item in households)
                {
                    var parameters = new
                    {
                        HouseholdId = item.Id,
                        Category = ptmmodel.Id
                    };
                    var welfareRank = await _genericService.QuerySingleOrDefaultAsync<WelfareStatus>("WelfareScoreRun", parameters, commandTimeout: 0);
                    if (welfareRank.Code == 200)
                    {

                    }
                    else
                    {
                        TempData["Error"] = "PMT Could not be calculated successfully. Please try again.";
                    }
                }

                TempData["Message"] = "PMT Calculated Successfully.";
            }

        }


        public async Task<IActionResult> Households(MigrationViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.Imports = await _context.ScopeDataImports.ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        public async Task<IActionResult> Members(MigrationViewModel vm)
        {
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.Imports = await _context.ScopeDataImports.ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            return View(vm);
        }

        public async Task<IActionResult> Approve(int id)
        {
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            var vm = new MigrationViewModel
            {
                Import = import
            };
            return View(vm);
        }

        public async Task<IActionResult> RelaxRule(int id, int ruleid)
        {
            var import = await _context.ScopeDataImports
                .Include(i => i.FileType)
                .SingleAsync(i => i.Id == id);

            MigrationViewModel vm = new();

            if (import.FileType.Description.Contains("Members"))
            {
                vm.SummaryException = await _context.CrfHouseholdMemberExceptionView.Where(i => i.RuleId == ruleid)
                    .GroupBy(i => new { i.Exception, i.RuleId })
                    .Select(i => new MigrationViewModel
                    {
                        RuleId = i.Key.RuleId,
                        Exception = i.Key.Exception,
                        AffectedRecords = i.Count(),
                        AffectedHouseholds = i.Select(x => x.HHParentKey).Distinct().Count()
                    })
                    .FirstOrDefaultAsync();

                vm.FileTypeId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Import Type" && i.Code == "Household Members").Select(x => x.Id).FirstOrDefaultAsync();
                ViewData["Title"] = "Households  Members Data";
            }
            else
            {
                vm.SummaryException = await _context.CrfHouseholdExceptionView.Where(i => i.RuleId == ruleid)
                    .GroupBy(i => new { i.Exception, i.RuleId })
                    .Select(i => new MigrationViewModel
                    {
                        RuleId = i.Key.RuleId,
                        Exception = i.Key.Exception,
                        AffectedRecords = i.Count(),
                        AffectedHouseholds = i.Count()
                    })
                    .FirstOrDefaultAsync();

                vm.FileTypeId = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Import Type" && i.Code == "Households").Select(x => x.Id).FirstOrDefaultAsync();
                ViewData["Title"] = "Households  Data";
            }

            var parameterList = new
            {
                UserId = User.GetUserId(),
            };
            var rs = await _genericService.QueryAsync<int>("GetHHWithExceptionRecords", parameterList, 0);
            if (rs.Code == 200)
            {
                vm.TotalExceptions = rs.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = rs.Msg;
            }

            vm.Id = id;
            return View(vm);
        }


        public async Task<IActionResult> ApproveConfirmed(MigrationViewModel vm)
        {
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == vm.Id);

            import.ApprovedOn = DateTime.UtcNow;
            import.ApprovedById = User.GetUserId();
            import.StatusId = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "FeedbackUpdatesStatus" && i.Code == "Approved")
                .Select(i => i.Id)
                .SingleAsync();

            if (import.FileType.Description.Contains("Members"))
            {
                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    FileId = vm.Id,
                };
                var rs = await _genericService.QueryAsync<int>("CRFDataImportMembersSet", parameterList, 0);
                if (rs.Code == 200)
                {
                    TempData["Message"] = "Data approved and imported successfully.";
                    _genericService.Update(import);
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }
            }
            else
            {
                var parameterList = new
                {
                    UserId = User.GetUserId(),
                    FileId = vm.Id,
                };
                var rs = await _genericService.QueryAsync<int>("CRFDataImportHouseholdsSet", parameterList, 0);
                if (rs.Code == 200)
                {
                    await _genericService.UpdateAsync(import);
                    TempData["Message"] = "Data approved and imported successfully.";
                }
                else
                {
                    TempData["Error"] = rs.Msg;
                }
            }

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> RuleRelaxConfirmed(MigrationViewModel vm)
        {
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == vm.Id);
            var statusId = await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "FeedbackUpdatesStatus" && i.Code == "Pending")
                .Select(i => i.Id)
                .SingleAsync();
            var filetype = await _context.SystemCodeDetailView.FirstOrDefaultAsync(i => i.Id == vm.FileTypeId);
            if (import != null)
            {
                if (filetype.Code == "Household Members")
                {
                    var parameterList = new
                    {
                        Id = vm.Id,
                        RuleId = vm.SummaryException.RuleId,
                        StatusId = statusId,
                        FileTypeId = vm.FileTypeId
                    };

                    var rs = await _genericService.QueryAsync<int>("CRFDataImportRelaxMembersRuleSet", parameterList, 0);
                    if (rs.Code == 200)
                    {
                        TempData["Message"] = "Members Exception rule relaxed successfully.";
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }
                else
                {
                    var parameterList = new
                    {
                        Id = vm.Id,
                        RuleId = vm.SummaryException.RuleId,
                        StatusId = statusId,
                        FiletypeId = vm.FileTypeId,
                        UserId = User.GetUserId()
                    };
                    var rs = await _genericService.QueryAsync<int>("CRFDataImportRelaxRuleSet", parameterList);
                    if (rs.Code == 200)
                    {
                        TempData["Message"] = "Households Exception rule relaxed successfully.";
                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Details(MigrationViewModel vm)
        {
            try
            {
                var page = vm.Page ?? 1;
                var pageSize = vm.PageSize ?? 100;
                var import = await _context.ScopeDataImports
                    .Include(i => i.FileType)
                    .SingleAsync(i => i.Id == vm.Id);
                if (import.FileType.Description.Contains("Members"))
                {
                    var members = await _context.CrfHouseholdMembers
                        .Include(x => x.Import)
                        .Where(i => i.ImportId == vm.Id)
                        .ToPagedListAsync(page, pageSize);

                    vm.Data = JsonConvert.SerializeObject(members);

                    ViewBag.Pages = this.GetReportsPages(members.PageCount, page);
                    ViewBag.PageSize = this.GetReportsPager(vm.PageSize);

                    ViewData["Title"] = "Households  Members Data";
                }
                else
                {
                    var household = await _context.CrfHouseholds
                        .Where(i => i.ImportId == vm.Id)
                        .ToPagedListAsync(page, pageSize);
                    ViewBag.Pages = this.GetReportsPages(household.PageCount, page);

                    vm.Data = JsonConvert.SerializeObject(household);

                    ViewBag.Pages = this.GetReportsPages(household.PageCount, page);
                    ViewBag.PageSize = this.GetReportsPager(vm.PageSize);

                    ViewData["Title"] = "Households  Data";
                }


                return View(vm);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                return View(vm);
            }
        }

        public async Task<IActionResult> Report(MigrationViewModel vm)
        {
            var page = vm.Page ?? 1;
            var pageSize = vm.PageSize ?? 100;
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == vm.Id);


            if (import.FileType.Description.Contains("Members"))
            {
                var data = await _context.CrfHouseholdMemberExceptionView
                    .Where(i => i.Exception == vm.Exception || vm.Exception == null).ToPagedListAsync(page, pageSize);
                ViewBag.Pages = this.GetReportsPages(data.PageCount, page);
                vm.Data = JsonConvert.SerializeObject(data);

                var exceptions = await _context.CrfHouseholdMemberExceptionView.Where(i => i.ImportId == vm.Id)
                    .GroupBy(i => i.Exception)
                    .Select(i => new
                    {
                        Exception = i.Key,
                        AffectedRecords = i.Count(),
                        Name = $"{i.Key} ({i.Count()})"
                    })
                    .ToListAsync();
                ViewData["Exception"] = new SelectList(exceptions, "Exception", "Name", vm.Exception);

                ViewData["Title"] = "Members Data Exceptions";
            }
            else
            {
                var data = await _context.CrfHouseholdExceptionView
                    .Where(i => i.Exception == vm.Exception || vm.Exception == null).ToPagedListAsync(page, pageSize);
                ViewBag.Pages = this.GetReportsPages(data.PageCount, page);
                vm.Data = JsonConvert.SerializeObject(data);
                @ViewData["Title"] = "Households Data Exceptions";

                var exceptions = await _context.CrfHouseholdExceptionView.Where(i => i.ImportId == vm.Id)
                    .GroupBy(i => i.Exception)
                    .Select(i => new
                    {
                        Exception = i.Key,
                        AffectedRecords = i.Count(),
                        Name = $"{i.Key} ({i.Count()})"
                    })
                    .ToListAsync();
                ViewData["Exception"] = new SelectList(exceptions, "Exception", "Name", vm.Exception);
            }

            ViewBag.PageSize = this.GetReportsPager(vm.PageSize);
            return View(vm);
        }

        public async Task<IActionResult> Summary(int id)
        {
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            if (import.FileType.Description.Contains("Members"))
            {
                var members = await _context.CrfHouseholdMemberExceptionView.Where(i => i.ImportId == id)
                    .GroupBy(i => new { i.Exception, i.RuleId })
                    .Select(i => new
                    {
                        RuleId = i.Key.RuleId,
                        Exception = i.Key.Exception,
                        AffectedRecords = i.Count(),
                        AffectedHouseholds = i.Select(x => x.HHParentKey).Distinct().Count()
                    })
                    .ToListAsync();
                ViewBag.Data = JsonConvert.SerializeObject(members);
                ViewData["Title"] = "Households  Members Data";
            }
            else
            {
                var household = await _context.CrfHouseholdExceptionView.Where(i => i.ImportId == id)
                    .GroupBy(i => new { i.Exception, i.RuleId })
                    .Select(i => new
                    {
                        RuleId = i.Key.RuleId,
                        Exception = i.Key.Exception,
                        AffectedRecords = i.Count()
                    })
                    .ToListAsync();
                ViewBag.Data = JsonConvert.SerializeObject(household);
                ViewData["Title"] = "Households  Data";
            }

            return View();
        }

        public async Task<IActionResult> DownloadClean(int id)
        {
            try
            {
                var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
                if (import.FileType.Description.Contains("Members"))
                {
                    string fileName =
                        $"Clean_Households_HouseholdMembers_{DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss")}";
                    var data = await _context.ValidCrfHouseholdMembersView.ToListAsync();
                    return _exportService.ExportToExcel(data, fileName);
                }
                else
                {
                    string fileName = $"Clean_Households_{DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss")}";
                    var data = await _context.ValidCrfHouseholdsView.ToListAsync();
                    return _exportService.ExportToExcel(data, fileName);
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = "Error Downloading Clean List" + ex.Message.ToString();
                return RedirectToAction(nameof(Index));
            }
        }


        public async Task<IActionResult> DownloadExceptions(int id)
        {
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            if (import.FileType.Description.Contains("Members"))
            {
                string fileName =
                    $"Exceptions_Households_Members_{DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss")}";
                var data = await _context.CrfHouseholdMemberExceptionView.ToListAsync();
                return _exportService.ExportToExcel(data, fileName);
            }

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> HouseholdMembersSummaryExceptions(MigrationViewModel vm, int id)
        {
            var pageSize = vm.PageSize ?? 200;
            var page = vm.Page ?? 1;
            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            if (import == null)
            {
                return NotFound();
            }
            else
            {
                vm.HouseholdMemberExceptions = await _context.CrfHouseholdMemberExceptionSummaryView
                    .Where(i => i.ImportId == id)
                    .ToPagedListAsync(page, pageSize);
                ViewData["Title"] = "Households  Data";
            }


            var parameterList = new
            {
                UserId = User.GetUserId(),
            };
            var result = await _genericService.QueryAsync<int>("GetHHWithExceptionRecords", parameterList, 0);
            if (result.Code == 200)
            {
                vm.TotalExceptions = result.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = result.Msg;
            }

            vm.Id = id;
            return View(vm);
        }


        public async Task<IActionResult> HouseholdSummaryExceptions(MigrationViewModel vm, int id)
        {
            var pageSize = vm.PageSize ?? 200;
            var page = vm.Page ?? 1;

            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            if (import == null)
            {
                return NotFound();
            }
            else
            {
                vm.HouseholdSummaryExceptions = await _context.CRFHouseholdExceptionSummaryView
                    .Where(i => i.ImportId == id)
                    .ToPagedListAsync(page, pageSize);
                ViewData["Title"] = "Households  Data";
            }

            var parameterList = new
            {
                UserId = User.GetUserId(),
            };

            var result = await _genericService.QueryAsync<int>("GetHHWithExceptionRecords", parameterList, 0);
            if (result.Code == 200)
            {
                vm.TotalExceptions = result.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = result.Msg;
            }

            vm.Id = id;

            return View(vm);
        }

        public async Task<IActionResult> SummaryExceptions(MigrationViewModel vm, int id)
        {
            var pageSize = vm.PageSize ?? 200;
            var page = vm.Page ?? 1;

            var import = await _context.ScopeDataImports.Include(i => i.FileType).SingleAsync(i => i.Id == id);
            if (import == null)
            {
                return NotFound();
            }
            else
            {
                if (import.FileType.Description.Contains("Members"))
                {
                    vm.HouseholdMemberExceptions = await _context.CrfHouseholdMemberExceptionSummaryView
                        .Where(i => i.ImportId == id)
                        .ToPagedListAsync(page, pageSize);
                    ViewData["Title"] = "Households  Members Data";
                }
                else
                {
                    vm.HouseholdSummaryExceptions = await _context.CRFHouseholdExceptionSummaryView
                        .Where(i => i.ImportId == id)
                        .ToPagedListAsync(page, pageSize);
                    ViewData["Title"] = "Households  Data";
                }
            }


            var parameterList = new
            {
                UserId = User.GetUserId(),
            };
            var result = await _genericService.QueryAsync<int>("GetHHWithExceptionRecords", parameterList, 0);
            if (result.Code == 200)
            {
                vm.TotalExceptions = result.Data.FirstOrDefault();
            }
            else
            {
                TempData["Error"] = result.Msg;
            }

            vm.Id = id;

            return View(vm);
        }
        /*
        public async Task<IActionResult> Members(string id)
        {
            var vm = new MigrationV2ViewModel
            {
                Household = await _context.CrfHouseholds.FindAsync(id),
                Members = await _context.CrfHouseholdMembers.Where(i => i.ParentKey == id).ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Create()
        {
            ViewData["StateId"] = new SelectList(_context.States, "Id", "Name");
            return View();
        }
        */

        public async Task<IActionResult> Import(int id)
        {
            ViewData["FileTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Import Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id",
                    "Description");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Import(MigrationImportViewModel vm, IFormFile uploadFile)
        {
            try
            {
                if (uploadFile != null && uploadFile.Length > 0)
                {
                    var filetype = await _context.SystemCodeDetails.Where(x => x.Id == vm.FileTypeId)
                        .FirstOrDefaultAsync();
                    var path = string.Empty;

                    if (filetype.Description.Contains("Members"))
                    {
                        path = $"{_config.GetSection("DirectorySettings:MembersMigrationSharedFilesFolder").Value}";
                    }
                    else
                    {
                        path = $"{_config.GetSection("DirectorySettings:HouseholdsMigrationSharedFilesFolder").Value}";
                    }

                    var fileName = DateTime.UtcNow.AddHours(3).ToString("yyyyMMddHHmmss") + "_";

                    if (!string.IsNullOrEmpty(vm.FileName))
                    {
                        vm.FileName = fileName + vm.FileName + Path.GetExtension(uploadFile.FileName);
                    }
                    else
                    {
                        vm.FileName = fileName + uploadFile.FileName;
                    }

                    vm.FilePath = path + vm.FileName;
                    vm.FileTypeId = vm.FileTypeId;
                    var stream = new FileStream(vm.FilePath, FileMode.Create);
                    await uploadFile.CopyToAsync(stream);

                    StateViewModel<DataTable> uploadedData = _excelService.ExcelToDataTable(vm.FilePath, 1);
                    DataTable tableData = uploadedData.Data;
                    vm.Table = tableData.AsEnumerable().Take(10).CopyToDataTable();
                    vm.Rows = tableData.Rows.Count;
                    return View(vm);
                }
                else
                {
                    ModelState.AddModelError("Missing File", "Please upload your file");
                }

                return View(vm);
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                return View(vm);
            }
        }

        public async Task<IActionResult> ImportSave(MigrationImportViewModel vm)
        {
            try
            {
                StateViewModel<DataTable> uploadedData = _excelService.ExcelToDataTable(vm.FilePath, 1);

                DataTable tableData = uploadedData.Data;
                foreach (DataColumn column in tableData.Columns)
                {
                    tableData.Columns[column.ColumnName].ColumnName = column.ColumnName.ToLower().Replace("-", "_")
                        .Replace(" ", "_").Replace("/", "")
                        .Replace("(", "").Replace(")", "").Replace("displacement_", "")
                        .Replace("applicant_data_applicant_", "")
                        .Replace("applicant_data_", "")
                        .Replace("sources_of_income_", "")
                        .Replace("_", "");
                }

                var FileTypeDetail = await _context.SystemCodeDetailView.SingleAsync(i => i.ParentCode == "Import Type" && i.Code == "Households");

                // File Types
                if (vm.FileTypeId == FileTypeDetail.Id) // Households
                {
                    var datajson = JsonConvert.SerializeObject(tableData);

                    var parameterList = new
                    {
                        FileTypeId = vm.FileTypeId,
                        CRFVersion = vm.CRFVersion,
                        Phase = vm.Phase,
                        UserId = User.GetUserId(),
                        CRFHouseholdJson = datajson
                    };

                    var dataimportresponse = await _genericService.QuerySingleOrDefaultAsync<int>("AddEditImportCRFHouseholds",
                            parameterList, commandTimeout: 0);
                    if (dataimportresponse.Code == 200)
                    {
                        TempData["Message"] = "Data  imported successfully";
                    }
                    else
                    {
                        TempData["Error"] = "Data  imported could not be processed successfully -" + dataimportresponse.Msg;
                    }
                }
                else
                {
                    var data = tableData.DataTableToList<CrfHouseholdMember>().ToList();

                    string json = JsonConvert.SerializeObject(data);

                    var parameterList = new
                    {
                        FileTypeId = vm.FileTypeId,
                        CRFVersion = vm.CRFVersion,
                        Phase = vm.Phase,
                        UserId = User.GetUserId(),
                        CRFHouseholdMemberJson = json,
                        EffectiveDate = vm.EffectiveDate
                    };

                    var dataimportresponse =
                        await _genericService.QuerySingleOrDefaultAsync<int>("AddEditImportCRFHouseholdMembers",
                            parameterList, commandTimeout: 0);
                    if (dataimportresponse.Code == 200)
                    {
                        TempData["Message"] = "Data Imported Successfully";
                    }
                    else
                    {
                        TempData["Error"] = "Data  imported could not be processed successfully -" + dataimportresponse.Msg;
                    }
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                TempData["Error"] = ex.StackTrace.ToString();
            }

            return RedirectToAction(nameof(Index));
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }

            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }

                dataTable.Rows.Add(values);
            }

            //put a breakpoint here and check datatable
            return dataTable;
        }
    }

    public static class ListExtensions
    {
        public static IEnumerable<List<T>> Chunk<T>(this List<T> source, int chunkSize)
        {
            for (int i = 0; i < source.Count; i += chunkSize)
            {
                yield return source.GetRange(i, Math.Min(chunkSize, source.Count - i));
            }
        }
    }
}