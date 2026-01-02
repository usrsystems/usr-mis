using Acr.UserDialogs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using Newtonsoft.Json;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;

namespace USR.Mobile.ViewModels;

public partial class EnumeratorFingerPrintCaptureViewModel : LocalBaseViewModel, IAsyncInitialization
{

    private readonly IFingerPrintService _fingerPrintService;
    private ObservableRangeCollection<EnumeratorFingerPrint> _enumeratorFingerPrint = new();
    private ObservableRangeCollection<MissingEnumeratorFingerPrint> _missingEnumeratorFingerPrints = new();

    private static string[] _fingerIdentifiers = new[] { "LEFT_THUMB", "LEFT_INDEX", "LEFT_MIDDLE", "LEFT_RING", "LEFT_PINKY", "RIGHT_THUMB", "RIGHT_INDEX", "RIGHT_MIDDLE", "RIGHT_RING", "RIGHT_PINKY" };

    public List<string> MissingFingerReasons { get; } = new() { "Amputated", "Bandaged", "Refused", "Injury", "Other" };

    public ObservableRangeCollection<EnumeratorFingerPrint> EnumeratorFingerPrints
    {
        get { return _enumeratorFingerPrint; }
        set { SetProperty(ref _enumeratorFingerPrint, value); }
    }

    public ObservableRangeCollection<MissingEnumeratorFingerPrint> MissingEnumeratorFingerPrints
    {
        get { return _missingEnumeratorFingerPrints; }
        set { SetProperty(ref _missingEnumeratorFingerPrints, value); }
    }

    private readonly IApi _api;

    public EnumeratorFingerPrintCaptureViewModel(IFingerPrintService fingerPrintService,  IApi api)
    {
        _fingerPrintService = fingerPrintService;

        _api = api;

        Initialization = LoadEnumeratorAsync();

        OnPropertyChanged(nameof(LeftThumbFingerImagePath));
        OnPropertyChanged(nameof(LeftIndexFingerImagePath));
        OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
        OnPropertyChanged(nameof(LeftRingFingerImagePath));
        OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
        OnPropertyChanged(nameof(RightThumbFingerImagePath));
        OnPropertyChanged(nameof(RightIndexFingerImagePath));
        OnPropertyChanged(nameof(RightMiddleFingerImagePath));
        OnPropertyChanged(nameof(RightRingFingerImagePath));
        OnPropertyChanged(nameof(RightPinkyFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
        OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));
        OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
        OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
        OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
        OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
        OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
        OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
        OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
        OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
        OnPropertyChanged(nameof(MissingEnumeratorFingerPrints));
    }


    public async Task LoadEnumeratorAsync()
    {
       
        try
        {

            var enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName);

            SelectedEnumerator = enumerator;

            var fingerprints = await App.Database.GetTableRowsAsync<EnumeratorFingerPrint>("EnumeratorFingerPrint", "EnumeratorId", SelectedEnumerator.Id.ToString());
            EnumeratorFingerPrints.AddRange(fingerprints);

        }
        catch (Exception e)
        {
            IsBusy = true;
            await UserDialogs.Instance.AlertAsync(e.Message, "Error", "OK");

        }

        if (EnumeratorFingerPrints.Any())
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_THUMB"));
                LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_INDEX"));
                LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_MIDDLE"));
                LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_RING"));
                LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_PINKY"));
                RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_THUMB"));
                RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_INDEX"));
                RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_MIDDLE"));
                RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_RING"));
                RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_PINKY"));
                IsRemoveLeftThumbEnabled = IsImageCaptured(EnumeratorFingerPrints, "LEFT_THUMB");
                IsRemoveLeftIndexEnabled = IsImageCaptured(EnumeratorFingerPrints, "LEFT_INDEX");
                IsRemoveLeftMiddleEnabled = IsImageCaptured(EnumeratorFingerPrints, "LEFT_MIDDLE");
                IsRemoveLeftRingEnabled = IsImageCaptured(EnumeratorFingerPrints, "LEFT_RING");
                IsRemoveLeftPinkyEnabled = IsImageCaptured(EnumeratorFingerPrints, "LEFT_PINKY");
                IsRemoveRightThumbEnabled = IsImageCaptured(EnumeratorFingerPrints, "RIGHT_THUMB");
                IsRemoveRightIndexEnabled = IsImageCaptured(EnumeratorFingerPrints, "RIGHT_INDEX");
                IsRemoveRightMiddleEnabled = IsImageCaptured(EnumeratorFingerPrints, "RIGHT_MIDDLE");
                IsRemoveRightRingEnabled = IsImageCaptured(EnumeratorFingerPrints, "RIGHT_RING");
                IsRemoveRightPinkyEnabled = IsImageCaptured(EnumeratorFingerPrints, "RIGHT_PINKY");
            });
        }
        OnPropertyChanged(nameof(MissingEnumeratorFingerPrints));
    }
    public bool IsImageCaptured(ObservableRangeCollection<EnumeratorFingerPrint> files, string name)
    {
        return files?.Any(x => x.Bmp?.Contains(name) == true) == true;
    }
    public string? GetImageCaptured(ObservableRangeCollection<EnumeratorFingerPrint> files, string name)
    {
        if (files == null || !files.Any())
            return "";
        return files.SingleOrDefault(x => x.Bmp != null && x.Bmp.Contains(name))?.Bmp;
    }


    public Enumerator SelectedEnumerator { get; set; }


    // Finger image paths (can be null or a file path)
    [ObservableProperty] private ImageSource leftThumbFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource leftIndexFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource leftMiddleFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource leftRingFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource leftPinkyFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource rightThumbFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource rightIndexFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource rightMiddleFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource rightRingFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");
    [ObservableProperty] private ImageSource rightPinkyFingerImagePath = ImageSource.FromFile("fingerplaceholder.png");

    // Enable/disable capture buttons
    [ObservableProperty] private bool isRemoveLeftThumbEnabled = false;
    [ObservableProperty] private bool isRemoveLeftIndexEnabled = false;
    [ObservableProperty] private bool isRemoveLeftMiddleEnabled = false;
    [ObservableProperty] private bool isRemoveLeftRingEnabled = false;
    [ObservableProperty] private bool isRemoveLeftPinkyEnabled = false;
    [ObservableProperty] private bool isRemoveRightThumbEnabled = false;
    [ObservableProperty] private bool isRemoveRightIndexEnabled = false;
    [ObservableProperty] private bool isRemoveRightMiddleEnabled = false;
    [ObservableProperty] private bool isRemoveRightRingEnabled = false;
    [ObservableProperty] private bool isRemoveRightPinkyEnabled = false;

    [RelayCommand]
    public async Task CaptureLeftThumb()
    {
        var fingerResult = await CaptureFinger("LEFT_THUMB");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveLeftThumbEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                return LeftThumbFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(LeftThumbFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
    }

    [RelayCommand]
    public async Task CaptureLeftIndex()
    {
        var fingerResult = await CaptureFinger("LEFT_INDEX");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveLeftIndexEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                LeftIndexFingerImagePath = UpdateImageSource(fingerResult.ImagePath);
            });
        }
        OnPropertyChanged(nameof(LeftIndexFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));

    }
    [RelayCommand]
    public async Task CaptureLeftMiddle()
    {
        var fingerResult = await CaptureFinger("LEFT_MIDDLE");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveLeftMiddleEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                LeftMiddleFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
    }
    [RelayCommand]
    public async Task CaptureLeftRing()
    {
        var fingerResult = await CaptureFinger("LEFT_RING");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveLeftRingEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                LeftRingFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(LeftRingFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
    }

    [RelayCommand]
    public async Task CaptureLeftPinky()
    {
        var fingerResult = await CaptureFinger("LEFT_PINKY");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveLeftPinkyEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                LeftPinkyFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
    }




    [RelayCommand]
    public async Task CaptureRightThumb()
    {
        RightThumbFingerImagePath = "";
        var fingerResult = await CaptureFinger("RIGHT_THUMB");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveRightThumbEnabled = true;

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                RightThumbFingerImagePath = UpdateImageSource(fingerResult.ImagePath);
            });
        }
        OnPropertyChanged(nameof(RightThumbFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
    }
    [RelayCommand]
    public async Task CaptureRightIndex()
    {
        var fingerResult = await CaptureFinger("RIGHT_INDEX");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveRightIndexEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                RightIndexFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(RightIndexFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
    }
    [RelayCommand]
    public async Task CaptureRightMiddle()
    {
        var fingerResult = await CaptureFinger("RIGHT_MIDDLE");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveRightMiddleEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                RightMiddleFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(RightMiddleFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
    }
    [RelayCommand]
    public async Task CaptureRightRing()
    {
        var fingerResult = await CaptureFinger("RIGHT_RING");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveRightRingEnabled = true; await MainThread.InvokeOnMainThreadAsync(() =>
            {
                RightRingFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(RightRingFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
    }
    [RelayCommand]
    public async Task CaptureRightPinky()
    {
        RightPinkyFingerImagePath = "";
        var fingerResult = await CaptureFinger("RIGHT_PINKY");
        if (fingerResult?.ImagePath is not null)
        {
            IsRemoveRightPinkyEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                RightPinkyFingerImagePath = UpdateImageSource(fingerResult.ImagePath);

            });
        }
        OnPropertyChanged(nameof(RightPinkyFingerImagePath));
        OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
    }

    public void UpdateFingers(FingerPrintCaptureResult model, string bmp, string wsq, string isoPath, string EnumeratorId)
    {

        if (EnumeratorFingerPrints.Any(x => x.FingerType == model.FingerType))
        {
            EnumeratorFingerPrints.Remove(EnumeratorFingerPrints.Single(x => x.FingerType == model.FingerType));
        }

        var newOne = new EnumeratorFingerPrint()
        {
            Bmp = bmp,
            EnumeratorId = int.Parse(EnumeratorId),
            FingerType = model.FingerType,
            Wsq = wsq,
            Iso = isoPath,
        };
        EnumeratorFingerPrints.Add(newOne);

        OnPropertyChanged(nameof(EnumeratorFingerPrints));
    }


    private async Task<MyFingerPrintResult?> CaptureFinger(string fingerType)
    {
        var model = new MyFingerPrintResult();
        UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
        IsBusy = true;
        try
        {
            var initResult = await _fingerPrintService.LaunchAsync();
            if (initResult.Success)
            {
                UserDialogs.Instance.HideLoading();
                UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{fingerType}", SelectedEnumerator.Id, 3, 3, false));
                UserDialogs.Instance.HideLoading();

                if (captureResult.Success == true)
                {
                    UserDialogs.Instance.ShowLoading($"Processing Captured {_fingerPrintService.GetFingerName(fingerType)} Fingerprint, Please Wait.........", MaskType.Gradient);

                    if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                    {
                        await _fingerPrintService.ReleaseAsync();
                        await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    if (captureResult.Area < 60 || captureResult.Area is null)
                    {
                        await _fingerPrintService.ReleaseAsync();
                        await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The {_fingerPrintService.GetFingerName(fingerType)} Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    if (captureResult.Quality < 60 || captureResult.Quality is null)
                    {
                        await _fingerPrintService.ReleaseAsync();
                        await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    // check if Finger exists in any Enumerators saved Finger on Memory
                    if (EnumeratorFingerPrints != null && EnumeratorFingerPrints.Any())
                    {
                        foreach (var EnumeratorFp in EnumeratorFingerPrints)
                        {
                            if (EnumeratorFp.FingerType == captureResult.FingerType && EnumeratorFp.EnumeratorId == SelectedEnumerator.Id)
                            {
                                continue;
                            }

                            if (!string.IsNullOrEmpty(EnumeratorFp.Iso) && File.Exists(EnumeratorFp.Iso))
                            {
                                var EnumeratorWsq = await File.ReadAllBytesAsync(EnumeratorFp.Iso);
                                var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(EnumeratorWsq, captureResult.Iso2011Template));
                                if (score > 60)
                                {
                                    await _fingerPrintService.ReleaseAsync();
                                    await UserDialogs.Instance.AlertAsync(title: "Matching", message: $"This finger print has already been captured as {_fingerPrintService.GetFingerName(EnumeratorFp.FingerType)}. Capture correct Finger ", okText: "OK"); UserDialogs.Instance.HideLoading();
                                    return null;
                                }
                                else if (score < 0)
                                {
                                    await _fingerPrintService.ReleaseAsync();
                                    await UserDialogs.Instance.AlertAsync(title: "Error", message: $"{score} -  ", okText: "OK");
                                    UserDialogs.Instance.HideLoading();
                                    return null;
                                }
                            }
                           }
                        }

                    //Check if Finger exists on Any saved FMRs on FIle System
                    // Read all Saved FPs
                    var allFingerPrints = App.Database.GetTableRows<EnumeratorFingerPrint>("EnumeratorFingerPrint").ToList();
                    if (allFingerPrints != null &&  allFingerPrints.Any())
                    {
                        foreach (var fp in allFingerPrints)
                        {
                            if (fp.Id > 0)
                            {

                                if (fp.FingerType == captureResult.FingerType && fp.EnumeratorId == SelectedEnumerator.Id)
                                {
                                    continue;
                                }

                                if (!string.IsNullOrEmpty(fp.Iso) && File.Exists(fp.Iso))
                                {
                                    var fmrData = await File.ReadAllBytesAsync(fp.Iso!);

                                    var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", fp.EnumeratorId.ToString());

                                    var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                                    if (score > 60)
                                    {
                                        await _fingerPrintService.ReleaseAsync();
                                        await UserDialogs.Instance.AlertAsync(title: "Matching Finger", message: $"This finger print has already been captured as {_fingerPrintService.GetFingerName(fp.FingerType!)}. Capture correct Finger ", okText: "OK");
                                        UserDialogs.Instance.HideLoading();
                                        return null;
                                    }
                                    else if (score < 0)
                                    {
                                        await _fingerPrintService.ReleaseAsync();
                                        await UserDialogs.Instance.AlertAsync(title: "Error", message: $"{score} -  ", okText: "OK");
                                        UserDialogs.Instance.HideLoading();
                                        return null;
                                    }
                                }
                            }
                        }
                    }

                    var fpBmp = _fingerPrintService.GenerateBmp(captureResult.FpImage);
                    var imagePathTask = _fingerPrintService.SaveImageAsync(fpBmp, $"{SelectedEnumerator.UserName}_{fingerType}", "bmp");
                    var wsqPathTask = _fingerPrintService.SaveImageAsync(captureResult.WsqTemplate, $"{SelectedEnumerator.UserName}_{fingerType}", "wsq");
                    var isoPathTask = _fingerPrintService.SaveImageAsync(captureResult.Iso2011Template, $"{SelectedEnumerator.UserName}_{fingerType}", "fmr");

                    await Task.WhenAll(imagePathTask, wsqPathTask, isoPathTask);

                    var imagePath = imagePathTask.Result;
                    var wsqPath = wsqPathTask.Result;
                    var isoPath = isoPathTask.Result;

                    model.ImagePath = imagePath;
                    model.WsqPath = wsqPath;
                    model.IsoPath = isoPath;

                    UpdateFingers(captureResult, model.ImagePath, model.WsqPath, model.IsoPath, SelectedEnumerator.Id.ToString());
                }
                else
                {
                    await _fingerPrintService.ReleaseAsync();
                    UserDialogs.Instance.HideLoading();
                    await UserDialogs.Instance.AlertAsync(title: "Fingerprint Not Detected ", message: $"There was an issue detecting the fingerprint. Please try again placing the {_fingerPrintService.GetFingerName(fingerType)} finger at the fingerprint area", okText: "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    return null;
                }
            }
            else
            {
                await _fingerPrintService.ReleaseAsync();
                await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}\n Error Code: {initResult.Message}", okText: "OK");
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
                return null;
            }
        }
        catch (Exception ex)
        {
            await _fingerPrintService.ReleaseAsync();
            await UserDialogs.Instance.AlertAsync(title: "Fingerprint Not Detected ", message: $"There was an issue detecting the fingerprint {ex.Message}. Please try again placing the {_fingerPrintService.GetFingerName(fingerType)} finger at the fingerprint area", okText: "OK");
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
                await UserDialogs.Instance.AlertAsync(title: "Fatal Error", message: e.Message, okText: "OK");
            }
        }
        return model;

    }
    public ImageSource UpdateImageSource(string? fingerResult)
    {
        if (string.IsNullOrEmpty(fingerResult) || !File.Exists(fingerResult))
            return ImageSource.FromFile("fingerplaceholder.png");

        try
        {
            // Return a new FileImageSource instead of UriImageSource
            return ImageSource.FromFile(fingerResult);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
            return ImageSource.FromFile("fingerplaceholder.png");
        }
    }


    //public ImageSource UpdateImageSource(string? fingerResult)
    //{
    //    if (string.IsNullOrEmpty(fingerResult))
    //        return ImageSource.FromFile("fingerplaceholder.png");

    //    return new UriImageSource
    //    {
    //        Uri = new Uri($"file://{fingerResult}?t={DateTime.Now.Ticks}"),
    //        CachingEnabled = false,
    //    };
    //}
    public ImageSource UpdateImageSourceNoTicks(string? fingerResult)
    {
        if (string.IsNullOrEmpty(fingerResult))
            return ImageSource.FromFile("fingerplaceholder.png");

        // If the path is a remote URL, use UriImageSource
        if (Uri.TryCreate(fingerResult, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return new UriImageSource
            {
                Uri = uri,
                CachingEnabled = false,
            };
        }
        // Otherwise, treat as a local file
        return ImageSource.FromFile(fingerResult);
    }


    [RelayCommand]
    public async Task RemoveLeftThumbFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveLeftIndexFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveLeftMiddleFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveLeftRingFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveLeftPinkyFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveRightThumbFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveRightIndexFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveRightMiddleFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveRightRingFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    [RelayCommand]
    public async Task RemoveRightPinkyFingerPrintAsync(string finger) { await RemoveFingerPrintAsync(finger); IsBusy = false; }
    public async Task RemoveFingerPrintAsync(string finger)
    {
        finger = finger.ToUpper();
        IsBusy = true;
        try
        {
            await _fingerPrintService.RemoveImageAsync($"{SelectedEnumerator.UserName}_{finger}.bmp");
            await _fingerPrintService.RemoveImageAsync($"{SelectedEnumerator.UserName}_{finger}.wsq");
            await _fingerPrintService.RemoveImageAsync($"{SelectedEnumerator.UserName}_{finger}.fmr");

            var theFingerToRemove = EnumeratorFingerPrints.SingleOrDefault(x => x.EnumeratorId == SelectedEnumerator.Id && x.FingerType?.Contains(finger) == true);

            if (theFingerToRemove != null)
            {
                EnumeratorFingerPrints.Remove(theFingerToRemove);
                OnPropertyChanged(nameof(EnumeratorFingerPrints));
            }
            if (finger.Contains("RIGHT_THUMB"))
            {
                IsRemoveRightThumbEnabled = false;
                RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_THUMB"));
                OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
                OnPropertyChanged(nameof(RightThumbFingerImagePath));

            }
            if (finger.Contains("RIGHT_INDEX"))
            {
                RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_INDEX"));
                IsRemoveRightIndexEnabled = false;
                OnPropertyChanged(nameof(RightIndexFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
            }
            if (finger.Contains("RIGHT_MIDDLE"))
            {
                RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_MIDDLE"));
                IsRemoveRightMiddleEnabled = false;
                OnPropertyChanged(nameof(RightMiddleFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
            }

            if (finger.Contains("RIGHT_RING"))
            {
                RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_RING"));
                IsRemoveRightRingEnabled = false;
                OnPropertyChanged(nameof(RightRingFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
            }
            if (finger.Contains("RIGHT_PINKY"))
            {
                RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "RIGHT_PINKY"));
                IsRemoveRightPinkyEnabled = false;
                OnPropertyChanged(nameof(RightPinkyFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
            }
            if (finger.Contains("LEFT_THUMB"))
            {
                IsRemoveLeftThumbEnabled = false;
                LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_THUMB"));
                OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
                OnPropertyChanged(nameof(LeftThumbFingerImagePath));
            }
            if (finger.Contains("LEFT_INDEX"))
            {
                LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_INDEX"));
                IsRemoveLeftIndexEnabled = false;
                OnPropertyChanged(nameof(LeftIndexFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));
            }
            if (finger.Contains("LEFT_MIDDLE"))
            {
                LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_MIDDLE"));
                IsRemoveLeftMiddleEnabled = false;
                OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
            }

            if (finger.Contains("LEFT_RING"))
            {
                LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_RING"));
                IsRemoveLeftRingEnabled = false;
                OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
                OnPropertyChanged(nameof(LeftRingFingerImagePath));
            }
            if (finger.Contains("LEFT_PINKY"))
            {
                LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(EnumeratorFingerPrints, "LEFT_PINKY"));
                IsRemoveLeftPinkyEnabled = false;
                OnPropertyChanged(nameof(IsRemoveLeftPinkyEnabled));
                OnPropertyChanged(nameof(LeftPinkyFingerImagePath));
            }

        }
        catch (Exception ex)
        {
            await UserDialogs.Instance.AlertAsync("Error removing fingerprint", "Error", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }


    [RelayCommand]
    public async Task SaveEnumeratorFingerPrintsAsync()
    {
        try
        {

            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                Console.WriteLine(AppResources.OfflineText);
                return;
            }
            //check if user is logged in 
            if (string.IsNullOrEmpty(Settings.UserName.ToString()))
            {
                Console.WriteLine(AppResources.OfflineText);
                return;
            }

            UserDialogs.Instance.ShowLoading("Please Wait, Uploading captured bios.........", MaskType.Gradient);
            IsBusy = true;

            var model = new EnumeratorSubmitFingerprintsVm();
            List<EnumeratorFingerPrint> fpToSync = new List<EnumeratorFingerPrint>();
            foreach (var fingerPrint in EnumeratorFingerPrints)
            {
                var newFingerPrint = fingerPrint;
                var base64Bmp = await _fingerPrintService.ReadFileAsBase64String(fingerPrint.Bmp);
                var base64Wsq = await _fingerPrintService.ReadFileAsBase64String(fingerPrint.Wsq);
                var base64Iso = await _fingerPrintService.ReadFileAsBase64String(fingerPrint.Iso);
                newFingerPrint.Bmp = base64Bmp;
                newFingerPrint.Wsq = base64Wsq;
                newFingerPrint.Iso = base64Iso;

                fpToSync.Add(newFingerPrint);
            }

            model.EnumeratorFingerPrints = fpToSync;
            model.EnumeratorId = SelectedEnumerator.Id;


            if (model.EnumeratorFingerPrints != null && model.EnumeratorFingerPrints.Count() > 0)
            {
                var json = JsonConvert.SerializeObject(model);
                var resultX = await _api.UpdateEnumeratorFingerPrints(model, Settings.AccessToken);
                if(resultX != null && resultX.Error != null)
                {
                    UserDialogs.Instance.HideLoading();
                    await UserDialogs.Instance.AlertAsync("FingerPrints Not Saved", $"Fingerprints could not  saved {resultX.ErrorDescription}", "OK");
                    return;
                }
                else
                {
                    UserDialogs.Instance.HideLoading();
                    await UserDialogs.Instance.AlertAsync("All Fingers saved Successfully", "Success", "OK");
                }
            }
            else
            {
                UserDialogs.Instance.HideLoading();
                await UserDialogs.Instance.AlertAsync("No Fingerprints Captured to Save", "Error", "OK");
                return;
            }
        }
        catch (Exception e)
        {
            UserDialogs.Instance.HideLoading();
            await UserDialogs.Instance.AlertAsync(e.Message, "Error", "OK");
        }
        finally
        {
            IsBusy = false;
            UserDialogs.Instance.HideLoading();
        }


    }

    public Task Initialization { get; }
}


