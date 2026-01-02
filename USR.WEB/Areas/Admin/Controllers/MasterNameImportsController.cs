

using ClosedXML.Excel;
using System.Linq.Expressions;
using USR.ViewModels.NamesDictionary;

namespace USR.WEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Permission("NAMES DICTIONARY:IMPORT NEW LIST")]
    public class MasterNameImportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _configuration;
        private readonly IExcelService _excelService;
        private readonly IFileService _fileService;

        public MasterNameImportsController(ApplicationDbContext context, IConfiguration configuration, IGenericService genericService, IExcelService excelService, IFileService fileService)
        {
            _context = context;
            _genericService = genericService;
            _configuration = configuration;
            _excelService = excelService;
            _fileService = fileService;
        }

        // GET: Admin/MasterNameImports
        public async Task<IActionResult> Index(MasterNameImportsViewModel model)
        {
            Expression<Func<MasterNameImport, bool>> filter = x => x.Id != 0;

            if (model.StatusId != null)
            {
                filter = filter.And(x => x.StatusId == model.StatusId);
            }

            model.MasterNameImports = await _context.MasterNameImports
                .Include(x => x.CreatedBy)
                .Include(x => x.ApprovedBy)
                .Include(x => x.Status)
                .Where(filter)
                .OrderByDescending(x => x.Id)
                .ToPagedListAsync(model.Page ?? 1, model.PageSize ?? 10);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(x => x.ParentCode == "BATCH_IMPORT_STATUS")
                .OrderBy(i => i.Description)
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", model.StatusId);
            ViewData["PageSize"] = this.GetPager(model.PageSize);
            return View(model);

        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            GenericImportViewModel model = new GenericImportViewModel
            {
                Id = id,
                MasterNameImport = await _context.MasterNameImports
                    .Include(x => x.CreatedBy)
                    .Include(x => x.ModifiedBy)
                    .Include(x => x.ApprovedBy)
                    .Include(x => x.Status)
                    .SingleOrDefaultAsync(x => x.Id == id),

            };
            if (model.MasterNameImport == null)
            {
                return NotFound();
            }

            return View(model);
        }

        public async Task<IActionResult> Summary(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var masterNameImport = await _context.MasterNameImports
                .Include(m => m.ApprovedBy)
                .Include(m => m.CreatedBy)
                .Include(m => m.ModifiedBy)
                .Include(m => m.Status)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (masterNameImport == null)
            {
                return NotFound();
            }

            return View(masterNameImport);
        }

        // GET: Admin/MasterNameImports/Create
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MasterNameImportCreateViewModel model)
        {
            try
            {
                var checkImport = await _genericService.QuerySingleOrDefaultAsync<IdNameCode>("AddMasterNameImport", new
                {
                    model.Name,
                    UserId = User.GetUserId(),
                    Description = model.Notes

                });
                if (checkImport.Code == 200 && checkImport.Data != null)
                {
                   
                    if (checkImport.Data.Name == "New")
                    {
                        TempData["Success"] = "Import batch added successfully. Please upload the file, validate it, and process it.";
                        return RedirectToAction("Import", new { id = checkImport.Data.Id });
                    }
                    else
                    {
                        TempData["Error"] = "Import batch could not be added successfully. Please upload the file, validate it, and process it."+ checkImport.Data.Name;
                        return View(model);
                    }
                }
                else
                {
                    TempData["Error"] = checkImport.Msg;
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }
            return View(model);
        }


        //[Permission("CREATEREGUPLOAD")]
        [HttpGet]
        public async Task<ActionResult> Import(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            var model = new GenericImportViewModel
            {
                Id = id.Value,
                Rows = 0,
                MasterNameImport = await _context.MasterNameImports.Include(c => c.Status).SingleOrDefaultAsync(x => x.Id == id)
            };
            if (!string.IsNullOrEmpty(model.MasterNameImport.FilePath))
                return RedirectToAction("Validate", new { id = id });
            return View(model);
        }

        //[Permission("CREATEREGUPLOAD")]
        public async Task<ActionResult> Import(GenericImportViewModel vm, IFormFile uploadFile)
        {
            vm.MasterNameImport = await _context.MasterNameImports
                 .Include(c => c.Status)
                 .SingleOrDefaultAsync(x => x.Id == vm.Id);


            var template = $"{_configuration["DirectorySettings:Templates"]}NAMES_DICTIONARY_TEMPLATE.xlsx";
            try
            {
                if (uploadFile is { Length: > 0 })
                {
                    var checkFile = _fileService.CheckIfValidForUpload(uploadFile, 200);
                    if (!checkFile.State)
                    {
                        TempData["Error"] = checkFile.Reason;
                        return View(vm);
                    }

                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + _fileService.SanitizeFileName(uploadFile.FileName);

                    if (uploadFile.FileName.EndsWith(".xls") || uploadFile.FileName.EndsWith(".xlsx"))
                    {
                        string path = Path.Combine(_configuration["DirectorySettings:UploadsFolder"]!, fileName);
                        var folderPath = Path.Combine(_configuration["DirectorySettings:UploadsFolder"]!);

                        string x = await _fileService.SaveFileAsync(folderPath, fileName, uploadFile);

                        if (!string.IsNullOrEmpty(x))
                        {
                            vm.FilePath = path;
                            List<string> excelColumnList = _excelService.GetExcelColumns(path, 0, 1).Data.Order().ToList();
                            List<string> allowedColumnsList = _excelService.GetExcelColumns(template, 0, 1).Data.Order().ToList();

                            List<string> matchFirst = allowedColumnsList.Except(excelColumnList).ToList();
                            List<string> matchSecond = excelColumnList.Except(allowedColumnsList).ToList();

                            string matchFileMessage = "";
                            string matchMemberFileMessage = "";
                            if (matchFirst.Any())
                            {
                                matchFileMessage += $" The following required columns are missing : <strong> {string.Join(", ", matchFirst)}.</strong> <br/><br/>";
                            }
                            if (matchSecond.Any())
                            {
                                matchFileMessage += $" The following columns in the file should be removed :  <strong>{string.Join(", ", matchSecond)}.</strong>  <br/><br/>";
                            }


                            if (!string.IsNullOrEmpty(matchFileMessage) || !string.IsNullOrEmpty(matchMemberFileMessage))
                            {
                                await _fileService.DeleteFileAsync(path);
                                TempData["Error"] = matchFileMessage + " " + matchMemberFileMessage + " Please fix and try again";
                                return RedirectToAction("Import", new { id = vm.Id });
                            }


                            var import = await _context.MasterNameImports.FindAsync(vm.Id);
                            if (import is null)
                            {
                                TempData["Error"] = "Invalid Import Batch";
                                return RedirectToAction("Index");
                            }
                            import.FileName = fileName;
                            import.FilePath = path;
                            _context.MasterNameImports.Update(import);
                            await _context.SaveChangesAsync();

                            TempData["Success"] = "Import Batch uploaded successfully";
                            return RedirectToAction("Validate", new { id = vm.Id });
                        }
                        else
                        {
                            ModelState.AddModelError("File", "This file was not saved");
                            ViewBag.Error = "This file was not saved";
                            TempData["Error"] = "This file was not saved";
                        }
                        return RedirectToAction("Import", new { id = vm.Id });
                    }
                    TempData["Error"] = "This file format is not supported";
                    vm.MasterNameImport = await _context.MasterNameImports
                        .Include(c => c.Status)
                        .SingleOrDefaultAsync(x => x.Id == vm.Id);
                    return View(vm);
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                TempData["Error"] = "Error processing uploaded file" + e.Message;
            }
            return RedirectToAction("Import", new { id = vm.Id });
        }

        [HttpGet]
        public async Task<ActionResult> Validate(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            var vm = new GenericImportViewModel
            {
                Id = id.Value,
                Rows = 0,
                MasterNameImport = await _context.MasterNameImports.Include(c => c.Status).SingleOrDefaultAsync(x => x.Id == id)
            };
            if (string.IsNullOrEmpty(vm.MasterNameImport.FilePath))
                return RedirectToAction("Import", new { id });

            var sheets = _excelService.GetExcelWorksheets(vm.MasterNameImport.FilePath);

            var beneficiariesSheet = sheets.Data.FirstOrDefault();

            StateViewModel<DataTable> uploadedData = _excelService.ExcelToDataTable(vm.MasterNameImport.FilePath, beneficiariesSheet, 1);

            if (uploadedData.Data is null || uploadedData.Data.Rows.Count == 0)
            {
                TempData["Error"] = "Error loading file. " + uploadedData.Msg;
                return View(vm);
            }
            else
            {
                try
                {
                    vm.FilePath = vm.MasterNameImport.FilePath;
                    DataTable tableData = uploadedData.Data;
                    vm.Table = tableData.AsEnumerable().Take(5).CopyToDataTable();
                    vm.Rows = tableData.Rows.Count;
                    TempData["Success"] = "File loaded successfully with " + vm.Rows + " rows.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error loading file. " + ex.Message;
                    ElmahExtensions.RaiseError(ex);
                }
            }
            return View(vm);
        }

        [HttpPost]
        //[Permission("CREATEREGUPLOAD")]
        public async Task<ActionResult> Validate(int? id, GenericImportViewModel vm)
        {
            if (id == null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            var import = await _context.MasterNameImports.SingleAsync(x => x.Id == vm.Id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }

            DataTable uploadedData = new DataTable();
            DataTable uploadedMembersData = new DataTable();
            string members = "";
            string progApplicants = "";
            try
            {
                if (import.FilePath != null)
                {
                    var sheets = _excelService.GetExcelWorksheets(import.FilePath);
                    var beneficiariesSheet = sheets.Data.Single(x => x.Contains("Names"));
                    uploadedData = _excelService.ExcelToDataTable(import.FilePath!, beneficiariesSheet, 1).Data;
                    progApplicants = JsonConvert.SerializeObject(uploadedData ?? new DataTable());


                }

                StateViewModel<IEnumerable<IdReasons>> data = await _genericService.QueryAsync<IdReasons>("MasterNameImportPopulate", new
                {
                    UserId = User.GetUserId(),
                    vm.Id,
                    Type = "VALIDATE",
                    ImportedData = progApplicants
                });

                if (data is { Code: 200 })
                {
                    vm.DataValidations = _excelService.ToDataTable(data.Data!);
                    vm.SummaryVm = data.Data.GroupBy(c => c.Reasons,
                        (key, g) => new IdName { Id = g.Count(), Name = key }).ToList();

                    vm.SummaryVm.Add(new IdName() { Id = vm.DataValidations.Rows.Count, Name = "Total" });
                    return View("Validate", vm);
                }
                else
                {
                    TempData["Error"] = $"Error uploading data {data.Msg}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error uploading data - " + ex.ToString();
                ElmahExtensions.RaiseError(ex);
            }
            return RedirectToAction("Validate", new { id = id });
        }

        [HttpGet]
        //[Permission("CREATEREGUPLOAD")]
        public async Task<ActionResult> ResetUploadFile(int? id)
        {
            var import = await _context.MasterNameImports.FindAsync(id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            await _fileService.DeleteFileAsync(import.FilePath!);
            import.FileName = "";
            import.FilePath = "";
            _context.MasterNameImports.Update(import);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Import Batch reset successfully";
            return RedirectToAction("Import", new { id });
        }

        public async Task<ActionResult> Download(int id)
        {
            var import = await _context.MasterNameImports
                .Include(c => c.StatusId)
                .SingleAsync(x => x.Id == id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }

            XLWorkbook wb = new();
            try
            {
                StateViewModel<IEnumerable<NameImportError>> data = await _genericService.QueryAsync<NameImportError>("MasterNameImportPopulate", new
                {
                    Id = id,
                    Type = "DOWNLOAD"
                });

                string fileDownloadName = $"VALIDATION_EXCEPTIONS_{import.Id}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                IXLWorksheet ws = wb.Worksheets.Add("VALIDATION_EXCEPTIONS");
                _ = ws.Cell(1, 1).InsertTable(data.Data.AsEnumerable());
                _ = ws.Columns().AdjustToContents();
                ws.Tables.FirstOrDefault()!.ShowAutoFilter = false;
                Stream spreadsheetStream = new MemoryStream();
                wb.SaveAs(spreadsheetStream);
                spreadsheetStream.Position = 0;
                return new FileStreamResult(spreadsheetStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") { FileDownloadName = fileDownloadName };
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error uploading data";
                ElmahExtensions.RaiseError(ex);
            }
            return RedirectToAction("Validate", new { id });
        }


        public async Task<ActionResult> Save(int id, GenericImportViewModel vm)
        {
            try
            {
                StateViewModel<IdName> data = await _genericService.QuerySingleOrDefaultAsync<IdName>("MasterNameImportPopulate", new
                {
                    UserId = User.GetUserId(),
                    Id = id,
                    Type = "PROCESS"
                });

                if (data is { Code: 200 })
                {

                    TempData["Success"] = "The data batch has been imported and validated successfully. Please contact your supervisor for immediate approval.";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "An error occurred while uploading the data: " + data.Msg;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while uploading the data. Contact system administrator ";
                ElmahExtensions.RaiseError(ex);
            }
            return RedirectToAction("Index");
        }


        [HttpGet]

        public async Task<IActionResult> Approve(int id)
        {
            var masterNameImport = await _context.MasterNameImports
                    .Include(x => x.CreatedBy)
                    .Include(x => x.ModifiedBy)
                    .Include(x => x.ApprovedBy)
                    .Include(x => x.Status)
                    .SingleOrDefaultAsync(x => x.Id == id && x.Status.Code == "Review");
            if (masterNameImport == null)
            {
                TempData["Error"] = "Import Batch Not Found";
                return RedirectToAction("Index");
            }
            var x1 = await _genericService.QueryAsync<NameImportError>("MasterNameImportPopulate", new { Id = id, @UserId = User.GetUserId(), Type = "DOWNLOAD" });
            GenericImportViewModel model = new GenericImportViewModel
            {
                Id = id,
                MasterNameImport = masterNameImport
            };

            model.SummaryVm = x1.Data.GroupBy(c => c.Reasons,
                (key, g) => new IdName { Id = g.Count(), Name = key }).ToList();

            model.SummaryVm.Add(new IdName() { Id = x1.Data.Count(), Name = "Total" });

            return View(model);
        }

        [HttpPost]

        public async Task<ActionResult> Approve(int id, RegistrationImportApprovalViewModel model)
        {
            try
            {
                StateViewModel<IdName> data = await _genericService.QuerySingleOrDefaultAsync<IdName>("MasterNameImportApprove", new
                {
                    UserId = User.GetUserId(),
                    Id = id,

                });

                if (data is { Code: 200 })
                {
                    TempData["Success"] = "The data batch approval successful :" + data.Data.Name;
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "An error occurred while approving the data: " + data.Msg;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while approving the data. Contact system administrator ";
                ElmahExtensions.RaiseError(ex);
            }
            return RedirectToAction("Index");
        }


    }
}
