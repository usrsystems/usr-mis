using Acr.UserDialogs;
using Android.AdServices.AdSelection;
using Android.Hardware.Camera2;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels;

public partial class FingerPrintHouseholdMemberCaptureViewModel : LocalBaseViewModel, IAsyncInitialization
{

    private readonly IFingerPrintService _fingerPrintService;
    private ObservableRangeCollection<HouseholdMemberFingerPrint> _memberFingerPrint = [];
    private ObservableRangeCollection<HouseholdMemberMissingFingerPrint> _missingMemberFingerPrints = new();
    private ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _missingFingerReasons = new();
    public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();
    public ObservableRangeCollection<SystemCodeDetail> ConsentReasons = new();

    public ObservableRangeCollection<HouseholdMemberFingerPrint> MemberFingerPrints
    {
        get { return _memberFingerPrint; }
        set { SetProperty(ref _memberFingerPrint, value); }
    }

    public FingerPrintHouseholdMemberCaptureViewModel(IFingerPrintService fingerPrintService, string memberId)
    {
        _fingerPrintService = fingerPrintService;

        MemberId = memberId;


        //LoadBooleanOptions
        var bololeanAnswers = App.Database.SystemCodeDetailsGetByCode("BA");
        foreach (var item in bololeanAnswers)
        {
            LoadedBooleanOptions.Add((SystemCodeDetail)item);
        }

        //LoadConsents
        var consentreasons = App.Database.SystemCodeDetailsGetByCode("ConsentReasons");
        foreach (var item in consentreasons)
        {
            LoadedConsentReasonsOptions.Add((SystemCodeDetail)item);
        }


        //Missing FingerPrint Reasons
        var missingfingerprintreasons = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", memberId.ToString());
        var allreasonslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
        var consentreasonsetup = App.Database.SystemCodeDetailsGetByCode("MissingFingerReasons");
        if (missingfingerprintreasons != null && missingfingerprintreasons.Count > 0)
        {
            foreach (var item in consentreasonsetup)
            {
                var reason = missingfingerprintreasons.Where(s => s.ReasonId == item.Id).FirstOrDefault();
                if (reason != null)
                {
                    allreasonslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });
                
                }
                else
                {
                    allreasonslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });

                }
            }
            LoadeMissingFingerReasons.AddRange(allreasonslist);

        }
        else
        {
            var allreasons = new List<SelectableItemWrapper<SystemCodeDetail>>();
            var consentreasonssetup = App.Database.SystemCodeDetailsGetByCode("MissingFingerReasons");
            foreach (var item in consentreasonssetup)
            {
                allreasonslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
            }

            LoadeMissingFingerReasons.AddRange(allreasonslist);
        }


        Initialization = LoadMemberAsync(MemberId);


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
        OnPropertyChanged(nameof(MissingMemberFingerPrints));


    }


    private async Task LoadMemberAsync(string id)
    {
       

        var loadedMember = App.Database.GetTableRows<RegistrationMember>("RegistrationMember").FirstOrDefault(x => x.MemberUniqueId == id);
        if (loadedMember == null)
        {
            await UserDialogs.Instance.AlertAsync("Member not found", "Error", "OK");
            return;
        }

        var fingerstypes = App.Database.SystemCodeDetailsGetByCode("FingersTypes");

        SelectedMember = loadedMember;

        var items = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").Where(x => x.HouseholdMemberId == loadedMember.Id).ToList();
        MemberFingerPrints.Clear();
        MemberFingerPrints.AddRange(items);
        if (MemberFingerPrints.Any())
        {
            LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_THUMB"));
            LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_INDEX"));
            LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_MIDDLE"));
            LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_RING"));
            LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_PINKY"));
            RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_THUMB"));
            RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_INDEX"));
            RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE"));
            RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_RING"));
            RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_PINKY"));
            IsRemoveLeftThumbEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_THUMB");
            IsRemoveLeftIndexEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_INDEX");
            IsRemoveLeftMiddleEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_MIDDLE");
            IsRemoveLeftRingEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_RING");
            IsRemoveLeftPinkyEnabled = IsImageCaptured(MemberFingerPrints, "LEFT_PINKY");
            IsRemoveRightThumbEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_THUMB");
            IsRemoveRightIndexEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_INDEX");
            IsRemoveRightMiddleEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE");
            IsRemoveRightRingEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_RING");
            IsRemoveRightPinkyEnabled = IsImageCaptured(MemberFingerPrints, "RIGHT_PINKY");

        }

    }
    public ObservableRangeCollection<SystemCodeDetail> LoadedConsentReasonsOptions
    {
        get => ConsentReasons;
        set => SetProperty(ref ConsentReasons, value);
    }


    public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadeMissingFingerReasons
    {
        get { return _missingFingerReasons; }
        set => SetProperty(ref _missingFingerReasons, value);
    }

    public ObservableRangeCollection<HouseholdMemberMissingFingerPrint> MissingMemberFingerPrints
    {
        get { return _missingMemberFingerPrints; }
        set { SetProperty(ref _missingMemberFingerPrints, value); }
    }


    public bool IsImageCaptured(ObservableRangeCollection<HouseholdMemberFingerPrint> files, string name)
    {
        return files?.Any(x => x.Bmp?.Contains(name) == true) == true;
    }
    public string? GetImageCaptured(ObservableRangeCollection<HouseholdMemberFingerPrint> files, string name)
    {
        if (files == null || !files.Any())
            return "";

        var path = files.FirstOrDefault(x => x.Bmp != null && x.Bmp.Contains(name))?.Bmp;
        return path;
    }


    [ObservableProperty]
    private string _memberId;

    [ObservableProperty]
    private RegistrationMember selectedMember;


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
        var fingerResult = await CaptureFinger("LEFT_THUMB", MemberId);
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
        var fingerResult = await CaptureFinger("LEFT_INDEX", MemberId);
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
        var fingerResult = await CaptureFinger("LEFT_MIDDLE", MemberId);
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
        var fingerResult = await CaptureFinger("LEFT_RING", MemberId);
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
        var fingerResult = await CaptureFinger("LEFT_PINKY", MemberId);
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
        var fingerResult = await CaptureFinger("RIGHT_THUMB", MemberId);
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
        var fingerResult = await CaptureFinger("RIGHT_INDEX", MemberId);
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
        var fingerResult = await CaptureFinger("RIGHT_MIDDLE", MemberId);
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
        var fingerResult = await CaptureFinger("RIGHT_RING", MemberId);
        if (fingerResult?.ImagePath is not null)
        {

            IsRemoveRightRingEnabled = true;
            await MainThread.InvokeOnMainThreadAsync(() =>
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
        var fingerResult = await CaptureFinger("RIGHT_PINKY", MemberId);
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

    public void UpdateFingers(FingerPrintCaptureResult model, string bmp, string wsq, string isoPath, string memberId)
    {
        var fingertype = App.Database.SystemCodeDetailGetByCode("FingersTypes", model.FingerType.ToString());
        if (MemberFingerPrints.Any(x => x.FingerTypeCode == model.FingerType))
        {
            MemberFingerPrints.Remove(MemberFingerPrints.Single(x => x.FingerTypeCode == model.FingerType));
        }

        var newOne = new HouseholdMemberFingerPrint()
        {
            Bmp = bmp,
            HouseholdMemberId = int.Parse(memberId),
            RespondentHouseholdId = SelectedMember.HouseholdId,
            FingerTypeCode = model.FingerType,
            FingerTypeId = fingertype?.Id ?? 0,
            Wsq = wsq,
            Iso = isoPath,
        };
        MemberFingerPrints.Add(newOne);

        OnPropertyChanged(nameof(MemberFingerPrints));
    }


    public static string GetFingerName(string fingerCode)
    {
        if (string.IsNullOrWhiteSpace(fingerCode))
            return string.Empty;
        var parts = fingerCode.Split('_');
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
                parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..].ToLower();
        }
        return string.Join(" ", parts);
    }
    private async Task<MyFingerPrintResult?> CaptureFinger(string finger, string memberId)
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
                var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{finger}", SelectedMember.Id, 3, 3, false));
                UserDialogs.Instance.HideLoading();
                if (captureResult != null && captureResult.Success == true)
                {
                    UserDialogs.Instance.ShowLoading($"Processing Captured {GetFingerName(finger)} Fingerprint, Please Wait.........", MaskType.Gradient);

                    if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                    {
                        await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    if (captureResult.Area < 60 || captureResult.Area is null)
                    {
                        await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The {GetFingerName(finger)} Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    if (captureResult.Quality < 60 || captureResult.Quality is null)
                    {
                        await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }

                    // check if Finger exists in any members saved Finger on Memory
                    if (MemberFingerPrints.Any())
                    {
                        foreach (var memberFp in MemberFingerPrints)
                        {
                            if (memberFp.FingerTypeCode == captureResult.FingerType && memberFp.HouseholdMemberId == SelectedMember.Id)
                            {
                                continue;
                            }

                            var memberWsq = await File.ReadAllBytesAsync(memberFp.Iso);
                            var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(memberWsq, captureResult.Iso2011Template));
                            if (score > 60)
                            {
                                await UserDialogs.Instance.AlertAsync(title: "Matching", message: $"This finger print has already been captured as {GetFingerName(memberFp.FingerTypeCode)}. Capture correct Finger ", okText: "OK"); UserDialogs.Instance.HideLoading();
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

                    //Check if Finger exists on Any saved FMRs on FIle System
                    // Read all Saved FPs
                    var allFingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").ToList();
                    if (allFingerPrints.Any())
                    {
                        foreach (var fp in allFingerPrints)
                        {
                            if (fp.FingerTypeCode == captureResult.FingerType && fp.HouseholdMemberId == SelectedMember.Id)
                            {
                                continue;
                            }

                            var fmrData = await File.ReadAllBytesAsync(fp.Iso!);

                            var member = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "Id", fp.HouseholdMemberId.ToString());

                            var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                            if (score > 60 && member != null)
                            {
                                await UserDialogs.Instance.AlertAsync(title: "Matching Finger", message: $"This finger print has already been captured as {GetFingerName(fp.FingerTypeCode!)} by {member.MemberFullName}. Capture correct Finger ", okText: "OK");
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

                    var fpBmp = _fingerPrintService.GenerateBmp(captureResult.FpImage);
                    var imagePathTask = _fingerPrintService.SaveImageAsync(fpBmp, $"{MemberId}_{finger}", "bmp");
                    var wsqPathTask = _fingerPrintService.SaveImageAsync(captureResult.WsqTemplate, $"{MemberId}_{finger}", "wsq");
                    var isoPathTask = _fingerPrintService.SaveImageAsync(captureResult.Iso2011Template, $"{MemberId}_{finger}", "fmr");

                    await Task.WhenAll(imagePathTask, wsqPathTask, isoPathTask);

                    var imagePath = imagePathTask.Result;
                    var wsqPath = wsqPathTask.Result;
                    var isoPath = isoPathTask.Result;

                    model.ImagePath = imagePath;
                    model.WsqPath = wsqPath;
                    model.IsoPath = isoPath;

                    UpdateFingers(captureResult, model.ImagePath, model.WsqPath, model.IsoPath, SelectedMember.Id.ToString());
                }
                else
                {
                    UserDialogs.Instance.HideLoading();
                    await UserDialogs.Instance.AlertAsync(title: "Fingerprint Not Detected", message: $"The Fingerprint for finger {GetFingerName(finger)}  could not captured or detected, Please try again. {captureResult.Message}", okText: "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    return null;
                }
            }
            else
            {
                await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader.Please try again \n {initResult.Message}", okText: "OK");
                UserDialogs.Instance.HideLoading();
                IsBusy = false;
                return null;
            }
        }
        catch (Exception ex)
        {
            await UserDialogs.Instance.AlertAsync(title: "Fingerprint Not Detected", message: $"The Fingerprint for finger {GetFingerName(finger)}  could not captured or detected, Please try again. {ex.Message}", okText: "OK");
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
        if (string.IsNullOrEmpty(fingerResult))
            return ImageSource.FromFile("fingerplaceholder.png");

        return new UriImageSource
        {
            Uri = new Uri($"file://{fingerResult}?t={DateTime.Now.Ticks}"),
            CachingEnabled = false,
        };
    }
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
            await _fingerPrintService.RemoveImageAsync($"{MemberId}_{finger}.bmp");
            await _fingerPrintService.RemoveImageAsync($"{MemberId}_{finger}.wsq");
            await _fingerPrintService.RemoveImageAsync($"{MemberId}_{finger}.fmr");

            var theFingerToRemove = MemberFingerPrints.SingleOrDefault(x => x.HouseholdMemberId == SelectedMember.Id && x.FingerTypeCode?.Contains(finger) == true);

            if (theFingerToRemove != null)
            {
                MemberFingerPrints.Remove(theFingerToRemove);
                OnPropertyChanged(nameof(MemberFingerPrints));
            }
            if (finger.Contains("RIGHT_THUMB"))
            {
                IsRemoveRightThumbEnabled = false;
                RightThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_THUMB"));
                OnPropertyChanged(nameof(IsRemoveRightThumbEnabled));
                OnPropertyChanged(nameof(RightThumbFingerImagePath));

            }
            if (finger.Contains("RIGHT_INDEX"))
            {
                RightIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_INDEX"));
                IsRemoveRightIndexEnabled = false;
                OnPropertyChanged(nameof(RightIndexFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightIndexEnabled));
            }
            if (finger.Contains("RIGHT_MIDDLE"))
            {
                RightMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_MIDDLE"));
                IsRemoveRightMiddleEnabled = false;
                OnPropertyChanged(nameof(RightMiddleFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightMiddleEnabled));
            }

            if (finger.Contains("RIGHT_RING"))
            {
                RightRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_RING"));
                IsRemoveRightRingEnabled = false;
                OnPropertyChanged(nameof(RightRingFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightRingEnabled));
            }
            if (finger.Contains("RIGHT_PINKY"))
            {
                RightPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "RIGHT_PINKY"));
                IsRemoveRightPinkyEnabled = false;
                OnPropertyChanged(nameof(RightPinkyFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveRightPinkyEnabled));
            }
            if (finger.Contains("LEFT_THUMB"))
            {
                IsRemoveLeftThumbEnabled = false;
                LeftThumbFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_THUMB"));
                OnPropertyChanged(nameof(IsRemoveLeftThumbEnabled));
                OnPropertyChanged(nameof(LeftThumbFingerImagePath));
            }
            if (finger.Contains("LEFT_INDEX"))
            {
                LeftIndexFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_INDEX"));
                IsRemoveLeftIndexEnabled = false;
                OnPropertyChanged(nameof(LeftIndexFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveLeftIndexEnabled));
            }
            if (finger.Contains("LEFT_MIDDLE"))
            {
                LeftMiddleFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_MIDDLE"));
                IsRemoveLeftMiddleEnabled = false;
                OnPropertyChanged(nameof(LeftMiddleFingerImagePath));
                OnPropertyChanged(nameof(IsRemoveLeftMiddleEnabled));
            }

            if (finger.Contains("LEFT_RING"))
            {
                LeftRingFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_RING"));
                IsRemoveLeftRingEnabled = false;
                OnPropertyChanged(nameof(IsRemoveLeftRingEnabled));
                OnPropertyChanged(nameof(LeftRingFingerImagePath));
            }
            if (finger.Contains("LEFT_PINKY"))
            {
                LeftPinkyFingerImagePath = UpdateImageSource(GetImageCaptured(MemberFingerPrints, "LEFT_PINKY"));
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

    private SystemCodeDetail _selectedApplicantConsentNote;
    public SystemCodeDetail SelectedApplicantConsentNote
    {
        get => _selectedApplicantConsentNote;
        set
        {
            if (this._selectedApplicantConsentNote == value) return;
            this._selectedApplicantConsentNote = value;
            if (_selectedApplicantConsentNote != null && _selectedApplicantConsentNote.Code == "No")
            {
                IsApplicantNotConsented = true;
                IsMemberConsented = false;
                SelectedMember.MemberFingerprintConsentId = _selectedApplicantConsentNote.Id;
            }
            else
            {
                IsApplicantNotConsented = false;
                IsMemberConsented = true;
                SelectedMember.MemberFingerprintConsentId = _selectedApplicantConsentNote.Id;
            }
            this.OnPropertyChanged();
        }
    }

    private SystemCodeDetail _selectedConsentReasons;

    public SystemCodeDetail SelectedConsentReasons
    {
        get => _selectedConsentReasons;
        set
        {
            if (this._selectedConsentReasons == value) return;
            this._selectedConsentReasons = value;
            if (_selectedConsentReasons != null && _selectedConsentReasons.Code == "Others")
            {
                IsApplicantConsentedOther = _selectedConsentReasons.Code == "Others";
                SelectedMember.MemberConsentReasonId = _selectedConsentReasons.Id;
            }
            else
            {
                IsApplicantConsentedOther = false;
                SelectedMember.MemberConsentReasonId = _selectedConsentReasons.Id;
            }
            this.OnPropertyChanged();
        }
    }
    public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanOptions
    {
        get => BooleanAnswers;
        set => SetProperty(ref BooleanAnswers, value);
    }

    public bool isApplicantNotConsented;
    public bool IsApplicantNotConsented
    {
        get => isApplicantNotConsented;
        set { SetProperty(ref isApplicantNotConsented, value); }
    }

    public bool isMemberConsented;
    public bool IsMemberConsented
    {
        get => isMemberConsented;
        set { SetProperty(ref isMemberConsented, value); }
    }

    public bool isApplicantConsentedOther;
    public bool IsApplicantConsentedOther
    {
        get => isApplicantConsentedOther;
        set { SetProperty(ref isApplicantConsentedOther, value); }
    }

    [RelayCommand]
    public async Task SaveMemberFingerPrintsAsync()
    {
        try
        {

            //Update the Members
            if (SelectedApplicantConsentNote != null)
            {
                SelectedMember.MemberFingerprintConsentId = SelectedApplicantConsentNote.Id;

                if (SelectedApplicantConsentNote.Code == "No")
                {
                    if (SelectedConsentReasons != null)
                    {
                        SelectedMember.MemberConsentReasonId = SelectedConsentReasons.Id;
                    }
                }
                else
                {

                    SelectedMember.MemberConsentReasonId = null;
                }
            }
            else
            {
                await UserDialogs.Instance.AlertAsync("Please select a consent option for the member", "Error", "OK");
                return;
            }

            if (SelectedApplicantConsentNote != null && SelectedApplicantConsentNote.Code == "Yes")
            {
                var items = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").Where(x => x.HouseholdMemberId == SelectedMember.Id).ToList();

                foreach (var item in items)
                {
                    await App.Database.DeleteAsync(item);
                }

                foreach (var memberFingerPrint in MemberFingerPrints)
                {
                    await App.Database.CreateAsync(memberFingerPrint);
                }

                //remove all the  MissingMemberFingerPrints of the member before updating
                var existingMissingFingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint").Where(x => x.HouseholdMemberId == SelectedMember.Id).ToList();
                foreach (var existingMissingFingerPrint in existingMissingFingerprints)
                {
                    await App.Database.DeleteAsync(existingMissingFingerPrint);
                }

                foreach (var membermissingFingerPrint in MissingMemberFingerPrints)
                {
                    membermissingFingerPrint.ReasonId = membermissingFingerPrint.SelectedFingerMissingReason.Id;
                    membermissingFingerPrint.HouseholdMemberId = SelectedMember.Id;
                    await App.Database.CreateAsync(membermissingFingerPrint);
                }
            }


            await App.Database.AddOrUpdateAsync(SelectedMember);

            var toast = Toast.Make("Household Member Details Updated Successfully", CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
            await toast.Show();

            //RegistrationDetailPage if all member fingerprints  consentId has been updated
            var allMembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember").Where(x => x.HouseholdId == SelectedMember.HouseholdId && x.MemberFingerprintConsentId ==null).ToList();
            if(allMembers != null && allMembers.Count > 0)
            {
                await Shell.Current.GoToAsync($"../../{nameof(HouseholdMemberFingerPrintsPage)}?{nameof(HouseholdMemberFingerPrintsPage.RegistrationId)}={SelectedMember.HouseholdId}");
            }
            else
            {
               await Shell.Current.GoToAsync($"../{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={SelectedMember.HouseholdId}");
            }
        }
        catch (Exception e)
        {
            await UserDialogs.Instance.AlertAsync(e.Message, "Error", "OK");
        }
    }

    public Task Initialization { get; }
}