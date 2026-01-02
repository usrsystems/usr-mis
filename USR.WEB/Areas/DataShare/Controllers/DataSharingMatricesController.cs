
using USR.Services;
using USR.ViewModels;
using USR.ViewModels.PartnerDataRequest;

namespace USR.Web.Areas.Admin.Controllers
{
    [Area("DataShare")]
    [Authorize]
    public class DataSharingMatricesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;

        public DataSharingMatricesController(ApplicationDbContext context, IGenericService genericService)
        {
            _context = context;
            _genericService = genericService;
        }

        [Permission("DATA SHARING MATRIX:VIEW")]
        public async Task<IActionResult> Index()
        {
            var data =await _context.DataSharingMatrices
                .Include(i => i.Details).ThenInclude(i=>i.DataRequestFormat)
                .Include(i => i.CreatedBy)
                .Include(i => i.DataRequestType)
                .Include(i => i.PartnerType)
                .ToListAsync();
            return View(data);
        }

        [Permission("DATA SHARING MATRIX:CREATE")]
        public async Task<IActionResult> Create()
        {
            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DataRequestTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DRDT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            ViewData["DataFormatIds"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description");
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DATA SHARING MATRIX:CREATE")]
        public async Task<IActionResult> Create(DataSharingMatrixVm vm)
        {
            if (ModelState.IsValid)
            {
                if (await _context.DataSharingMatrices.AnyAsync(i => i.PartnerTypeId == vm.PartnerTypeId)) {
                    TempData["Info"] = "Data sharing matrix already exists";
                    return RedirectToAction(nameof(Index));
                }
                var matrix = new DataSharingMatrix
                {
                    PartnerTypeId = vm.PartnerTypeId,
                    DataRequestTypeId = vm.DataRequestTypeId,
                    CreatedById = User.GetUserId(),
                    CreatedOn = DateTime.UtcNow
                };
                await _genericService.AddAsync(matrix);
                var items = new List<DataSharingMatrixDetail>();
                foreach (var item in vm.DataFormatIds)
                {
                    items.Add(new DataSharingMatrixDetail
                    {
                        DataRequestFormatId = item,
                        DataSharingMatrixId= matrix.Id
                    });
                }

                _context.DataSharingMatrixDetails.AddRange(items);

                await _context.SaveChangesAsync();
                TempData["Success"] = "Data sharing matrix created successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        [Permission("DATA SHARING MATRIX:EDIT")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var data = await _context.DataSharingMatrices.Include(i=>i.Details).SingleOrDefaultAsync(m => m.Id == id);
            if (data == null)
            {
                return NotFound();
            }
            var vm = new DataSharingMatrixVm
            {
                PartnerTypeId=data.PartnerTypeId,
                DataFormatIds=data.Details.Select(i=>i.DataRequestFormatId).ToList(),
                DataRequestTypeId=data.DataRequestTypeId
            };

            ViewData["PartnerTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "PartnerType").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", data.PartnerTypeId);
            ViewData["DataRequestTypeId"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DRDT").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description",data.DataRequestTypeId);
            ViewData["DataFormatIds"] = new SelectList(await _context.SystemCodeDetailView.Where(i => i.ParentCode == "DataRequestFormat").Select(i => new { i.Id, i.Description }).ToListAsync(), "Id", "Description", vm.DataFormatIds);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("DATA SHARING MATRIX:EDIT")]
        public async Task<IActionResult> Edit(int id, DataSharingMatrixVm vm)
        {
            if (id != vm.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var dataSharingMatrix = _context.DataSharingMatrices.Find(vm.Id);
                    dataSharingMatrix.ModifiedById = User.GetUserId();
                    dataSharingMatrix.ModifiedOn = DateTime.UtcNow;
                    await _genericService.UpdateAsync(dataSharingMatrix);


                    var existing = await _context.DataSharingMatrixDetails.Where(i => i.DataSharingMatrixId == vm.Id).Select(i => i.DataRequestFormatId).ToListAsync();
                    var newServices = vm.DataFormatIds.Where(i => !existing.Contains(i));
                    var removed = existing.Where(i => !vm.DataFormatIds.Contains(i));

                    await _context.DataSharingMatrixDetails.Where(i => i.DataSharingMatrixId == vm.Id && removed.Contains(i.DataRequestFormatId)).ExecuteDeleteAsync();

                    foreach (var item in newServices)
                    {
                        await _context.DataSharingMatrixDetails.AddAsync((new ()
                        {
                            DataRequestFormatId = item,
                            DataSharingMatrixId = vm.Id
                        }));
                    }


                    await _context.SaveChangesAsync();
                } catch(Exception ex) {
                    TempData["Error"] = ex.Message;
                }
               
                TempData["Success"] = "Data sharing matrix updated successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        private async Task<bool> SystemCodeExists(int id)
        {
            return await _context.SystemCodes.AnyAsync(e => e.Id == id);
        }
    }
}