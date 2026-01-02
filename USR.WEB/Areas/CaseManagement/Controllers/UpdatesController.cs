using USR.ViewModels.Updates;

namespace USR.Web.Areas.CaseManagement.Controllers
{
    [Authorize]
    [Area("CaseManagement")]
    [Permission("UPDATES MANAGEMENT:VIEW")]
    public class UpdatesController : Controller
    {
        private readonly IConfiguration _config;

        private readonly ApplicationDbContext _context;

        private readonly GenericService _genericService;

        private readonly IMapper _mapper;

        public UpdatesController(ApplicationDbContext context, GenericService genericService, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _genericService = genericService;
            _mapper = mapper;
            _config = configuration;
        }

        [Permission("UPDATES MANAGEMENT:VIEW")]
        public async Task<IActionResult> Index(UpdatesListViewModel vm)
        {
            Expression<Func<Change, bool>> filter = x => true;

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
                    .Select(i => i.StateId)
                    .FirstAsync();
            }
            if (accessLevel.Equals("D"))
            {
                vm.DistrictId = User.GetDistrictId();

                vm.RegionId = await _context.Districts
                    .Where(i => i.Id == vm.DistrictId)
                    .Select(i => i.RegionId)
                    .FirstAsync();

                vm.StateId = await _context.Regions
                    .Where(i => i.Id == vm.RegionId)
                    .Select(i => i.StateId)
                    .FirstAsync();
            }


            var userStateId = User.GetStateId();

            ViewData["StateId"] = new SelectList(await _context.States
                .Where(i => i.Id == userStateId || accessLevel.Equals("N"))
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", vm.StateId);


            if (vm.UpdateNumber != null)
            {
                filter = filter.And(i => i.Id == vm.UpdateNumber);

            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.ReporterDistrictId == vm.DistrictId);
            }
            if (vm.ChangeTypeId != null)
            {
                filter = filter.And(i => i.ChangeTypeId == vm.ChangeTypeId);
            }
            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }

            if (vm.StatusId != null)
            {
                filter = filter.And(i => i.StatusId == vm.StatusId);
            }

            if (vm.Srn != null)
            {
                filter = filter.And(i => i.Household.Srn.Contains(vm.Srn));
            }

            if (!string.IsNullOrEmpty(vm.Name))
            {
                var soundexValue = SoundIndexFunctions.Soundex(vm.Name); 
                filter = filter.And(i => SoundIndexFunctions.Soundex(i.Household.ApplicantFullName) == soundexValue);
            }

            if (vm.StateId != null)
            {
                filter = filter.And(i => i.Household.District.Region.StateId == vm.StateId);
                ViewData["RegionId"] = new SelectList(await _context.Regions
                    .Where(i => i.StateId == vm.StateId && (i.Id == User.GetUserRegionId() || !User.GetAccessLevelId().Equals("R")))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.RegionId);

            }

            if (vm.RegionId != null)
            {
                filter = filter.And(i => i.Household.District.RegionId == vm.RegionId);
                ViewData["DistrictId"] = new SelectList(await _context.Districts
                    .Where(i => i.RegionId == vm.RegionId && (i.Id == User.GetDistrictId() || !User.GetAccessLevelId().Equals("D")))
                    .Select(i => new { i.Id, i.Name })
                    .ToListAsync(), "Id", "Name", vm.DistrictId);

            }

            if (vm.DistrictId != null)
            {
                filter = filter.And(i => i.Household.DistrictId == vm.DistrictId);
            }

            var pageSize = vm.PageSize ?? 10;

            var page = vm.Page ?? 1;

            ViewBag.PageSize = this.GetPager(vm.PageSize);

            ViewData["StatusId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "UpdateStatus")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", vm.StatusId);

            ViewData["ChangeTypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "UpdateTypes")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description", vm.ChangeTypeId);

            vm.Changes = await _context.Changes
                .Include(c => c.ChangeType)
                .Include(c => c.CreatedBy)
                .Include(c => c.DeceasedMember)
                .Include(c => c.IdentityType)
                .Include(c => c.Status)
                .Include(r => r.ReporterDistrict.Region.State)
                .Include(r => r.Community.District.Region.State)
                .Include(c => c.ReportedBySex)
                .Include(s => s.ChangeNotes)
                .Include(s => s.Household)
                .Where(filter)
                .OrderByDescending(i => i.Id)
                .ToPagedListAsync(page, pageSize);
            return View(vm);
        }

        [Permission("UPDATES MANAGEMENT:VIEW")]
        public async Task<IActionResult> Search(ChangesBeneficiaryListViewModel vm)
        {
            if (!string.IsNullOrEmpty(vm.Srn) || !string.IsNullOrEmpty(vm.PhoneNumber) || !string.IsNullOrEmpty(vm.Name))
            {
                Expression<Func<Household, bool>> filter = x => true;

                if (!string.IsNullOrEmpty(vm.Srn))
                {
                    filter = filter.And(i => i.Srn.Contains(vm.Srn));
                }
                if (!string.IsNullOrEmpty(vm.PhoneNumber))
                {
                    filter = filter.And(i => i.PhoneNumber.Contains(vm.PhoneNumber) || i.OtherPhoneNumber.Contains(vm.PhoneNumber));
                }

                if (!string.IsNullOrEmpty(vm.Name))
                {
                    filter = filter.And(i => i.FirstName.Contains(vm.Name) || i.MiddleName.Contains(vm.Name) || i.LastName.Contains(vm.Name));
                }

                var pageSize = vm.PageSize ?? 10;

                var page = vm.Page ?? 1;

                var householdId = await _context.Households.Where(filter).Select(i => i.Id).FirstAsync();
                if (householdId > 0)
                {
                    if (await _context.Changes.AnyAsync(i => i.HouseholdId == householdId && i.Status.Code == "Open"))
                    {
                        TempData["Info"] = "The household has a pending update.";
                        return RedirectToAction("Index");
                    }
                    if (await _context.Changes.AnyAsync(i => i.HouseholdId == householdId && i.Status.Code == "AR"))
                    {
                        TempData["Info"] = "The household has an update Awaiting Review.";
                        return RedirectToAction("Index");
                    }
                }
                filter = filter.And(i => i.TypeId == 1);
                vm.Households = await _context.Households
                   .Include(r => r.Status)
                   .Include(r => r.District.Region.State)
                   .OrderByDescending(i => i.Id)
                   .Where(filter)
                   .ToPagedListAsync(page, pageSize);
            }
            ViewBag.PageSize = this.GetPager(vm.PageSize);
            ViewBag.ChangeTypes = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "UpdateTypes").ToListAsync();
            return View(vm);
        }



        [Permission("UPDATES MANAGEMENT:ENTRY")]
        [Route("updates/updates/create/{id}/{changeTypeId?}", Name = "ChangeCreate")]
        public async Task<IActionResult> Create(int id, int? changeTypeId)
        {

            if (await _context.Changes.AnyAsync(i => i.HouseholdId == id && i.Status.Code == "Open"))
            {
                TempData["Info"] = "The household has a pending update.";
                return RedirectToAction("Index");
            }
            if (await _context.Changes.AnyAsync(i => i.HouseholdId == id && i.Status.Code == "AR"))
            {
                TempData["Info"] = "The household has an update Awaiting Review.";
                return RedirectToAction("Index");
            }

            var household = await _context.Households
                .Include(r => r.CreatedBy)
                .Include(r => r.ModifiedBy)
                .Include(r => r.Status)
                .Include(r => r.IdentityType)
                .Include(r => r.Community)
                .Include(r => r.District.Region.State)
                .FirstOrDefaultAsync(i => i.Id == id);

            var changeType = await _context.SystemCodeDetails.SingleAsync(x => x.Id == changeTypeId);

            var model = new ChangeViewModel
            {
                ChangeType = changeType,
                ChangeTypeId = changeTypeId ?? 0,
                HouseholdId = id,
                Household = household
            };

            var userStateId = User.GetStateId();
            var userDistrictId = User.GetDistrictId();
            var userRegionId = User.GetUserRegionId();

            //ViewData["ReporterDistrictId"] = new SelectList(_context.Districts, "Id", "Name", household.DistrictId);
            ViewData["UpdateDistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["HouseholdMemberId"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == id).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewBag.StateId = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name");
            ViewData["PhoneOwnershipId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PNO").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["HouseholdMembers"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == id).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");
            ViewData["IdentityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "IDType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(model);
        }

        [Permission("UPDATES MANAGEMENT:ENTRY")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("updates/updates/create/{id}/{changeTypeId?}", Name = "ChangeCreateSave")]
        public async Task<IActionResult> Create(ChangeViewModel vm, IFormFile file)
        {
            var change = new Change();
            new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<ChangeViewModel, Change>();
            }).CreateMapper().Map(vm, change);

            if (ModelState.IsValid)
            {
                try
                {
                    var changeStatusId = await _context.SystemCodeDetailView
                        .Where(x => x.Code == "Pending" && x.ParentCode == "UpdateStatus")
                        .Select(x => x.Id)
                        .SingleOrDefaultAsync();
                    change.CreatedById = User.GetUserId();
                    change.CreatedOn = DateTime.Now;
                    change.StatusId = changeStatusId;
                    await _genericService.AddAsync(change);

                    if (!string.IsNullOrEmpty(vm.Notes))
                    {
                        var note = new ChangeNote
                        {
                            ChangeId = change.Id,
                            Note = vm.Notes,
                            CreatedOn = DateTime.Now,
                            CreatedById = User.GetUserId()
                        };
                        await _genericService.AddAsync(note);
                    }

                    if (file != null && file.Length > 0)
                    {
                        var path = "";

                        var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-";
                        fileName = fileName + file.FileName;
                        path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;
                        var stream = new FileStream(path + fileName, FileMode.Create);
                        await file.CopyToAsync(stream);

                        var changeDocument = new ChangeDocument
                        {
                            ChangeId = change.Id,
                            CreatedOn = DateTime.UtcNow,
                            CategoryId = vm.DocumentTypeId,
                            CreatedById = User.GetUserId(),
                            FileName = fileName,
                            FilePath = path
                        };
                        await _genericService.AddAsync(changeDocument);
                    }
                    // Keep History
                    var changeTypeCode = await _context.SystemCodeDetails
                        .Where(x => x.Id == change.ChangeTypeId)
                        .Select(x => x.Code)
                        .FirstOrDefaultAsync();
                    var changeHistory = new ChangeHistory
                    {
                        ChangeId = change.Id
                    };
                    if (changeTypeCode.Equals("PermanentAddress"))
                    {
                        changeHistory.CommunityId = await _context.Households
                            .Where(x => x.Id == change.HouseholdId)
                            .Select(x => (int?)x.CommunityId)
                            .FirstOrDefaultAsync();
                    }
                    else if (changeTypeCode.Equals("PhoneNumber"))
                    {
                        changeHistory.PhoneNumber = await _context.Households
                            .Where(x => x.Id == change.HouseholdId)
                            .Select(x => x.PhoneNumber)
                            .FirstOrDefaultAsync();
                    }
                    else if (changeTypeCode.Equals("MemberUpdate"))
                    {
                        var member = await _context.HouseholdMembers.FindAsync(change.UpdatedMemberId);
                        changeHistory.DateOfBirth = member.DateOfBirth;
                        changeHistory.IdentityTypeId = member.IdentityTypeId;
                        changeHistory.IdentityNumber = member.IdentityNumber;
                    }
                    await _genericService.AddAsync(changeHistory);
                    TempData["Message"] = "Update saved successfully";
                    TempData["Key"] = "success";
                }
                catch (Exception e)
                {
                    ElmahExtensions.RaiseError(e);

                    TempData["Error"] = "An error has occurred. Please try again" + e.Message;

                }

                return RedirectToAction("Index");
            }


            var household = await _context.Households
              .Include(r => r.CreatedBy)
              .Include(r => r.ModifiedBy)
              .Include(r => r.Status)
              .Include(r => r.IdentityType)
              .Include(r => r.District)
              .Include(r => r.District.Region)
              .Include(r => r.District.Region.State)
              .FirstOrDefaultAsync(i => i.Id == vm.HouseholdId);

            var changeType = await _context.SystemCodeDetails.SingleAsync(x => x.Id == vm.ChangeTypeId);

            var model = new ChangeViewModel
            {
                ChangeType = changeType,
                ChangeTypeId = vm.ChangeTypeId,
                HouseholdId = vm.HouseholdId,
                Household = household
            };

            var userStateId = User.GetStateId();
            var userDistrictId = User.GetDistrictId();
            var userRegionId = User.GetUserRegionId();

            //ViewData["ReporterDistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", household.DistrictId);
            ViewData["UpdateDistrictId"] = new SelectList(await _context.Districts.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", vm.ReporterDistrictId);
            ViewData["HouseholdMemberId"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == vm.HouseholdId).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");
            ViewData["SexId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Sex").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.ReportedBySexId);
            ViewData["HouseholdMembers"] = new SelectList(await _context.HouseholdMembers.Where(i => i.HouseholdId == vm.HouseholdId).Select(i => new { i.Id, i.MemberFullName }).ToListAsync(), "Id", "MemberFullName");
            ViewData["IdentityTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "IDType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.IdentityTypeId);
            return View(vm);
        }


        [Permission("UPDATES MANAGEMENT:VIEW")]
        [Route("updates/details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userProfile = User.FindFirst("UserProfile").Value;

            var change = await _context.Changes
                .Include(c => c.ChangeType)
                .Include(c => c.ReportedBySex)
                .Include(c => c.IdentityType)
                .Include(c => c.Status)
                .Include(c => c.ReportedByType)
                .Include(c => c.HouseholdMember)
                .Include(c => c.Household)
                .Include(c => c.HouseholdMember)
                .Include(r => r.Community.District.Region.State)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (change == null)
            {
                return NotFound();
            }

            var changeNotes = await _context.ChangeNotes.Where(n => n.ChangeId == change.Id)
                .Include("CreatedBy")
                .OrderByDescending(i => i.Id).ToListAsync();

            var changeDocuments = await _context.ChangeDocuments.Where(n => n.ChangeId == change.Id).Include(
                "CreatedBy").Include("Category").OrderByDescending(i => i.Id).ToListAsync();

            var changeHistory = await _context.ChangeHistory
                .Include(x => x.Community.District.Region.State)
                .Include(x => x.IdentityType)
                .FirstOrDefaultAsync(x => x.ChangeId == id);

            var household = await _context.Households.Include(x => x.District)
                .Include(x => x.District.Region)
                .Include(x => x.District.Region.State)
                .FirstOrDefaultAsync(x => x.Id == change.HouseholdId);

            var phoneNumber = household.PhoneNumber;
            var districtName = household.District.Name;
            var stateName = household.District.Region.State.Name;
            var regionName = household.District.Region.Name;

            var model = new ChangeDetailsViewModel
            {
                Change = change,
                ChangeNotes = changeNotes,
                ChangeDocuments = changeDocuments,
                ChangeHistory = changeHistory
            };



            return View(model);
        }

        [Permission("UPDATES MANAGEMENT:VIEW")]
        public async Task<FileResult> Download(int id)
        {
            var file = await _context.ChangeDocuments.SingleOrDefaultAsync(x => x.Id == id).ConfigureAwait(false);
            try
            {
                var path = _config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value;

                return this.DownloadFile(path, file.FileName);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                return this.DownloadFile(null, "");
            }
        }

        [Permission("UPDATES MANAGEMENT:APPROVAL")]
        public async Task<IActionResult> Approve(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var change = await _context.Changes
                .Include(i => i.ChangeType)
               .Include(i => i.Community.District.Region.State)
               .SingleOrDefaultAsync(c => c.Id == id);

            var changeHistory = await _context.ChangeHistory
                  .Include(i => i.Community.District.Region.State)
              .SingleOrDefaultAsync(c => c.ChangeId == id);

            var model = new ChangeActionViewModel
            {
                Id = id.Value,
                Change = change,
                ChangeHistory = changeHistory
            };
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "Document Type").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("UPDATES MANAGEMENT:APPROVAL")]
        public async Task<IActionResult> Approve(ChangeActionViewModel model, IFormFile file)
        {
            try
            {

                var userId = User.GetUserId();
                var change = await _context.Changes.SingleOrDefaultAsync(c => c.Id == model.Id);
                change.StatusId = await _context.SystemCodeDetailView
                    .Where(x => x.Code == "Approved" && x.ParentCode == "UpdateStatus")
                    .Select(x => x.Id)
                    .SingleOrDefaultAsync();
                change.ApprovedById = userId;
                change.ApprovedOn = DateTime.Now;

                await _genericService.UpdateAsync(change);
                if (!string.IsNullOrEmpty(model.Notes))
                {
                    var changeNote = new ChangeNote
                    {
                        CreatedOn = DateTime.Now,
                        CreatedById = User.GetUserId(),
                        ChangeId = change.Id,
                        Note = model.Notes
                    };
                    await _genericService.AddAsync(changeNote);
                }

                var changeDocument = new ChangeDocument();
                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = $"{_config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value}";
                    changeDocument = new ChangeDocument
                    {
                        ChangeId = change.Id,
                        CreatedOn = DateTime.UtcNow,
                        CategoryId = model.DocumentTypeId,
                        CreatedById = User.GetUserId(),
                        FileName = fileName,
                        FilePath = path
                    };
                    await _genericService.UpdateAsync(changeDocument);
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }

                // Effect Changes
                var changeType = await _context.SystemCodeDetails
                    .Where(i => i.Id == change.ChangeTypeId)
                    .Select(i => i.Code)
                    .FirstOrDefaultAsync();
                var household = await _context.Households.FindAsync(change.HouseholdId);
                if (changeType.Equals("PermanentAddress"))
                {
                    household.CommunityId = change.CommunityId;
                }
                else if (changeType.Equals("PhoneNumber"))
                {
                    household.PhoneNumber = change.PhoneNumber;
                }
                else if (changeType.Equals("DeceasedMember"))
                {
                    var member = await _context.HouseholdMembers.FindAsync(change.DeceasedMemberId);
                    member.StatusId = await _context.SystemCodeDetailView
                        .Where(i => i.ParentCode == "MemberStatus" && i.Code == "Deceased")
                        .Select(i => i.Id)
                        .FirstOrDefaultAsync();
                    await _genericService.UpdateAsync(member);
                }
                else if (changeType.Equals("MemberUpdate"))
                {
                    var member = await _context.HouseholdMembers.FindAsync(change.DeceasedMemberId);
                    if (change.DateOfBirth != null)
                        member.DateOfBirth = change.DateOfBirth;
                    if (change.IdentityTypeId != null)
                        member.IdentityTypeId = change.IdentityTypeId;
                    if (change.IdentityNumber != null)
                        member.IdentityNumber = change.IdentityNumber;
                    await _genericService.UpdateAsync(member);
                }

                await _genericService.UpdateAsync(household);
                if (changeType.Equals("WithdrawConsent"))
                {
                    var parameterList = new
                    {
                        UserId = User.GetUserId(),
                        Id = household.Id
                    };

                    var rs = await _genericService.QueryAsync<int>("AnonymizeHouseholdData", parameterList, commandTimeout: 0);
                    if (rs.Code == 200)
                    {
                        ViewBag.Data = JsonConvert.SerializeObject(rs.Data);

                    }
                    else
                    {
                        TempData["Error"] = rs.Msg;
                        return RedirectToAction("Details", new { id = model.Id });
                    }


                }

                TempData["message"] = "Case Update Approved Successfully";

            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error on Approving the Update \n {ex.ToString()}";

            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("UPDATES MANAGEMENT:APPROVAL")]
        public async Task<IActionResult> Reject(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var change = await _context.Changes
                .Include(i => i.ChangeType)
                .Include(i => i.Community.District.Region.State)
                .Include(i => i.Community.District.Region.State)
                .SingleOrDefaultAsync(c => c.Id == id);

            var changeHistory = await _context.ChangeHistory
                .Include(i => i.Community.District.Region.State)
                .SingleOrDefaultAsync(c => c.ChangeId == id);

            var model = new ChangeActionViewModel
            {
                Id = id.Value,
                Change = change,
                ChangeHistory = changeHistory
            };
            ViewData["DocumentTypeId"] = new SelectList(await _context.SystemCodeDetailView
                .Where(i => i.ParentCode == "Document Type")
                .Select(i => new { i.Id, i.Description })
                .ToListAsync(), "Id", "Description");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("UPDATES MANAGEMENT:APPROVAL")]
        public async Task<IActionResult> Reject(ChangeActionViewModel model, IFormFile file)
        {
            try
            {
                var userId = User.GetUserId();
                var change = await _context.Changes.SingleOrDefaultAsync(c => c.Id == model.Id);
                change.StatusId = await _context.SystemCodeDetailView
                    .Where(x => x.Code == "Rejected" && x.ParentCode == "UpdateStatus")
                    .Select(x => x.Id)
                    .SingleOrDefaultAsync();
                change.RejectedById = userId;
                change.RejectedOn = DateTime.Now;

                await _genericService.UpdateAsync(change);

                var changeNote = new ChangeNote
                {
                    CreatedOn = DateTime.Now,
                    CreatedById = User.GetUserId(),
                    ChangeId = change.Id,
                    Note = model.Notes
                };
                await _genericService.UpdateAsync(changeNote);
                var changeDocument = new ChangeDocument();
                if (file != null && file.Length > 0)
                {
                    var fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                    var path = $"{_config.GetSection("DirectorySettings:CasemanagementUploadsFolder").Value}";
                    changeDocument = new ChangeDocument
                    {
                        ChangeId = change.Id,
                        CreatedOn = DateTime.UtcNow,
                        CategoryId = model.DocumentTypeId,
                        CreatedById = User.GetUserId(),
                        FileName = fileName,
                        FilePath = path
                    };
                    await _context.ChangeDocuments.AddAsync(changeDocument);
                    await _context.SaveChangesAsync();
                    var stream = new FileStream(path + fileName, FileMode.Create);
                    await file.CopyToAsync(stream);
                }

                TempData["MESSAGE"] = "Change has been Rejected";
                TempData["KEY"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error on Rejecting the Update - {ex.Message}";
            }
            return RedirectToAction("Details", new { id = model.Id });
        }

        [Permission("UPDATES MANAGEMENT:VIEW")]
        public async Task<IActionResult> SupportingDocs(int id)
        {
            var model = await _context.ChangeDocuments.SingleOrDefaultAsync(x => x.Id == id);
            ViewBag.ModalSize = "modal-lg";
            return View(model);
        }
    }
}