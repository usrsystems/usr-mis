using ClosedXML.Excel;
using USR.Business.Models;
using USR.Services;
using USR.ViewModels.Enumerators;
using USR.ViewModels.NamesDictionary;


namespace USR.Web.Areas.Registration.Controllers
{
    [Area("Registration")]
    [Authorize]
    public class DevicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public readonly GenericService _genericService;
        private readonly IConfiguration _configuration;
        private readonly IExcelService _excelService;
        private readonly IFileService _fileService;
        public DevicesController(ApplicationDbContext context, GenericService genericService, IConfiguration configuration, IExcelService excelService, IFileService fileService)
        {
            _context = context;
            _genericService = genericService;
            _configuration = configuration;
            _excelService = excelService;
            _fileService = fileService;
        }

        // GET: Admin/Devices
        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(DevicesListViewModel vm)
        {
            Expression<Func<Device, bool>> filter = x => true;

            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(i => i.Name.ToLower().Contains(vm.Name.ToLower()));
            }

            if (!string.IsNullOrEmpty(vm.Serial))
            {
                filter = filter.And(i => i.SerialNumber.ToLower().Contains(vm.Serial.ToLower()));
            }

            if (vm.TypeId != null)
            {
                filter = filter.And(i => i.TypeId == vm.TypeId);
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            var inactivedays = await _context.SystemSettings.Where(x => x.key == "RECOMMENDED.DEVICE.INACTIVITY.DAYS").FirstOrDefaultAsync();
            if (inactivedays != null)
            {
               vm.RecommendedInactivityDays = Convert.ToInt32(inactivedays.Value);
            }
           
            vm.Devices = await _context.Devices
                .Include(d => d.CreatedBy)
                .Include(d => d.ModifiedBy)
                .Include(d => d.Type)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "DT")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", vm.TypeId);

            return View(vm);
        }

        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> DevicePositions(DevicesListViewModel vm)
        {
            Expression<Func<DevicePosition, bool>> filter = x => true;
            if (!string.IsNullOrEmpty(vm.Name))
            {
                filter = filter.And(i => i.Device.Name.ToLower().Contains(vm.Name.ToLower()));
            }
            if (!string.IsNullOrEmpty(vm.Serial))
            {
                filter = filter.And(i => i.Device.SerialNumber.ToLower().Contains(vm.Serial.ToLower()));
            }

            if (vm.TypeId != null)
            {
                filter = filter.And(i => i.Device.TypeId == vm.TypeId);
            }
            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            vm.DevicePositions = await _context.DevicePositions
                .Include(d => d.Device)
                .Where(x=>x.DeviceId == vm.Id)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.TypeId);

            return View(vm);
        }

        [Permission("DEVICE MANAGEMENT:ENTRY")]
        [HttpGet]
        public async Task<ActionResult> Import()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = "DeviceImport";
            string Importid = $"{timestamp}-{random}";  // Example: "20230815143045-1234"

            var status = await _context.SystemCodeDetails.FirstOrDefaultAsync(s => s.Id == 3324);
            if (status == null)
            {
                TempData["Error"] = "Invalid status code.";
                return RedirectToAction(nameof(Index));
            }

            var newImport = new MasterDevicesImport
            {
                Description = Importid,
                Status = status,
                CreatedOn = DateTime.UtcNow,
                CreatedById = User.GetUserId()
                // Set other required properties if needed
            };
            _context.MasterDevicesImports.Add(newImport);
            await _context.SaveChangesAsync();

            var model = new DevicesImportViewModel
            {
                Id = newImport.Id,
                Rows = 0,
                MasterDeviceImport = await _context.MasterDevicesImports.Include(c => c.Status).SingleOrDefaultAsync(x => x.Id == newImport.Id)
            };
            if (!string.IsNullOrEmpty(model.MasterDeviceImport.FilePath))
                return RedirectToAction("Validate", new { id = newImport.Id });
            return View(model);
        }

        public async Task<ActionResult> Import(DevicesImportViewModel vm, IFormFile uploadFile)
        {
            vm.MasterDeviceImport = await _context.MasterDevicesImports
                 .Include(c => c.Status)
                 .SingleOrDefaultAsync(x => x.Id == vm.Id);


            var template = $"{_configuration["DirectorySettings:Templates"]}DevicesImport.xlsx";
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

                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + _fileService.SanitizeFileName(uploadFile.FileName);

                    if (uploadFile.FileName.EndsWith(".xls") || uploadFile.FileName.EndsWith(".xlsx"))
                    {
                        string path = Path.Combine(_configuration["DirectorySettings:UploadsFolder"]!, fileName);
                        var folderPath = Path.Combine(_configuration["DirectorySettings:UploadsFolder"]!);

                        string x = await _fileService.SaveFileAsync(folderPath, fileName, uploadFile);

                        if (!string.IsNullOrEmpty(x))
                        {
                            vm.FilePath = path;
                            List<string> excelColumnList = _excelService.GetExcelColumnsv8(path, 0, 1).Data?.Order().ToList();
                            List<string> allowedColumnsList = _excelService.GetExcelColumnsv8(template, 0, 1).Data?.Order().ToList();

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


                            var import = await _context.MasterDevicesImports.FindAsync(vm.Id);
                            if (import is null)
                            {
                                TempData["Error"] = "Invalid Import Batch";
                                return RedirectToAction("Index");
                            }
                            import.FileName = fileName;
                            import.FilePath = path;
                            _context.MasterDevicesImports.Update(import);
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
                    vm.MasterDeviceImport = await _context.MasterDevicesImports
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
            var vm = new DevicesImportViewModel
            {
                Id = id.Value,
                Rows = 0,
                MasterDeviceImport = await _context.MasterDevicesImports.Include(c => c.Status).SingleOrDefaultAsync(x => x.Id == id)
            };
            if (string.IsNullOrEmpty(vm.MasterDeviceImport.FilePath))
                return RedirectToAction("Import", new { id });
            var sheets = _excelService.GetExcelWorksheetsv8(vm.MasterDeviceImport.FilePath);
            var devicessheet = sheets.Data.FirstOrDefault();
            StateViewModel<DataTable> uploadedData = _excelService.ExcelToDataTablev8(vm.MasterDeviceImport.FilePath, devicessheet, 1);

            if (uploadedData.Data is null || uploadedData.Data.Rows.Count == 0)
            {
                TempData["Error"] = "Error loading file. " + uploadedData.Msg;
                return View(vm);
            }
            else
            {
                try
                {
                    vm.FilePath = vm.MasterDeviceImport.FilePath;
                    DataTable tableData = uploadedData.Data;
                    vm.Table = tableData.AsEnumerable().Take(5).CopyToDataTable();
                    vm.Rows = tableData.Rows.Count;
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error loading file. " + ex.Message;
                    ElmahExtensions.RaiseError(ex);
                }
            }
            return View(vm);
        }

        public async Task<ActionResult> Download(int id)
        {
            
            XLWorkbook wb = new();
            try
            {
                StateViewModel<IEnumerable<DeviceImportError>> data = await _genericService.QueryAsync<DeviceImportError>("MasterDeviceImportPopulate", new
                {
                    UserId = User.GetUserId(),
                    Id = id,
                    Type = "DOWNLOAD"
                });

                string fileDownloadName = $"VALIDATION_DEVICE_EXCEPTIONS_{id}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                IXLWorksheet ws = wb.Worksheets.Add("VALIDATION_DECIVE_EXCEPTIONS");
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


        public async Task<ActionResult> Save(int id, DevicesImportViewModel vm)
        {
            try
            {

                StateViewModel<IdName> data = await _genericService.QuerySingleOrDefaultAsync<IdName>("MasterDeviceImportPopulate", new
                {
                    UserId = User.GetUserId(),
                    Id = id,
                    Type = "PROCESS"
                });

                if (data is { Code: 200 })
                {

                    TempData["Success"] = "The data batch has been imported and validated successfully.";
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

        [HttpPost]
        //[Permission("CREATEREGUPLOAD")]
        public async Task<ActionResult> Validate(int? id, DevicesImportViewModel vm)
        {
            if (id == null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            var import = await _context.MasterDevicesImports.SingleAsync(x => x.Id == vm.Id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }

            DataTable uploadedData = new DataTable();
            DataTable uploadedMembersData = new DataTable();
            string members = "";
            string DevicesList = "";
            try
            {
                if (import.FilePath != null)
                {
                    var sheets = _excelService.GetExcelWorksheetsv8(import.FilePath);
                    var devicessheet = sheets.Data.FirstOrDefault(x => x.Contains("Devices"));
                    uploadedData = _excelService.ExcelToDataTablev8(import.FilePath!, devicessheet, 1).Data;
                    DevicesList = JsonConvert.SerializeObject(uploadedData ?? new DataTable());


                }

                StateViewModel<IEnumerable<IdReasons>> data = await _genericService.QueryAsync<IdReasons>("MasterDeviceImportPopulate", new
                {
                    UserId = User.GetUserId(),
                    vm.Id,
                    Type = "VALIDATE",
                    ImportedData = DevicesList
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

        // GET: Admin/Devices/Details/5
        [Permission("DEVICE MANAGEMENT:VIEW")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var device = await _context.Devices
                .Include(d => d.CreatedBy)
                .Include(d => d.ModifiedBy)
                .Include(d => d.Type)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }

        [Permission("DEVICE MANAGEMENT:ENTRY")]
        public async Task<IActionResult> Create()
        {
            ViewData["APILevelId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "AndroidApiLevels")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:ENTRY")]
        public async Task<IActionResult> Create (Device device)
        {
            var serialNo = device.SerialNumber.Trim();
            if (!await _context.Devices.AnyAsync(i => i.SerialNumber == serialNo && i.IsActive))
            {

                if (ModelState.IsValid)
                {
                    device.CreatedById = User.GetUserId();
                    device.CreatedOn = DateTime.UtcNow;
                    await _genericService.AddAsync(device);

                    TempData["Success"] = "Device created successfully";
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                TempData["Error"] = "A Device with the serial number exists in the system";
            }
            ViewData["APILevelId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "AndroidApiLevels")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", device.TypeId);

            return View(device);
        }

        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var device = await _context.Devices.FindAsync(id);
            if (device == null)
            {
                return NotFound();
            }
            if (device.Blacklisted)
            {
                TempData["Info"] = "Blacklisted devices cannot be edited";
                return RedirectToAction(nameof(Index));
            }
            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", device.TypeId);
            return View(device);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Edit(int id, Device device)
        {
            if (id != device.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    device.ModifiedById = User.GetUserId();
                    device.ModifiedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(device);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await DeviceExists(device.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["TypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", device.TypeId);
            return View(device);
        }

        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var device = await _context.Devices
                .Include(d => d.CreatedBy)
                .Include(d => d.ModifiedBy)
                .Include(d => d.Type)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }

        // POST: Admin/Devices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> BlackList(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var device = await _context.Devices
                .Include(d => d.Type)
                .FirstOrDefaultAsync(m => m.Id == id);
            device.Remarks = "";
            ViewData["ReasonForBlackListingId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(c => c.ParentCode == "DeviceBlacklistingReasons")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");

            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DEVICE MANAGEMENT:MODIFIER")]
        public async Task<IActionResult> BlackList(int id, BlackListDeviceViewModel vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var device = await _context.Devices.FindAsync(vm.Id);
                try
                {

                    device.ModifiedById = User.GetUserId();
                    device.ModifiedOn = DateTime.UtcNow;
                    device.Remarks = vm.Remarks;
                    device.Blacklisted = true;
                    device.IsActive = false;
                    await _genericService.UpdateAsync(device);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await DeviceExists(device.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Message"] = "Device blacklisted successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "Device blacklisted successfully";
            return RedirectToAction(nameof(Index));

        }

        private async Task<bool> DeviceExists(int id)
        {
            return await _context.Devices.AnyAsync(e => e.Id == id);
        }
    }
}
