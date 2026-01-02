using Azure;
using ElmahCore;
using SourceAFIS;

namespace USR.Api.Controllers.v1
{
    /// <summary>
    /// USR API supports FingerPrints Verifications
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
   [Authorize]
    [ApiController]
    public class FingerPrintsController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IFileService _fileService;
        private readonly ApplicationDbContext _context;
        private readonly IGenericService _genericService;
        public FingerPrintsController(IConfiguration configuration, ApplicationDbContext context, IFileService fileService, IGenericService genericService)
        {
            _config = configuration;
            _context = context;
            _fileService = fileService;
            _genericService = genericService;
        }

        [HttpPost]
        [Route("/api/v{version:apiVersion}/[controller]/UpdateEnumeratorFingerPrints/")]
        //  [Authorize]
        public async Task<IActionResult> UpdateEnumeratorFingerPrints([FromBody] EnumeratorSubmitFingerprintsVm? model, string? code)
        {
            var vm = new EnumeratorResultVm();
            var enumerator = await _context.Enumerators.SingleAsync(x => x.Id == model.EnumeratorId);
            var serverFolder = $"{_config["DirectorySettings:EnumeratorsFingerPrintsFolder"]}";
            try
            {
                if (model == null || model.EnumeratorId == null)
                {
                    vm.Error = "Missing Enumerator Id";
                    return Ok(vm);
                }
                if (model.EnumeratorFingerPrints.Any())
                {
                    foreach (var item in model.EnumeratorFingerPrints)
                    {
                        if (!string.IsNullOrEmpty(item.Bmp))
                        {
                            var x = await _fileService.SaveFileAsync(item.Bmp, serverFolder, $"{enumerator.Username}_{item.FingerType}.bmp");
                            item.Bmp = x;
                        }
                        if (!string.IsNullOrEmpty(item.Iso))
                        {
                            var x = await _fileService.SaveFileAsync(item.Iso, serverFolder, $"{enumerator.Username}_{item.FingerType}.fmr");
                            item.Iso = x;
                        }
                        if (!string.IsNullOrEmpty(item.Wsq))
                        {
                            var x = await _fileService.SaveFileAsync(item.Wsq, serverFolder, $"{enumerator.Username}_{item.FingerType}.wsq");
                            item.Wsq = x;
                        }
                    }

                    var payload = new
                    {
                        model.EnumeratorId,
                        FingerPrints = JsonConvert.SerializeObject(model.EnumeratorFingerPrints ?? new List<EnumeratorFingerPrintModel>()),
                        MissingFingerPrints = JsonConvert.SerializeObject(model.MissingEnumeratorFingerPrints ?? new List<EnumeratorMissingFingerPrintModel>())
                    };


                    var response = await _genericService.QuerySingleOrDefaultAsync<int>("UpdateEnumeratorFingerPrints", payload);
                    if (response.Code == 200)
                    {
                        vm.Error = null;
                        vm.ErrorDescription = null;
                        vm.Description = "Enumerator Fingerprints Updated Successfully";
                    }
                    else
                    {
                        vm.Error = "No Fingerprints Saved";
                        vm.ErrorDescription = "There was no Fingerprints saved" + response.Msg;
                    }
                }
                else
                {
                    vm.Error = "No Fingerprints Provided";
                    vm.ErrorDescription = "There was no Fingerprints provided";
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                vm.Error="Error Saving Enumerator Fingerprints";
                vm.ErrorDescription = e.Message;
            }
            return Ok(vm);
        }



        [HttpPost]
        [Route("/api/v{version:apiVersion}/[controller]/SearchEnumerator/")]
        public async Task<IActionResult> SearchEnumerator([FromBody] EnumeratorSearchVm model)
        {
            var vm = new EnumeratorResultVm();
            try
            {
                if (model == null || string.IsNullOrEmpty(model.Id))
                {
                    vm.Error = "Missing Enumerator Id";
                    return Ok(vm);
                }

                vm.Enumerator = await _context.MobileAppUsersView.SingleOrDefaultAsync(x => x.UserName == model.Id);
                if (vm.Enumerator != null)
                {
                    if (model.ReturnFps)
                    {
                        vm.EnumeratorFingerPrints = await _context.EnumeratorFingerPrints.Where(x => x.Id == vm.Enumerator.Id).ToListAsync();
                        foreach (var finger in vm.EnumeratorFingerPrints)
                        {
                            finger.Wsq = await _fileService.ReadFileAsBase64String(finger.Wsq);
                            finger.Bmp = await _fileService.ReadFileAsBase64String(finger.Bmp);
                            finger.Iso = await _fileService.ReadFileAsBase64String(finger.Iso);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                vm.Error = e.Message;
            }
            return Ok(vm);
        }


        [HttpPost]
        [Route("/api/v{version:apiVersion}/FingerPrints/VerifyEnumeratorFingerPrint/")]
        public async Task<ActionResult<EnumeratorFingerPrintResponseViewModel>> VerifyEnumeratorFingerPrint([FromBody] FingerPrintQueryViewModel vm)
        {

            var enumeratorResponseModel = new EnumeratorFingerPrintResponseViewModel();
            try
            {
                var path = $"{_config.GetSection("DirectorySettings:EnumeratorsFingerPrintsFolder").Value}";


                if (vm.Bmp != null && IsBase64String(vm.Bmp))
                {
                    var allMembersFingerPrints = await _context.EnumeratorFingerPrints.ToListAsync();
                    double similarity = 0;

                    if (allMembersFingerPrints != null)
                    {
                        foreach (var finger in allMembersFingerPrints)
                        {
                            var filePath = Path.Combine(path, finger.Bmp);

                            if (System.IO.File.Exists(filePath))
                            {
                                var savedImageByteArray = await System.IO.File.ReadAllBytesAsync(filePath);

                                byte[] incomingImageByteArray = Convert.FromBase64String(vm.Bmp);

                                if (finger.Bmp != null)
                                {
                                    enumeratorResponseModel.Result = CompareSourceImageAfis(incomingImageByteArray, savedImageByteArray);


                                    if (enumeratorResponseModel.Result.IsMatch)
                                    {
                                        enumeratorResponseModel.Status = "FOUND";
                                        enumeratorResponseModel.Description = "Enumerator with the given  FingerPrints has been registered in USR MIS";
                                        enumeratorResponseModel.EnumeratorFingerPrint = finger;
                                        enumeratorResponseModel.Enumerator =
                                            await _context.Enumerators.FindAsync(finger.EnumeratorId);
                                        return Ok(enumeratorResponseModel);
                                    }

                                    enumeratorResponseModel.Status = "NOTFOUND";
                                    enumeratorResponseModel.Description = "Member with the given  FingerPrints could not be found in USR MIS. Fingerprint Similarity Score: " + similarity;
                                }
                                else
                                {
                                    enumeratorResponseModel.Status = "NOTFOUND";
                                    enumeratorResponseModel.Description = "Member with the given  FingerPrints could not be found in USR MIS. Fingerprint Similarity Score: " + similarity;
                                }
                            }

                        }
                    }
                    else
                    {
                        enumeratorResponseModel.Status = "NOTFOUND";
                        enumeratorResponseModel.Description = "Member with the given  FingerPrints could not be found  in USR MIS. Fingerprint Similarity Score: " + similarity;
                    }
                }
                else
                {
                    enumeratorResponseModel.Status = "NOTFOUND";
                    enumeratorResponseModel.Description = "Member with the given  FingerPrints could not be found  in USR MIS";
                }
            }
            catch (Exception ex)
            {
                ElmahExtensions.RaiseError(ex);
                enumeratorResponseModel.Status = "NOTFOUND";
                enumeratorResponseModel.Description = "Member with the given  FingerPrints could not be found  in USR MIS  - " + ex;
                return enumeratorResponseModel;
            }

            return Ok(enumeratorResponseModel);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        private FingerPrintQueryResponseViewModel CompareSourceImageAfis(byte[] bmpPath1, byte[] bmpPath2)
        {

            FingerprintTemplate template1 = new FingerprintTemplate(new FingerprintImage(bmpPath1));
            FingerprintTemplate template2 = new FingerprintTemplate(new FingerprintImage(bmpPath2));
            FingerprintMatcher matcher = new FingerprintMatcher(template1);

            var score = matcher.Match(template2);
            var model = new FingerPrintQueryResponseViewModel();
            model.Score = score;
            return model;
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        private static bool IsBase64String(string base64)
        {
            Span<byte> buffer = new Span<byte>(new byte[base64.Length]);
            return Convert.TryFromBase64String(base64, buffer, out int bytesParsed);
        }

    }


}

