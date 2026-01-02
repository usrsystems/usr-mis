using ClosedXML.Excel;
using System.Net;
using USR.ViewModels.Feedback;
using USR.ViewModels.NamesDictionary;

namespace USR.Web.Areas.Feedback.Controllers
{
    [Area("Feedback")]
    [Authorize]
    [Permission("FEEDBACK UPDATES:VIEW")]
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        private readonly IConfiguration _configuration;
        private readonly IExcelService _excelService;
        private readonly IFileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        public FeedbackController(ApplicationDbContext context, IConfiguration configuration, IGenericService genericService, IExcelService excelService, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment, IFileService fileService)
        {
            _context = context;
            _genericService = genericService;
            _configuration = configuration;
            _excelService = excelService;
            _fileService = fileService;
            _userManager = userManager;
            _environment = environment;
        }



        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> Index(FeedbackUpdateListViewModel vm)
        {

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;

            Expression<Func<FeedbackUpdate, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(vm.FileName))
            {
                filter = filter.And(i => i.FileName.ToLower().Contains(vm.FileName.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(vm.UploadedBy))
            {
                filter = filter.And(i => i.CreatedBy.UserName.ToLower().Contains(vm.UploadedBy.ToLower()));
            }

            if (vm.StatusId.HasValue)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId.Value);
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            var currentUser = await _userManager.Users.Include(u => u.Role).Where(u => u.UserName == User.GetUserName()).FirstOrDefaultAsync();

            //Don't comment this please!!!
            if (currentUser != null && currentUser.Role != null && currentUser.Role.Name.ToLower().Contains("admin"))
            {
                vm.FeedbackUpdates = await _context.FeedbackUpdates
                    .Include(f => f.Status)
                    .Include(f => f.CreatedBy)
                    .Where(filter)
                    .ToPagedListAsync(page, pageSize);
                return View(vm);
            }
            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "FeedbackUpdatesStatus").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            filter = filter.And(f => f.CreatedById == currentUser.Id);

            vm.FeedbackUpdates = await _context.FeedbackUpdates
                .Include(f => f.Status)
                .Include(f => f.CreatedBy)
                .Where(filter)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }



        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> Details(int id)
        {
            FeedBackViewModel vm = new();

            var pageSize = vm.PageSize ?? 10;
            var page = vm.Page ?? 1;


            vm.FeedbackUpdate = await _context.FeedbackUpdates.Where(x => x.Id == id).FirstOrDefaultAsync();

            vm.FeedbackUpdateDetails = await _context.FeedbackUpdateDetails
            .Include(x => x.FeedbackUpdate)
            .Include(x => x.Programme)
            .Include(f => f.FeedbackUpdate.CreatedBy)
            .Include(f => f.FeedbackUpdate.Status)
            .Where(f => f.FeedbackUpdateId == id)
            .ToPagedListAsync(page, pageSize);


            return View(vm);
        }


        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> Benefits(int id)
        {
            var feedbackUpdate = await _context
                .FeedBackBenefits.Where(x => x.DetailId == id)
                .Include(f => f.BenefitType)
                .ToListAsync();
            if (feedbackUpdate == null)
            {
                return NotFound();
            }

            return View(feedbackUpdate);
        }


        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> EnrolmentBenefits(int id)
        {
            var details = await _context
                .HouseholdEnrolmentDetails.Where(x => x.HouseholdEnrolmentId == id)
                .Include(f => f.BenefitType)
                .ToListAsync();
            if (details == null)
            {
                return NotFound();
            }

            return View(details);
        }


        [Permission("FEEDBACK UPDATES:APPROVAL")]
        public async Task<IActionResult> Reject(int id)
        {
            var feedbackUpdate = await _context.FeedbackUpdates.Include(f => f.CreatedBy).Include(f => f.Status).Where(f => f.Id == id).FirstOrDefaultAsync();
            if (feedbackUpdate == null)
            {
                return NotFound();
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "FeedbackUpdatesStatus").Where(c => c.Code == "Rejected").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(feedbackUpdate);
        }

        [Permission("FEEDBACK UPDATES:APPROVAL")]
        public async Task<IActionResult> Approve(int id)
        {
            var feedbackUpdate = await _context.FeedbackUpdates.Include(f => f.CreatedBy).Include(f => f.Status).Where(f => f.Id == id).FirstOrDefaultAsync();
            if (feedbackUpdate == null)
            {
                return NotFound();
            }

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "FeedbackUpdatesStatus" && i.Code == "Approved")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");

            return View(feedbackUpdate);
        }

        [Permission("FEEDBACK UPDATES:APPROVAL")]
        public async Task<IActionResult> Approval(FeedbackUpdate viewModel)
        {
            if (ModelState.IsValid)
            {
                var feedbackUpdate = await _context.FeedbackUpdates.Where(f => f.Id == viewModel.Id).FirstOrDefaultAsync();
                if (feedbackUpdate == null)
                {
                    return NotFound();
                }

                var parameterList = new
                {
                    Id = feedbackUpdate.Id,
                    StatusId = viewModel.StatusId,
                    ApprovalNotes = viewModel.StatusChangeRemarks,
                    ApprovedById = User.GetUserId(),
                };

                var apiresponse = await _genericService.QuerySingleOrDefaultAsync<ApiStatus>("ApproveFeedBackUpdates", parameterList, 0).ConfigureAwait(false);
                if (apiresponse.Code == 200)
                {
                    TempData["MESSAGE"] = "Feedback details approved successfully";
                    TempData["KEY"] = "success";
                }
                else
                {
                    TempData["Error"] = "Feedback details could not be approved successfully\n" + apiresponse.Msg;
                    TempData["KEY"] = "Error";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [Permission("FEEDBACK UPDATES:APPROVAL")]
        public async Task<IActionResult> RejectConfirmed(FeedbackUpdate viewModel)
        {
            if (ModelState.IsValid)
            {
                var feedbackUpdate = await _context.FeedbackUpdates.Where(f => f.Id == viewModel.Id).FirstOrDefaultAsync();
                if (feedbackUpdate == null)
                {
                    return NotFound();
                }

                var parameterList = new
                {
                    Id = feedbackUpdate.Id,
                    StatusId = viewModel.StatusId,
                    ApprovalNotes = viewModel.StatusChangeRemarks,
                    ApprovedById = User.GetUserId(),
                };

                var apiresponse = await _genericService.QuerySingleOrDefaultAsync<ApiStatus>("ApproveFeedBackUpdates", parameterList, 0).ConfigureAwait(false);
                if (apiresponse.Code == 200)
                {
                    TempData["MESSAGE"] = "Feedback details rejected successfully";
                    TempData["KEY"] = "success";
                }
                else
                {
                    TempData["Error"] = "Feedback details could not be rejected successfully\n" + apiresponse.Msg;
                    TempData["KEY"] = "Error";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [Permission("FEEDBACK UPDATES:DOWNLOAD")]
        public IActionResult Template()
        {
            var templateDirectory = Path.Combine(_environment.WebRootPath, "FeedbackTemplates");
            if (!Directory.Exists(templateDirectory))
            {
                Directory.CreateDirectory(templateDirectory);
            }

            var fileName = "FeedbackTemplate.xlsx";
            var filePath = Path.Combine(templateDirectory, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                using var wbook = new XLWorkbook();
                var ws = wbook.Worksheets.Add("Enrolment List");

                ws.Cell("A1").Value = "SRN";
                ws.Cell("B1").Value = "FirstName";
                ws.Cell("C1").Value = "MiddleName";
                ws.Cell("D1").Value = "LastName";
                ws.Cell("E1").Value = "FourthName";
                ws.Cell("F1").Value = "Member Srn";
                ws.Cell("G1").Value = "Gender(Male-Female)";
                ws.Cell("H1").Value = "Beneficiary PhoneNumber";
                ws.Cell("I1").Value = "Beneficiary No";
                ws.Cell("J1").Value = "Geographical Location";
                ws.Cell("K1").Value = "Programme Code";
                ws.Cell("L1").Value = "Programme Name";
                ws.Cell("M1").Value = "Enrolment Date (dd-MMM-yyyy)";
                ws.Cell("N1").Value = "Benefits Type(Cash-InKind)";
                ws.Cell("O1").Value = "Benefit Amount ";
                ws.Cell("P1").Value = "Benefit Name ";
                ws.Cell("Q1").Value = "Date Received (dd-MMM-yyyy)";
                ws.Columns().AdjustToContents();

                var range = ws.Range("A1:Q1");

                foreach (var cell in range.Cells())
                {
                    cell.Style.Font.Bold = true;
                }

                wbook.SaveAs(filePath);
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/vnd.ms-excel", fileName);
        }

        [Permission("FEEDBACK UPDATES:UPLOAD")]
        [HttpGet]
        public IActionResult FileUpload()
        {
            return View();
        }



        [Permission("FEEDBACK UPDATES:UPLOAD")]
        public IActionResult Create()
        {
            return View();
        }

        [Permission("FEEDBACK UPDATES:UPLOAD")]
        [HttpPost]
        public async Task<IActionResult> Create(FeedBackCreateViewModel model)
        {
            try
            {
                var x = await _genericService.QuerySingleOrDefaultAsync<IdName>("AddEditFeedbackUpdate", new
                {
                    UserId = User.GetUserId(),
                });
                if (x.Code == 200)
                {
                    TempData["Success"] = "Batch created successfully. Import the file";

                    return RedirectToAction("Import", new { id = x.Data.Id });
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }

            return View();
        }

        [Permission("FEEDBACK UPDATES:UPLOAD")]
        [HttpPost]
        public async Task<IActionResult> FileUpload(IFormFile file)
        {
            //reject the file if greater then 400KB
            var maxSize = 409600;
            if (file.Length > maxSize)
            {
                var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(file.FileName))} is larger than {maxSize / 1024} KB.";

                ModelState.AddModelError("", error);
                return View();
            }

            if (file == null || file.ContentType != "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                var error = $"The file {WebUtility.HtmlEncode(Path.GetFileName(file.FileName))} format is incorrect.";

                ModelState.AddModelError("", error);
                return View();
            }

            var feedbackUpdateStatus = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "FeedbackUpdatesStatus").Where(x => x.Code == "Pending").FirstOrDefaultAsync();
            if (feedbackUpdateStatus == null)
            {
                ModelState.AddModelError("", "Feedback Updates Status not defined in System Codes.");
                return View();
            }

            try
            {
                if (file != null && file.Length > 0)
                {
                    var fileName = $@"{DateTime.Now:yyyymmddhhmm}_{file.FileName}";

                    var uploadDirectory = Path.Combine(_environment.WebRootPath, "FeedbackUploads");
                    if (!Directory.Exists(uploadDirectory))
                    {
                        Directory.CreateDirectory(uploadDirectory);
                    }

                    var filePath = Path.Combine(uploadDirectory, fileName);
                    var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream).ConfigureAwait(false);
                    stream.Close();

                    List<FeedBackUploadViewModel> feedbackUpdateDetails = new();

                    using XLWorkbook workBook = new(filePath);
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    var totalRows = workSheet.RowsUsed().Count();
                    if (totalRows > 10001)
                    {
                        var error = $"The number of updates [{totalRows}] exceeds 10,000";

                        ModelState.AddModelError("", error);
                        return View();
                    }

                    foreach (IXLRow row in workSheet.RowsUsed())
                    {
                        var rowNumber = row.RowNumber() + 1;

                        if (row.RowNumber() == 1) continue;
                        //"A1" = "SRN";
                        if (string.IsNullOrWhiteSpace(row.Cell(1).Value.ToString()))
                        {
                            var error = $"SRN is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var srn = row.Cell(1).Value.ToString();
                        var srnExists = await _context.Households.Where(h => h.Srn == srn).FirstOrDefaultAsync();
                        if (srnExists == null)
                        {
                            var error = $"Household with SRN {srn} does not exist";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        //"B1" = "First Name ";
                        if (string.IsNullOrWhiteSpace(row.Cell(2).Value.ToString()))
                        {
                            var error = $"First Name is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }
                        var firstName = row.Cell(2).Value.ToString();

                        //"C1" = "Middle Name ";
                        if (string.IsNullOrWhiteSpace(row.Cell(3).Value.ToString()))
                        {
                            var error = $"Middle Name is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var middleName = row.Cell(3).Value.ToString();

                        //"D1" = "Last Name ";
                        if (string.IsNullOrWhiteSpace(row.Cell(4).Value.ToString()))
                        {
                            var error = $"Last Name is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var lastName = row.Cell(4).Value.ToString();

                        //"E1" = "Other Names";
                        if (string.IsNullOrWhiteSpace(row.Cell(5).Value.ToString()))
                        {
                            var error = $"Other Names is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }
                        var fourthname = row.Cell(5).Value.ToString();

                        var memberSRN = row.Cell(6).Value.ToString();

                        var gender = row.Cell(7).Value.ToString();
                        var genderOptions = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex" && i.Code == gender).FirstOrDefaultAsync();
                        if (genderOptions == null)
                        {
                            var error = $"The Gender {gender} is not defined. Please provide valid gender options";

                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var benephoneNumber = row.Cell(8).Value.ToString();
                        if (string.IsNullOrEmpty(benephoneNumber))
                        {
                            var error = $"The Beneficiary Phone No is not defined. Please provide valid Beneficiary Phone No";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var benepNumber = row.Cell(9).Value.ToString();
                        if (string.IsNullOrEmpty(benepNumber))
                        {
                            var error = $"The Beneficiary  No is not defined. Please provide valid Beneficiary  No";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var geographicallocations = row.Cell(10).Value.ToString();
                        if (string.IsNullOrEmpty(geographicallocations))
                        {
                            var error = $"The Beneficiary  Geographical Location is not defined. Please provide valid Beneficiary  Geographical Location";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var programmeCode = row.Cell(11).Value.ToString();
                        //check if programme code is defined
                        var programme = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Programmes").Where(c => c.Code == programmeCode).FirstOrDefaultAsync();
                        if (programme == null)
                        {
                            var error = $"Programme {programmeCode} not defined. Please contact your supervisor for further assistance";

                            ModelState.AddModelError("", error);
                            return View();
                        }

                        if (string.IsNullOrWhiteSpace(row.Cell(12).Value.ToString()))
                        {
                            var error = $"Programme Name is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }
                        var programmeName = row.Cell(12).Value.ToString();

                        //"H1" = "Enrolment date (dd-MMM-yyyy)";
                        if (string.IsNullOrWhiteSpace(row.Cell(13).Value.ToString()))
                        {
                            var error = $"Enrolment Date is required";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var enrolmentDateValue = row.Cell(13).Value.ToString();
                        if (!DateTime.TryParse(enrolmentDateValue, out DateTime enrolmentDate))
                        {
                            var error = $"Enrolment Date [{enrolmentDateValue}] is invalid.";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var benefitType = row.Cell(14).Value.ToString();
                        var definedbenefittype = await _context.SystemCodeDetailView.Where(i => i.ParentCode == "BenefitTypes").Where(c => c.Code == benefitType).FirstOrDefaultAsync();
                        if (definedbenefittype == null)
                        {
                            var error = $"Benefit Type {definedbenefittype} is not defined. Please provide  valid Benefit Type";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var benefitAmount = row.Cell(15).Value.ToString();
                        if (benefitAmount == null)
                        {
                            var error = $"Benefit Amount {definedbenefittype} is not defined. Please provide  valid Benefit Amount";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var benefitName = row.Cell(16).Value.ToString();
                        if (benefitName == null)
                        {
                            var error = $"Benefit Name {benefitName} is not defined. Please provide  valid Benefit Name";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        var datereceived = row.Cell(17).Value.ToString();
                        if (!DateTime.TryParse(datereceived, out DateTime PaidDate))
                        {
                            var error = $"Date Received  [{datereceived}] is invalid.";
                            ModelState.AddModelError("", error);
                            return View();
                        }

                        FeedBackUploadViewModel feedbackUpdateDetail = new()
                        {
                            HouseholdSrn = srn,
                            FirstName = firstName,
                            MiddleName = middleName,
                            LastName = lastName,
                            FourthName = fourthname,
                            EnrolmentDate = Convert.ToDateTime(enrolmentDate),
                            RegistrationDate = Convert.ToDateTime(srnExists.CreatedOn),
                            MemberSrn = memberSRN,
                            Gender = gender,
                            BenePhoneNumber = benephoneNumber,
                            BeneficiaryNo = benepNumber,
                            GeographicalLocation = geographicallocations,
                            ProgrammeCode = programmeCode,
                            Benefits = new List<Benefit>
                            {
                                  new Benefit
                                    {
                                        BenefitName =benefitName,
                                        BenefitType = benefitType,
                                        Amount = Convert.ToDecimal(benefitAmount),
                                        DateReceived = Convert.ToDateTime(datereceived),
                                    }
                            }
                        };

                        feedbackUpdateDetails.Add(feedbackUpdateDetail);
                    }


                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Records = feedbackUpdateDetails.Count(),
                        FileName = fileName,
                        FilePath = filePath,
                        FeedbackJson = JsonConvert.SerializeObject(feedbackUpdateDetails),
                    };

                    var apiresponse = await _genericService.QuerySingleOrDefaultAsync<ApiStatus>("ProcessedUploadIBRFeedback", parameterList, 0).ConfigureAwait(false);
                    if (apiresponse.Code == 200)
                    {
                        TempData["MESSAGE"] = "Feedback details uploaded successfully";
                        TempData["KEY"] = "success";
                    }
                    else
                    {
                        TempData["Error"] = "Feedback details could not be uploaded successfully\n" + apiresponse.Msg;
                        TempData["KEY"] = "Error";
                    }

                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                ModelState.AddModelError("", "File upload failed.");
                return View();
            }

            ModelState.AddModelError("", "File upload failed.");
            return View();
        }



        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> Enrolments(EnrolmentListViewModel vm)
        {

            Expression<Func<HouseholdEnrolment, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;
            if (vm.Srn != null && !string.IsNullOrWhiteSpace(vm.Srn))
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }

            if (!string.IsNullOrWhiteSpace(vm.FirstName))
            {
                filter = filter.And(i => i.FirstName.Contains(vm.FirstName));
            }

            if (!string.IsNullOrWhiteSpace(vm.MiddleName))
            {
                filter = filter.And(i => i.MiddleName.Contains(vm.MiddleName));
            }

            if (!string.IsNullOrWhiteSpace(vm.LastName))
            {
                filter = filter.And(i => i.LastName.Contains(vm.LastName));
            }

            if (!string.IsNullOrWhiteSpace(vm.FourthName))
            {
                filter = filter.And(i => i.FourthName.Contains(vm.FourthName));
            }

            if (vm.ProgrammeName != null && !string.IsNullOrWhiteSpace(vm.ProgrammeName))
            {
                filter = filter.And(i => i.Programme.Description.Contains(vm.ProgrammeName));
            }


            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.EnrolledBeneficiaries = await _context.HouseholdEnrolments
                .Include(r => r.HouseholdEnrolmentDetails)
                .ThenInclude(r => r.BenefitType)
                .Include(r => r.Household)
                .Include(x => x.EnrolmentStatus)
                .Include(r => r.Programme)
                .Where(filter)
                .OrderByDescending(x=>x.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);

        }


        [Permission("FEEDBACK UPDATES:VIEW")]
        public async Task<IActionResult> HouseholdExits(EnrolmentListViewModel vm)
        {

            Expression<Func<HouseholdExit, bool>> filter = x => true;

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            if (!string.IsNullOrWhiteSpace(vm.FirstName))
            {
                filter = filter.And(i => i.FirstName.Contains(vm.FirstName));
            }

            if (!string.IsNullOrWhiteSpace(vm.MiddleName))
            {
                filter = filter.And(i => i.MiddleName.Contains(vm.MiddleName));
            }

            if (!string.IsNullOrWhiteSpace(vm.LastName))
            {
                filter = filter.And(i => i.LastName.Contains(vm.LastName));
            }

            if (!string.IsNullOrWhiteSpace(vm.FourthName))
            {
                filter = filter.And(i => i.FourthName.Contains(vm.FourthName));
            }

            if (!string.IsNullOrWhiteSpace(vm.ProgrammeName))
            {
                filter = filter.And(i => i.ProgrammeName.Contains(vm.ProgrammeName));
            }

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            vm.HouseholdExits = await _context.HouseholdExitsView
                .Where(filter)
                .OrderByDescending(x=>x.Id)
                .ToPagedListAsync(page, pageSize);

            return View(vm);
        }




        [HttpGet]

        [Permission("FEEDBACK UPDATES:UPLOAD")]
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
                FeedbackUpdate = await _context.FeedbackUpdates.Include(c => c.Status).SingleAsync(x => x.Id == id)
            };
            if (!string.IsNullOrEmpty(model.FeedbackUpdate.FilePath))
                return RedirectToAction("Validate", new { id = id });
            return View(model);
        }

        [Permission("FEEDBACK UPDATES:UPLOAD")]
        public async Task<ActionResult> Import(GenericImportViewModel vm, IFormFile uploadFile)
        {
            vm.FeedbackUpdate = await _context.FeedbackUpdates
                 .Include(c => c.Status)
                 .SingleAsync(x => x.Id == vm.Id);


            var template = $"{_configuration["DirectorySettings:Templates"]}IBR_FEEDBACK_TEMPLATE.xlsx";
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


                            var import = await _context.FeedbackUpdates.FindAsync(vm.Id);
                            if (import is null)
                            {
                                TempData["Error"] = "Invalid Import Batch";
                                return RedirectToAction("Index");
                            }
                            import.FileName = fileName;
                            import.FilePath = path;
                            _context.FeedbackUpdates.Update(import);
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
                    vm.FeedbackUpdate = await _context.FeedbackUpdates
                        .Include(c => c.Status)
                        .SingleAsync(x => x.Id == vm.Id);
                    return View(vm);
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                TempData["Error"] = "Error processing uploaded file";
            }
            return RedirectToAction("Import", new { id = vm.Id });
        }

        [HttpGet]
        [Permission("FEEDBACK UPDATES:UPLOAD")]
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
                FeedbackUpdate = await _context.FeedbackUpdates.Include(c => c.Status).SingleAsync(x => x.Id == id)
            };
            if (string.IsNullOrEmpty(vm.FeedbackUpdate.FilePath))
                return RedirectToAction("Import", new { id });
            var sheets = _excelService.GetExcelWorksheets(vm.FeedbackUpdate.FilePath);
            var beneficiariesSheet = sheets.Data.FirstOrDefault();
            StateViewModel<DataTable> uploadedData = _excelService.ExcelToDataTable(vm.FeedbackUpdate.FilePath, beneficiariesSheet, 1);

            if (uploadedData.Data is null || uploadedData.Data.Rows.Count == 0)
            {
                TempData["Error"] = "Error loading file. " + uploadedData.Msg;
                return View(vm);
            }
            else
            {
                try
                {
                    vm.FilePath = vm.FeedbackUpdate.FilePath;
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

        [HttpPost]
        [Permission("FEEDBACK UPDATES:UPLOAD")]
        public async Task<ActionResult> Validate(int? id, GenericImportViewModel vm)
        {
            if (id == null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            var import = await _context.FeedbackUpdates.SingleAsync(x => x.Id == vm.Id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }

            DataTable uploadedData = new DataTable();
            string members = "";
            string progApplicants = "";
            try
            {
                if (import.FilePath != null)
                {
                    //   var sheets = _excelService.GetExcelWorksheets(import.FilePath);
                    uploadedData = _excelService.ExcelToDataTable(import.FilePath!, 1).Data;
                    progApplicants = JsonConvert.SerializeObject(uploadedData ?? new DataTable());


                }

                StateViewModel<IEnumerable<IdReasons>> data = await _genericService.QueryAsync<IdReasons>("FeedbackUpdatePopulate", new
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
        [Permission("FEEDBACK UPDATES:UPLOAD")]
        public async Task<ActionResult> ResetUploadFile(int? id)
        {
            var import = await _context.FeedbackUpdates.FindAsync(id);
            if (import is null)
            {
                TempData["Error"] = "Invalid Import Batch";
                return RedirectToAction("Create");
            }
            await _fileService.DeleteFileAsync(import.FilePath!);
            import.FileName = "";
            import.FilePath = "";
            _context.FeedbackUpdates.Update(import);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Import Batch reset successfully";
            return RedirectToAction("Import", new { id });
        }

        public async Task<ActionResult> Download(int id)
        {
            var import = await _context.FeedbackUpdates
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
                StateViewModel<IEnumerable<NameImportError>> data = await _genericService.QueryAsync<NameImportError>("FeedbackUpdatePopulate", new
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

        [Permission("FEEDBACK UPDATES:UPLOAD")]
        public async Task<ActionResult> Save(int id, GenericImportViewModel vm)
        {
            try
            {
                StateViewModel<IdName> data = await _genericService.QuerySingleOrDefaultAsync<IdName>("FeedbackUpdatePopulate", new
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
    }
}