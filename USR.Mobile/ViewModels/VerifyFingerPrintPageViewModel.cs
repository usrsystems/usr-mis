using Acr.UserDialogs;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;

namespace USR.Mobile.ViewModels
{
    public partial class VerifyFingerPrintPageViewModel : LocalBaseViewModel
    {
        private readonly IFingerPrintService _fingerPrintService;
        private ObservableRangeCollection<EnumeratorFingerPrint> _EnumeratorFingerPrint = [];
        public ObservableRangeCollection<EnumeratorFingerPrint> EnumeratorFingerPrints
        {
            get { return _EnumeratorFingerPrint; }
            set { SetProperty(ref _EnumeratorFingerPrint, value); }
        }

        private readonly IApi _api;

        public VerifyFingerPrintPageViewModel(IFingerPrintService fingerPrintService, IApi api)
        {
            _fingerPrintService = fingerPrintService;
            _api = api;

        }

        private string _memberFullName;
        public string MemberFullName
        {
            get => _memberFullName;
            set
            {
                SetProperty(ref _memberFullName, value);
            }
        }

        [RelayCommand]
        public async Task VerifyFingerPrintAsync()
        {

            try
            {
                var x = await CaptureFinger();

            }
            catch (Exception e)
            {

            }

        }
        private async Task<MyFingerPrintResult?> CaptureFinger()
        {
            EnumeratorFingerPrints.Clear();
            var model = new MyFingerPrintResult();
            UserDialogs.Instance.ShowLoading(AppResources.FingerPrintIntialization, MaskType.Gradient);
            IsBusy = true;
            try
            {
                var initResult = await _fingerPrintService.LaunchAsync();
                if (initResult.Success)
                {
                    UserDialogs.Instance.HideLoading();
                    UserDialogs.Instance.ShowLoading(AppResources.PressFinger, MaskType.Gradient);
                    var captureResult = await Task.Run(() => _fingerPrintService.Capture($"FINGER", 0, 3, 3, false));
                    UserDialogs.Instance.HideLoading();

                    if (captureResult.Success == true)
                    {

                        // Read all Saved FPs
                        var allFingerPrints = App.Database.GetTableRows<EnumeratorFingerPrint>("EnumeratorFingerPrint").ToList();
                        if (allFingerPrints.Any())
                        {
                            foreach (var fp in allFingerPrints)
                            {
                                if (fp.FingerType == captureResult.FingerType)
                                {
                                    continue;
                                }

                                var fmrData = await File.ReadAllBytesAsync(fp.Iso!);


                                var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                                if (score > 60)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: AppResources.MissingFinger, message: $"This finger print has already been captured as {_fingerPrintService.GetFingerName(fp.FingerType!)}. Capture correct Finger ", okText: "OK");
                                    UserDialogs.Instance.HideLoading();
                                    return null;
                                }
                                else if (score < 0)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "Error", message: $"{score} -  ", okText: "OK");
                                    UserDialogs.Instance.HideLoading();
                                    return null;
                                }
                            }
                        }

                        var fpImage = _fingerPrintService.GenerateBmp(captureResult.FpImage);
                        var imagePathTask = _fingerPrintService.SaveImageAsync(fpImage, $"xx_verify", "bmp");
                        var wsqPathTask = _fingerPrintService.SaveImageAsync(captureResult.WsqTemplate, $"xx_verify", "wsq");
                        var isoPathTask = _fingerPrintService.SaveImageAsync(captureResult.Iso2011Template, $"xx_verify", "fmr");

                        await Task.WhenAll(imagePathTask, wsqPathTask, isoPathTask);

                        var imagePath = imagePathTask.Result;
                        var wsqPath = wsqPathTask.Result;
                        var isoPath = isoPathTask.Result;

                        model.ImagePath = imagePath;
                        model.WsqPath = wsqPath;
                        model.IsoPath = isoPath;

                        var newOne = new VerifyFingerPrintVm()
                        {
                            Bmp = await _fingerPrintService.ReadFileAsBase64String(model.ImagePath),
                            Wsq = await _fingerPrintService.ReadFileAsBase64String(model.WsqPath),
                            Iso = await _fingerPrintService.ReadFileAsBase64String(model.IsoPath),
                        };

                        await _fingerPrintService.DeleteFileAsync(model.ImagePath);
                        await _fingerPrintService.DeleteFileAsync(model.WsqPath);
                        await _fingerPrintService.DeleteFileAsync(model.IsoPath);


                        var x = await _api.VerifyEnumeratorFingerPrint(newOne, Settings.AccessToken);

                        if (x.Status == "NOTFOUND")
                        {
                            IsBusy = false;
                            await UserDialogs.Instance.AlertAsync(title: AppResources.MissingFinger, message: $"The Enumerator with matching fingerprint not found", okText: "OK");
                            return null;
                        }

                        if (x.Status == "NOTFOUND")
                        {
                            await UserDialogs.Instance.AlertAsync(title: "Success", message: $"The Enumerator Found. Will login", okText: "OK");

                        }

                    }
                    else
                    {
                        UserDialogs.Instance.HideLoading();
                        await UserDialogs.Instance.AlertAsync(title: AppResources.FatalError, message: AppResources.IssueGettingFinger, okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }
                }
                else
                {
                    await UserDialogs.Instance.AlertAsync(title:AppResources.InitializationError, message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    return null;
                }
            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync(title: AppResources.FatalError, message: ex.Message, okText: "OK");
            }
            finally
            {
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
                try
                {
                    _ = _fingerPrintService.ReleaseAsync();
                }
                catch (Exception e)
                {
                    await UserDialogs.Instance.AlertAsync(title: AppResources.FatalError, message: e.Message, okText: "OK");
                }
            }
            IsBusy = false;
            return model;

        }

    }
}

