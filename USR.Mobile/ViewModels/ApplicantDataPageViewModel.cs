using Acr.UserDialogs;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using MvvmHelpers;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Popups;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class ApplicantDataPageViewModel : LocalBaseViewModel, IAsyncInitialization
    {

        public ObservableRangeCollection<SystemCodeDetail> AlternatePhoneOptions = new();

        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();

        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNoteReasons = new();

        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNote = new();

        public ObservableRangeCollection<SystemCodeDetail> IsApplicantMemberOptions = new();

        public ObservableRangeCollection<SystemCodeDetail> ApplicantRelationshipOptions = new();

        public ObservableRangeCollection<SystemCodeDetail> IsApplicantHead = new();

        public ObservableRangeCollection<SystemCodeDetail> PhoneOwnershipOptions = new();

        public ObservableRangeCollection<MasterName> suggestedNames = new();

        public ObservableRangeCollection<SystemCodeDetail> PhoneNumberOwnership = new();

        private readonly FingerPrintService _fingerPrintService;

        private ObservableRangeCollection<HouseholdMemberFingerPrint> _memberFingerPrint = [];

        private ObservableRangeCollection<HouseholdMemberMissingFingerPrint> _missingMemberFingerPrints = new();

        private ObservableRangeCollection<SystemCodeDetail> _missingFingerReasons = new();


        private ObservableRangeCollection<RegistrationMember> _househodlMember = new();

        public ObservableRangeCollection<HouseholdMemberFingerPrint> MemberFingerPrints
        {
            get { return _memberFingerPrint; }
            set { SetProperty(ref _memberFingerPrint, value); }
        }

        private bool hasIdentityType;

        private bool isICCDocumentType = false;

        private MasterName _selectedMasterPopup;


        public ApplicantDataPageViewModel(int registrationId = 0)
        {

            _fingerPrintService = new FingerPrintService();

            Registration data = null;

            IsEdit = false;

            var masternames = App.Database.GetTableRows<MasterName>("MasterName", "Name", "None").FirstOrDefault();
            if (masternames == null)
            {
                SelectedMasterPopup = new MasterName
                {
                    Name = "None",
                    IsActive = true
                };

                App.Database.Create(SelectedMasterPopup);

                SelectedMasterFirstNamePopup = SelectedMasterPopup;
                SelectedMasterMiddleNamePopup = SelectedMasterPopup;
                SelectedMasterLastNamePopup = SelectedMasterPopup;
                SelectedMasterFourthNamePopup = SelectedMasterPopup;
            }
            else
            {
                SelectedMasterFirstNamePopup = masternames;
                SelectedMasterMiddleNamePopup = masternames;
                SelectedMasterLastNamePopup = masternames;
                SelectedMasterFourthNamePopup = masternames;
            }


            FirstNameSelectedCommand = new Command(name => ExecuteFirstNameSelectedCommand(name as MasterName));
            MiddleNameSelectedCommand = new Command(name => ExecuteMiddleNameSelectedCommand(name as MasterName));
            LastNameSelectedCommand = new Command(name => ExecuteLastNameSelectedCommand(name as MasterName));
            FourthNameSelectedCommand = new Command(name => ExecuteFourthNameSelectedCommand(name as MasterName));

            IsUnderVerificationVisit = false;

            if (registrationId > 0)
            {

                Registration = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());

                data = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());

                if (Registration != null)
                {

                    IsEdit = data != null;

                    Registration = data != null ? data : new Registration
                    {
                        Id = registrationId,
                    };

                    Member = new RegistrationMember();
                }
            }
            else
            {
                Registration = new Registration
                {
                    UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString(),
                };
                Member = new RegistrationMember();
                IsHouseholdRegistration = true;
            }

            var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Registration.Id.ToString());
            foreach (var item in members)
            {
             
                LoadedHouseholdMembers.Add(item);
            }


            

            var Enumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
            //LoadIdentityOptions
            var IdenityOptions = App.Database.SystemCodeDetailsGetByCode("IDType");
            foreach (var item in IdenityOptions)
            {
                item.Description = Translate(item.Code);
                LoadedIdentityOptions.Add((SystemCodeDetail)item);
            }


            var applicantishead = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in applicantishead)
            {
                item.Description = Translate(item.Code);
                LoadedIsApplicantHead.Add((SystemCodeDetail)item);
            }



            var isapplicantmember = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in isapplicantmember)
            {
                item.Description = Translate(item.Code);
                LoadedIsApplicantMemberOptions.Add((SystemCodeDetail)item);

            }


            var booleanAnswers = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in booleanAnswers)
            {
                LoadedMainAplicantConseNote.Add((SystemCodeDetail)item);
            }


            var alternatebooleanoptions = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in alternatebooleanoptions)
            {
                item.Description = Translate(item.Code);
                LoadedAlternativePhoneOwnershipOptions.Add((SystemCodeDetail)item);
            }


            var consentReasons = App.Database.SystemCodeDetailsGetByCode("ConsentReasons");
            foreach (var item in consentReasons)
            {
                item.Description = Translate(item.Code);
                LoadedMainApplciantConsentReasons.Add((SystemCodeDetail)item);
            }



            var relationships = App.Database.SystemCodeDetailsGetByCode("APPLICANTRELATIONSHIP");
            foreach (var item in relationships)
            {
                item.Description = Translate(item.Code);
                LoadedApplicantRelationshipOptions.Add((SystemCodeDetail)item);
            }

            //LoadPhoneOwnership
            var phoneOwnership = App.Database.SystemCodeDetailsGetByCode("PhoneOwnership");
            foreach (var item in phoneOwnership)
            {
                item.Description = Translate(item.Code);
                LoadedPhoneOwnership.Add((SystemCodeDetail)item);
            }


            var suggestednames = App.Database.GetTableRows<MasterName>("MasterName");
            foreach (var item in suggestednames)
            {
                LoadedSuggestedNames.Add((MasterName)item);
            }


            if (data != null)
            {
                SelectedIsApplicantHead = LoadedIsApplicantHead.FirstOrDefault(x => x.Id == Registration.IsApplicantHeadId) ?? null;
                SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.PhoneOwnershipId) ?? null;
                SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.AlternatePhoneOwnershipId) ?? null;
                SelectedApplicantmember = LoadedIsApplicantMemberOptions.FirstOrDefault(x => x.Id == Registration.IsApplicantHHMemberId) ?? null;
                SelectedAlternativePhoneOption = LoadedAlternativePhoneOwnershipOptions.FirstOrDefault(x => x.Id == Registration.HasAlternatePhoneId) ?? null;
                SelectedMainApplicantConsentNote = LoadedMainAplicantConseNote.FirstOrDefault(x => x.Id == Registration.RespondentFingerPrintConsentId) ?? null;
                SelectedMainApplicantReasons = LoadedMainApplciantConsentReasons.FirstOrDefault(x => x.Id == Registration.RespondentConsentReasonId) ?? null;
                SelectedApplicantRelationship = LoadedApplicantRelationshipOptions.FirstOrDefault(x => x.Id == Registration.ApplicantRelationshipId) ?? null;
               
                if(Registration.ApplicantId!= null && Registration.ApplicantId >0)
                {
                    SelectedHouseholdMember = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "Id", Registration.ApplicantId.ToString());
                }
                //Household Head Details
                SelectedMasterFirstNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.FirstName) ?? new MasterName { Name = "None" };
                SelectedMasterMiddleNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.MiddleName) ?? new MasterName { Name = "None" };
                SelectedMasterLastNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.LastName) ?? new MasterName { Name = "None" };
                SelectedMasterFourthNamePopup = LoadedSuggestedNames.FirstOrDefault(x => x.Name == Registration.OtherNames) ?? new MasterName { Name = "None" };
                SelectedIdenityType = LoadedIdentityOptions.FirstOrDefault(x => x.Id == Registration.IdentityTypeId) ?? null;
                IdentificationImagePath = Registration.IdentificationPhoto;

                LoadHouseholdAsync(Registration.UniqueId);
            }


            if (Registration != null)
            {
                if (Registration.PhoneNumber != null && Registration.PhoneNumber.StartsWith("252"))
                {
                    Registration.PhoneNumber = Registration.PhoneNumber.Substring(3);
                }

                Registration.CountryCode = "+252";

                Registration.OtherCountryCode = "+252";
            }

            CaptureICCPhotoCommand = new Command(DoCaptureICCPhoto, () => MediaPicker.IsCaptureSupported);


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

        private async Task LoadHouseholdAsync(string id)
        {
            var missingfingerreasons = App.Database.SystemCodeDetailsGetByCode("MissingFingerReasons");
            if (missingfingerreasons.Any())
            {
                LoadeMissingFingerReasons.ReplaceRange(missingfingerreasons);
            }

            var fingerstypes = App.Database.SystemCodeDetailsGetByCode("FingersTypes");


            var items = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").Where(x => x.RespondentHouseholdId == Registration.Id && x.HouseholdMemberId is null).ToList();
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
            var fingerResult = await CaptureFinger("LEFT_THUMB", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("LEFT_INDEX", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("LEFT_MIDDLE", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("LEFT_RING", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("LEFT_PINKY", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("RIGHT_THUMB", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("RIGHT_INDEX", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("RIGHT_MIDDLE", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("RIGHT_RING", Registration.UniqueId);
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
            var fingerResult = await CaptureFinger("RIGHT_PINKY", Registration.UniqueId);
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

        public void UpdateFingers(FingerPrintCaptureResult model, string bmp, string wsq, string isoPath)
        {
            var fingertype = App.Database.SystemCodeDetailGetByCode("FingersTypes", model.FingerType.ToString());
            if (MemberFingerPrints.Any(x => x.FingerTypeCode == model.FingerType))
            {
                MemberFingerPrints.Remove(MemberFingerPrints.Single(x => x.FingerTypeCode == model.FingerType));
            }

            var newOne = new HouseholdMemberFingerPrint()
            {
                Bmp = bmp,
                RespondentHouseholdId = Registration.Id,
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
                    var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{finger}", Registration.Id, 3, 3, false));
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
                                if (memberFp.FingerTypeCode == captureResult.FingerType && memberFp.HouseholdMemberId is not null)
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
                                if (fp.FingerTypeCode == captureResult.FingerType && fp.HouseholdMemberId is not null)
                                {
                                    continue;
                                }

                                var fmrData = await File.ReadAllBytesAsync(fp.Iso!);

                                var score = await Task.Run(() => _fingerPrintService.CompareTemplatesISO2011(fmrData, captureResult.Iso2011Template));

                                if (score > 60 && Registration != null)
                                {
                                    await UserDialogs.Instance.AlertAsync(title: "Matching Finger", message: $"This finger print has already been captured as {GetFingerName(fp.FingerTypeCode!)}. Capture correct Finger ", okText: "OK");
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
                        var imagePathTask = _fingerPrintService.SaveImageAsync(fpBmp, $"{Registration.Id}_{finger}", "bmp");
                        var wsqPathTask = _fingerPrintService.SaveImageAsync(captureResult.WsqTemplate, $"{Registration.Id}_{finger}", "wsq");
                        var isoPathTask = _fingerPrintService.SaveImageAsync(captureResult.Iso2011Template, $"{Registration.Id}_{finger}", "fmr");

                        await Task.WhenAll(imagePathTask, wsqPathTask, isoPathTask);

                        var imagePath = imagePathTask.Result;
                        var wsqPath = wsqPathTask.Result;
                        var isoPath = isoPathTask.Result;

                        model.ImagePath = imagePath;
                        model.WsqPath = wsqPath;
                        model.IsoPath = isoPath;

                        UpdateFingers(captureResult, model.ImagePath, model.WsqPath, model.IsoPath);
                    }
                    else
                    {
                        UserDialogs.Instance.HideLoading();
                        await UserDialogs.Instance.AlertAsync(title: "Missing Finger", message: $"There was an issue  getting the {GetFingerName(finger)} finger, Please try again. {captureResult.Message}", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        IsBusy = false;
                        return null;
                    }
                }
                else
                {
                    await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                    UserDialogs.Instance.HideLoading();
                    IsBusy = false;
                    return null;
                }
            }
            catch (Exception ex)
            {
                await UserDialogs.Instance.AlertAsync(title: "Fatal Error", message: ex.Message, okText: "OK");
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
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.bmp");
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.wsq");
                await _fingerPrintService.RemoveImageAsync($"{Registration.Id}_{finger}.fmr");

                var theFingerToRemove = MemberFingerPrints.FirstOrDefault(x => x.HouseholdMemberId is null && x.RespondentHouseholdId == Registration.Id && x.FingerTypeCode?.Contains(finger) == true);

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


                //AddMissingingerPrints on removal
                var fingertype = App.Database.SystemCodeDetailGetByCode("FingersTypes", theFingerToRemove.FingerTypeCode.ToString());
                MissingMemberFingerPrints.Add(new HouseholdMemberMissingFingerPrint
                {
                    RespondentHouseholdId = Registration.Id
                });
                OnPropertyChanged(nameof(MissingMemberFingerPrints));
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
        public ObservableRangeCollection<SystemCodeDetail> LoadeMissingFingerReasons
        {
            get { return _missingFingerReasons; }
            set => SetProperty(ref _missingFingerReasons, value);
        }

        public ObservableRangeCollection<HouseholdMemberMissingFingerPrint> MissingMemberFingerPrints
        {
            get { return _missingMemberFingerPrints; }
            set { SetProperty(ref _missingMemberFingerPrints, value); }
        }

        private bool allowIdentityPhotoCapture;

        public bool AllowIdentityPhotoCapture
        {
            get => allowIdentityPhotoCapture;
            set { SetProperty(ref allowIdentityPhotoCapture, value); }
        }
        private void ExecuteCountrySelectedCommand(MasterName country)
        {
            SelectedMasterPopup = country;
        }
        public MasterName SelectedMasterPopup
        {
            get => _selectedMasterPopup;
            set => SetProperty(ref _selectedMasterPopup, value);
        }


        //First Name
        public ICommand FirstNameSelectedCommand { get; }

        [RelayCommand]
        private async Task FirstNameShowPopup()
        {
            try
            {
                if (SelectedMasterFirstNamePopup != null)
                {
                    var popup = new ChooseFirstNamePopup(SelectedMasterFirstNamePopup)
                    {
                        FirstNameSelectedCommand = FirstNameSelectedCommand
                    };

                    var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                    if (result is MasterName chosenName)
                    {
                        SelectedMasterFirstNamePopup = chosenName;
                    }
                }
                else
                {
                    var mastername = App.Database.GetTableRows<MasterName>("MasterName", "Name", "None").FirstOrDefault();

                    SelectedMasterFirstNamePopup = mastername;

                    var popup = new ChooseFirstNamePopup(SelectedMasterFirstNamePopup)
                    {
                        FirstNameSelectedCommand = FirstNameSelectedCommand
                    };

                    var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                    if (result is MasterName chosenName)
                    {
                        SelectedMasterFirstNamePopup = chosenName;
                    }
                }
            }
            catch (Exception ex)
            {

                await App.Current.MainPage.DisplayAlert(
                title: "Error",
                message: $"Error closing popup: {ex.Message}",
                AppResources.OK);

                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteFirstNameSelectedCommand(MasterName firstname)
        {
            SelectedMasterFirstNamePopup = firstname;
        }

        private MasterName _selectedMasterFirstNamePopup;
        public MasterName SelectedMasterFirstNamePopup
        {
            get => _selectedMasterFirstNamePopup;
            set => SetProperty(ref _selectedMasterFirstNamePopup, value);
        }


        //Middle Name
        public ICommand MiddleNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MiddleNameShowPopup()
        {
            try
            {
                var popup = new ChooseMiddleNamePopup(SelectedMasterMiddleNamePopup)
                {
                    MiddleNameSelectedCommand = MiddleNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterMiddleNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: "Error",
               message: $"Error closing popup: {ex.Message}",
             AppResources.OK);
            }
        }

        private void ExecuteMiddleNameSelectedCommand(MasterName middlename)
        {
            SelectedMasterMiddleNamePopup = middlename;
        }

        private MasterName _selectedMasterMiddleNamePopup;
        public MasterName SelectedMasterMiddleNamePopup
        {
            get => _selectedMasterMiddleNamePopup;
            set => SetProperty(ref _selectedMasterMiddleNamePopup, value);
        }


        //Last Name
        public ICommand LastNameSelectedCommand { get; }

        [RelayCommand]
        private async Task LastNameShowPopup()
        {
            try
            {
                var popup = new ChooseLastNamePopup(SelectedMasterLastNamePopup)
                {
                    LastNameSelectedCommand = LastNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
             title: "Error",
             message: $"Error closing popup: {ex.Message}",
             AppResources.OK);
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteLastNameSelectedCommand(MasterName lastname)
        {
            SelectedMasterLastNamePopup = lastname;
        }

        private MasterName _selectedMasterLastNamePopup;
        public MasterName SelectedMasterLastNamePopup
        {
            get => _selectedMasterLastNamePopup;
            set => SetProperty(ref _selectedMasterLastNamePopup, value);
        }


        // Fourth Name
        public ICommand FourthNameSelectedCommand { get; }

        [RelayCommand]
        private async Task FourthNameShowPopup()
        {
            try
            {
                var popup = new ChooseFourthNamePopup(SelectedMasterFourthNamePopup)
                {
                    FourthNameSelectedCommand = FourthNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteFourthNameSelectedCommand(MasterName fourthname)
        {
            SelectedMasterFourthNamePopup = fourthname;
        }

        private MasterName _selectedMasterFourthNamePopup;
        public MasterName SelectedMasterFourthNamePopup
        {
            get => _selectedMasterFourthNamePopup;
            set => SetProperty(ref _selectedMasterFourthNamePopup, value);
        }


        public bool IsHouseholdRegistration { get; set; }

        public bool IsHouseholdUpdate { get; set; }

        public RegistrationMember Member { get; set; }

        public Registration Registration { get; set; }

        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }


        public ObservableRangeCollection<MasterName> LoadedSuggestedNames
        {
            get => suggestedNames;
            set => SetProperty(ref suggestedNames, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedApplicantRelationshipOptions
        {
            get => ApplicantRelationshipOptions;
            set => SetProperty(ref ApplicantRelationshipOptions, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantMemberOptions
        {
            get => IsApplicantMemberOptions;
            set => SetProperty(ref IsApplicantMemberOptions, value);
        }



        public ObservableRangeCollection<SystemCodeDetail> LoadedPhoneOwnership
        {
            get => PhoneNumberOwnership;
            set => SetProperty(ref PhoneNumberOwnership, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantHead
        {
            get => IsApplicantHead;
            set => SetProperty(ref IsApplicantHead, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedAlternativePhoneOwnershipOptions
        {
            get => PhoneOwnershipOptions;
            set => SetProperty(ref PhoneOwnershipOptions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityOptions
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedMainApplciantConsentReasons
        {
            get => MainApplicantConsentNoteReasons;
            set => SetProperty(ref MainApplicantConsentNoteReasons, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMainAplicantConseNote
        {
            get => MainApplicantConsentNote;
            set => SetProperty(ref MainApplicantConsentNote, value);
        }

        private SystemCodeDetail _selectedIdenityType;
        public SystemCodeDetail SelectedIdenityType
        {
            get => _selectedIdenityType;
            set
            {
                if (this._selectedIdenityType == value) return;
                this._selectedIdenityType = value;

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "National ID")
                {
                    AllowIdentityPhotoCapture = true;
                    IsNationalIdType = true;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsPassportNoType = false;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "Passport")
                {
                    IsPassportNoType = true;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "DL")
                {
                    IsDrivingLicenseType = true;
                    IsPassportNoType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "BirthCertificate")
                {
                    IsBirthCertificateType = true;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NONE")
                {
                    IsBirthCertificateType = false;
                    IsDrivingLicenseType = false;
                    IsPassportNoType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = false;
                }

                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<RegistrationMember> LoadedHouseholdMembers
        {
            get { return _househodlMember; }
            set { SetProperty(ref _househodlMember, value); }
        }


        public bool IsICCDocumentType
        {
            get => isICCDocumentType;
            set { SetProperty(ref isICCDocumentType, value); }
        }

        private bool isNationalIdType = false;
        public bool IsNationalIdType
        {
            get => isNationalIdType;
            set { SetProperty(ref isNationalIdType, value); }
        }


        private bool isMainApplicantReasonsOther = false;
        public bool IsMainApplicantReasonsOther
        {
            get => isMainApplicantReasonsOther;
            set { SetProperty(ref isMainApplicantReasonsOther, value); }
        }


        private bool isBirthCertificateType = false;
        public bool IsBirthCertificateType
        {
            get => isBirthCertificateType;
            set { SetProperty(ref isBirthCertificateType, value); }
        }

        private bool isPassportNoType = false;
        public bool IsPassportNoType
        {
            get => isPassportNoType;
            set { SetProperty(ref isPassportNoType, value); }
        }


        private bool isDrivingLicenseType = false;
        public bool IsDrivingLicenseType
        {
            get => isDrivingLicenseType;
            set { SetProperty(ref isDrivingLicenseType, value); }
        }

        public bool isOtherDocumentType;
        public bool IsOtherDocumentType
        {
            get => isOtherDocumentType;
            set { SetProperty(ref isOtherDocumentType, value); }
        }

        public bool HasIdentityType
        {
            get => hasIdentityType;
            set { SetProperty(ref hasIdentityType, value); }
        }

        private RegistrationPeriod _selectedRegistrationPeriod;
        public RegistrationPeriod SelectedRegistrationPeriod
        {
            get => _selectedRegistrationPeriod;
            set
            {
                if (this._selectedRegistrationPeriod == value) return;
                this._selectedRegistrationPeriod = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedIsApplicantHead;
        public SystemCodeDetail SelectedIsApplicantHead
        {
            get => _selectedIsApplicantHead;
            set
            {
                if (this._selectedIsApplicantHead == value) return;
                this._selectedIsApplicantHead = value;
                if (_selectedIsApplicantHead != null && _selectedIsApplicantHead.Code == "Yes")
                {
                    var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");
                    var head = LoadedHouseholdMembers.Where(x => x.RelationshipId == relationship.Id).ToList();
                    LoadedHouseholdMembers.ReplaceRange(head);

                    IsHouseholdHead = _selectedIsApplicantHead.Code == "Yes";
                }
                else
                {
                    var allmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId",Registration.Id.ToString()).ToList();
                    LoadedHouseholdMembers.ReplaceRange(allmembers);
                    IsHouseholdHead = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedLossOfChildUnder5Years;
        public SystemCodeDetail SelectedLossOfChildUnder5Years
        {
            get => _selectedLossOfChildUnder5Years;
            set
            {
                if (this._selectedLossOfChildUnder5Years == value) return;
                this._selectedLossOfChildUnder5Years = value;
                if (_selectedLossOfChildUnder5Years != null && _selectedLossOfChildUnder5Years.Code == "Yes")
                {
                    IsLostChildrenUnder5Years = _selectedLossOfChildUnder5Years.Code == "Yes";
                }
                else
                {
                    IsLostChildrenUnder5Years = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMainApplicantConsentNote;
        public SystemCodeDetail SelectedMainApplicantConsentNote
        {
            get => _selectedMainApplicantConsentNote;
            set
            {
                if (this._selectedMainApplicantConsentNote == value) return;
                this._selectedMainApplicantConsentNote = value;
                if (_selectedMainApplicantConsentNote != null && _selectedMainApplicantConsentNote.Code == "No")
                {
                    IsMainApplicantNotConsented = _selectedMainApplicantConsentNote.Code == "No";
                    IsConsentApplicantBiometric = false;
                }
                else
                {
                    IsConsentApplicantBiometric = true;
                    IsMainApplicantNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }


        private bool _isHouseholdHead;
        public bool IsHouseholdHead
        {
            get => _isHouseholdHead;
            set => SetProperty(ref _isHouseholdHead, value);
        }



        private bool _isMainApplicantNotConsented;
        public bool IsMainApplicantNotConsented
        {
            get => _isMainApplicantNotConsented;
            set => SetProperty(ref _isMainApplicantNotConsented, value);
        }

        private bool _isConsentApplicantBiometric;
        public bool IsConsentApplicantBiometric
        {
            get => _isConsentApplicantBiometric;
            set => SetProperty(ref _isConsentApplicantBiometric, value);
        }

        private State _selectedEnumeratorState;
        public State SelectedEnumeratorState
        {
            get => _selectedEnumeratorState;
            set
            {
                if (this._selectedEnumeratorState == value) return;
                this._selectedEnumeratorState = value;
                this.OnPropertyChanged();
            }
        }
        private Regions _selectedEnumeratorRegion;
        public Regions SelectedEnumeratorRegion
        {
            get => _selectedEnumeratorRegion;
            set
            {
                if (this._selectedEnumeratorRegion == value) return;
                this._selectedEnumeratorRegion = value;
                this.OnPropertyChanged();
            }
        }


        private District _selectedDistrict;
        public District SelectedDistrict
        {
            get => _selectedDistrict;
            set
            {
                if (this._selectedDistrict == value) return;
                this._selectedDistrict = value;
                this.OnPropertyChanged();
            }
        }
        private Community _selectedCommunity;
        public Community SelectedCommunity
        {
            get => _selectedCommunity;
            set
            {
                if (this._selectedCommunity == value) return;
                this._selectedCommunity = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedApplicantmember;

        public SystemCodeDetail SelectedApplicantmember
        {
            get => _selectedApplicantmember;
            set
            {
                if (this._selectedApplicantmember == value) return;
                this._selectedApplicantmember = value;
                if (_selectedApplicantmember != null && _selectedApplicantmember.Code == "No")
                {
                    IsNotHouseholdMember = true;
                    IsHouseholdMember = false;
                }
                else
                {
                    IsConsentApplicantBiometric = false;
                    IsNotHouseholdMember = false;
                    IsHouseholdMember = true;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMainApplicantReasons;
        public SystemCodeDetail SelectedMainApplicantReasons
        {
            get => _selectedMainApplicantReasons;
            set
            {
                if (this._selectedMainApplicantReasons == value) return;
                this._selectedMainApplicantReasons = value;
                if (_selectedMainApplicantReasons != null && _selectedMainApplicantReasons.Code == "Others")
                {

                    IsMainApplicantReasonsOther = true;
                }
                else
                {
                    IsMainApplicantReasonsOther = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedAlternativePhoneOption;
        public SystemCodeDetail SelectedAlternativePhoneOption
        {
            get => _selectedAlternativePhoneOption;
            set
            {
                if (this._selectedAlternativePhoneOption == value) return;
                this._selectedAlternativePhoneOption = value;

                if (_selectedAlternativePhoneOption != null && _selectedAlternativePhoneOption.Description == "Yes")
                {
                    HasAlternatePhone = true;
                }
                else
                {

                    HasAlternatePhone = false;
                }
                this.OnPropertyChanged();
            }
        }


        public bool hasAlternatePhone;
        public bool HasAlternatePhone
        {
            get => hasAlternatePhone;
            set { SetProperty(ref hasAlternatePhone, value); }
        }

        private SystemCodeDetail _selectedPhoneOwnership;
        public SystemCodeDetail SelectedPhoneOwnership
        {
            get => _selectedPhoneOwnership;
            set
            {
                if (this._selectedPhoneOwnership == value) return;
                this._selectedPhoneOwnership = value;
                if (_selectedPhoneOwnership != null && _selectedPhoneOwnership.Code != "OutsidePersonOwned")
                {
                    IsOwnershipApplicantOrMember = true;
                }
                else
                {
                    IsOwnershipApplicantOrMember = false;
                }
                this.OnPropertyChanged();
            }

        }

        public bool isOwnershipApplicantOrMember;
        public bool IsOwnershipApplicantOrMember
        {
            get => isOwnershipApplicantOrMember;
            set { SetProperty(ref isOwnershipApplicantOrMember, value); }
        }


        public bool isNotHouseholdMember;
        public bool IsNotHouseholdMember
        {
            get => isNotHouseholdMember;
            set { SetProperty(ref isNotHouseholdMember, value); }
        }

        public bool isHouseholdMember;
        public bool IsHouseholdMember
        {
            get => isHouseholdMember;
            set { SetProperty(ref isHouseholdMember, value); }
        }


        private SystemCodeDetail _selectedOtherPhoneOwnership;
        public SystemCodeDetail SelectedOtherPhoneOwnership
        {
            get => _selectedOtherPhoneOwnership;
            set
            {
                if (this._selectedOtherPhoneOwnership == value) return;
                this._selectedOtherPhoneOwnership = value;
                this.OnPropertyChanged();
            }
        }
        private RegistrationCentres _selectedRegistrationCentre;
        public RegistrationCentres SelectedRegistrationCentre
        {
            get => _selectedRegistrationCentre;
            set
            {
                if (this._selectedRegistrationCentre == value) return;
                this._selectedRegistrationCentre = value;
                this.OnPropertyChanged();
            }
        }

        public bool IsUnderVerificationVisit { get; set; }

        private int registrationId { get; set; }

        public int RegistrationId
        {
            get { return registrationId; }
            set { registrationId = value; }
        }
        public bool IsEdit { get; set; }

        public bool IsHouseholdVerificationVisit { get; set; }

        public ICommand CaptureICCPhotoCommand { get; }

        public ICommand CaptureHouseholdStructurePhotoCommand { get; }
        private async void DoCaptureICCPhoto()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();

                IdentificationImagePath = await LoadPhotoAsync(photo);

                Console.WriteLine($"CapturePhotoAsync COMPLETED: {IdentificationImagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }


        private async void DoCaptureHouseholdStructurePhoto()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();

                HouseholdstructureImagePath = await LoadPhotoAsync(photo);

                Console.WriteLine($"CapturePhotoAsync COMPLETED: {HouseholdstructureImagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }




        private bool _iccHasPhoto;
        public bool ICCHasPhoto
        {
            get => _iccHasPhoto;
            set => SetProperty(ref _iccHasPhoto, value);
        }

        private string identificationImagePath;

        public string IdentificationImagePath
        {
            get => identificationImagePath;

            set
            {
                SetProperty(ref identificationImagePath, value);
                ICCHasPhoto = identificationImagePath != null;
            }
        }

        private string householdstructureImagePath;

        public string HouseholdstructureImagePath
        {
            get => householdstructureImagePath;

            set
            {
                SetProperty(ref householdstructureImagePath, value);
                HasHouseholdPhoto = householdstructureImagePath != null;
            }
        }

        private bool _hashouseholdPhoto;
        public bool HasHouseholdPhoto
        {
            get => _hashouseholdPhoto;
            set => SetProperty(ref _hashouseholdPhoto, value);
        }



        public bool isCommunityResident;
        public bool IsCommunityResident
        {
            get => isCommunityResident;
            set { SetProperty(ref isCommunityResident, value); }
        }

        public bool isLostChildrenUnder5Years;
        public bool IsLostChildrenUnder5Years
        {
            get => isLostChildrenUnder5Years;
            set { SetProperty(ref isLostChildrenUnder5Years, value); }
        }

        public bool hidebomtericquestions;
        public bool Hidebomtericquestions
        {
            get => hidebomtericquestions;
            set { SetProperty(ref hidebomtericquestions, value); }
        }


        public bool isWomanDiedDuringBirth;
        public bool IsWomanDiedDuringBirth
        {
            get => isWomanDiedDuringBirth;
            set { SetProperty(ref isWomanDiedDuringBirth, value); }
        }

        public bool isApplicantRelationshipOther;
        public bool IsApplicantRelationshipOther
        {
            get => isApplicantRelationshipOther;
            set { SetProperty(ref isApplicantRelationshipOther, value); }
        }

        private SystemCodeDetail _selectedResidesInCommunity;
        public SystemCodeDetail SelectedResidesInCommunity
        {
            get => _selectedResidesInCommunity;
            set
            {
                if (this._selectedResidesInCommunity == value) return;
                this._selectedResidesInCommunity = value;


                if (_selectedResidesInCommunity != null && _selectedResidesInCommunity.Description == "Yes")
                {

                    IsCommunityResident = true;
                }
                else
                {
                    IsCommunityResident = false;
                }

                this.OnPropertyChanged();
            }
        }





        private SystemCodeDetail _selectedLossWomenDuringBirth;
        public SystemCodeDetail SelectedLossWomenDuringBirth
        {
            get => _selectedLossWomenDuringBirth;
            set
            {
                if (this._selectedLossWomenDuringBirth == value) return;
                this._selectedLossWomenDuringBirth = value;
                if (_selectedLossWomenDuringBirth != null && _selectedLossWomenDuringBirth.Description == "Yes")
                {

                    IsWomanDiedDuringBirth = true;
                }
                else
                {
                    IsWomanDiedDuringBirth = false;
                }

                this.OnPropertyChanged();
            }
        }


        public bool HouseholdDataSaved { get; set; }

        private SystemCodeDetail _selectedResidentialPeriod;

        public SystemCodeDetail SelectedResidentialPeriod
        {
            get => _selectedResidentialPeriod;
            set
            {
                if (this._selectedResidentialPeriod == value) return;
                this._selectedResidentialPeriod = value;
                this.OnPropertyChanged();
            }
        }




        private SystemCodeDetail _selectedApplicantRelationship;

        public SystemCodeDetail SelectedApplicantRelationship
        {
            get => _selectedApplicantRelationship;
            set
            {
                if (this._selectedApplicantRelationship == value) return;
                this._selectedApplicantRelationship = value;
                if (_selectedApplicantRelationship != null && _selectedApplicantRelationship.Code == "Other")
                {
                    IsApplicantRelationshipOther = true;
                }
                else
                {
                    IsApplicantRelationshipOther = false;
                }
                this.OnPropertyChanged();
            }
        }



        private RegistrationMember _selectedHouseholdMember;

        public RegistrationMember SelectedHouseholdMember
        {
            get => _selectedHouseholdMember;
            set
            {
                if (this._selectedHouseholdMember == value) return;
                this._selectedHouseholdMember = value;
                Registration.PhoneNumber = _selectedHouseholdMember.PhoneNumber;
                this.OnPropertyChanged();
            }
        }

        [RelayCommand]
        private async Task SaveHouseHoldApplicant()
        {
            try
            {
                IsBusy = true;

                Message = AppResources.Validating;

                var reg = this.Registration;

                reg.ActivateHouseholdFingerprints = true;

                var errorMessage = "";

                var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");
                if (SelectedApplicantmember != null && SelectedApplicantmember.Code == "No")
                {
                    reg.ApplicantId = null;

                    if (SelectedMasterFirstNamePopup != null && SelectedMasterFirstNamePopup.Name != "None")
                    {
                        if (SelectedMasterMiddleNamePopup != null && SelectedMasterFirstNamePopup.Name == SelectedMasterMiddleNamePopup.Name)
                        {
                            errorMessage += "First Name should not match with Middle Name \n";
                        }

                        reg.FirstName = SelectedMasterFirstNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += "First Name is null or None. Please fill in the First Name? \n";
                    }

                    if (SelectedMasterMiddleNamePopup != null && SelectedMasterMiddleNamePopup.Name != "None")
                    {
                        if (SelectedMasterLastNamePopup != null && SelectedMasterMiddleNamePopup.Name == SelectedMasterLastNamePopup.Name)
                        {
                            errorMessage += "Second Name should not match with Third Name \n";
                        }

                        reg.MiddleName = SelectedMasterMiddleNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += "Second Name is null or None. Please fill in the Third Name? \n";
                    }

                    if (SelectedMasterLastNamePopup != null && SelectedMasterLastNamePopup.Name != "None")
                    {
                        if (SelectedMasterFourthNamePopup != null && SelectedMasterLastNamePopup.Name == SelectedMasterFourthNamePopup.Name)
                        {
                            errorMessage += "Third Name should not match with Fourth Name \n";
                        }

                        reg.LastName = SelectedMasterLastNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += "Third Name is null or None. Please fill in the Third Name? \n";
                    }

                    if (SelectedMasterFourthNamePopup != null && SelectedMasterFourthNamePopup.Name != "None")
                    {
                        reg.OtherNames = SelectedMasterFourthNamePopup.Name;
                    }
                    else
                    {
                        errorMessage += "Fourth Name is null or None. Please fill in the Fourth Name? \n";
                    }


                    if (SelectedMainApplicantConsentNote != null)
                    {
                        reg.RespondentFingerPrintConsentId = SelectedMainApplicantConsentNote.Id;

                        if (SelectedMainApplicantConsentNote.Code == "No")
                        {
                            if (SelectedMainApplicantReasons != null)
                            {
                                reg.RespondentConsentReasonId = SelectedMainApplicantReasons.Id;
                            }
                        }
                        else
                        {
                            reg.RespondentConsentReasonId = null;
                        }
                    }
                    else
                    {
                        errorMessage += errorMessage += AppResources.MainApplicantConsentNote + " \n ";
                    }


                    if (SelectedIdenityType != null)
                    {
                        reg.IdentityTypeId = SelectedIdenityType.Id;
                    }
                    else
                    {
                        errorMessage += "Please select the Identity Type ? \n";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "National ID")
                    {
                        if (string.IsNullOrEmpty(reg.IdentityNumber) && reg.IdentityNumber.Length < 14)
                        {
                            errorMessage += AppResources.IdenitityNumber + "\n " + AppResources.ApplicantIdentityNumber;
                        }
                    }

                    if (SelectedIdenityType != null)
                    {
                        reg.IdentityTypeId = SelectedIdenityType.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.IdentityType + "\n " ;
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "Passport")
                    {
                        reg.IdentityNumber = reg.PassportNo;
                        if (!string.IsNullOrEmpty(reg.PassportNo) && reg.PassportNo.Length < 8)
                        {
                            errorMessage += AppResources.PassportNumber + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "DL")
                    {
                        reg.IdentityNumber = reg.DriverLicenceNo;
                        if (!string.IsNullOrEmpty(reg.DriverLicenceNo) && reg.DriverLicenceNo.Length < 8)
                        {
                            errorMessage += AppResources.DriversLicense + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "BirthCertificate")
                    {
                        reg.IdentityNumber = reg.BirthCertificateNo;

                        if (!string.IsNullOrEmpty(reg.BirthCertificateNo) && reg.BirthCertificateNo.Length < 8)
                        {
                            errorMessage += AppResources.BirthCertificateNumber + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "National ID"
                        && !string.IsNullOrEmpty(reg.IdentityNumber) && reg.IdentityNumber.Length < 14)
                    {
                        errorMessage += "National Id Number must be 14 characters \n";
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "PassportNo")
                    {
                        if (!string.IsNullOrEmpty(reg.PassportNo) && reg.PassportNo.Length < 8)
                        {
                            errorMessage += "Passport Number must be 8 characters \n";
                        }
                        if (!string.IsNullOrEmpty(reg.PassportNo) && !char.IsLetter(reg.PassportNo[0]))
                        {
                            errorMessage += "Passport Number must start with an alphabet\n";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "DL")
                    {
                        if (string.IsNullOrEmpty(reg.DriverLicenceNo))
                        {
                            errorMessage += AppResources.DriversLicense + "\n ";
                        }
                    }

                    if (SelectedIdenityType != null && SelectedIdenityType.Code == "BirthCertificate")
                    {
                        if (string.IsNullOrEmpty(reg.BirthCertificateNo))
                        {
                            errorMessage += AppResources.BirthCertificateNumber + "\n ";
                        }
                    }

                    if (!string.IsNullOrEmpty(reg.IdentityNumber) && string.IsNullOrEmpty(identificationImagePath))
                    {
                        errorMessage += "Please Capture/Take Identity Photo " + "\n "; ;
                    }
                }

                if (SelectedApplicantmember != null && SelectedApplicantmember.Code == "Yes")
                {
                    if (SelectedHouseholdMember != null)
                    {
                        reg.ApplicantId = SelectedHouseholdMember.Id;
                        reg.FirstName = SelectedHouseholdMember.FirstName;
                        reg.MiddleName = SelectedHouseholdMember.MiddleName;
                        reg.LastName = SelectedHouseholdMember.LastName;
                        reg.OtherNames = SelectedHouseholdMember.OtherNames;
                        reg.IdentityTypeId = SelectedHouseholdMember.IdentityTypeId;
                        reg.IdentityNumber = SelectedHouseholdMember.IdentityNumber;
                        reg.PhoneOwnershipId = SelectedPhoneOwnership.Id;
                        reg.PhoneNumber = SelectedHouseholdMember.PhoneNumber;
                        reg.RespondentConsentReasonId = SelectedHouseholdMember.MemberFingerprintConsentId;
                        reg.RespondentConsentReasonId = SelectedHouseholdMember.MemberConsentReasonId;
                        reg.RespondentConsentReasonsOther = SelectedHouseholdMember.MemberConsentOther;

                    }
                    else
                    {                         
                        errorMessage += "Please select the Household Member who is the Respondent" + "\n"; 
                    }
                }
                else
                {

                    var applicantfingerprints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "RespondentHouseholdId", reg.Id.ToString()).Where(x => x.HouseholdMemberId == null).FirstOrDefault();
                    if (MemberFingerPrints.Count < 1 && SelectedMainApplicantConsentNote != null && SelectedMainApplicantConsentNote.Code == "Yes")
                    {
                        errorMessage += "Missing Respondent FingerPrint. The Respondent FingerPrints is Required " + "\n";
                    }
                    else
                    {

                        if (SelectedMainApplicantConsentNote != null && SelectedMainApplicantConsentNote.Code == "Yes")
                        {
                            if (MissingMemberFingerPrints.Any())
                            {
                                //remove all the  MissingMemberFingerPrints of the applicant before updating
                                var existingMissingFingerprints = App.Database.GetTableRows<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint").Where(x => x.RespondentHouseholdId == reg.Id && x.HouseholdMemberId is null).ToList();
                                foreach (var existingMissingFingerPrint in existingMissingFingerprints)
                                {
                                    await App.Database.DeleteAsync(existingMissingFingerPrint);
                                }

                                foreach (var membermissingFingerPrint in MissingMemberFingerPrints)
                                {
                                    membermissingFingerPrint.ReasonId = membermissingFingerPrint.SelectedFingerMissingReason.Id;
                                    membermissingFingerPrint.RespondentHouseholdId = reg.Id;
                                    await App.Database.CreateAsync(membermissingFingerPrint);
                                }
                            }

                            if (MemberFingerPrints.Any())
                            {

                                //remove all the  applciantfingerPrints of the applicant before updating
                                var applciantfingerPrints = App.Database.GetTableRows<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint").Where(x => x.RespondentHouseholdId == reg.Id && x.HouseholdMemberId is null).ToList();
                                foreach (var finger in applciantfingerPrints)
                                {
                                    await App.Database.DeleteAsync(finger);
                                }

                                foreach (var appfinger in MemberFingerPrints)
                                {

                                    appfinger.RespondentHouseholdId = reg.Id;
                                    await App.Database.CreateAsync(appfinger);
                                }
                            }

                        }
                    }
                }

                if (SelectedApplicantmember != null)
                {
                    reg.IsApplicantHHMemberId = SelectedApplicantmember.Id;
                    if (SelectedApplicantmember.Code == "Yes")
                    {
                            if (SelectedIsApplicantHead != null)
                            {
                                reg.IsApplicantHeadId = SelectedIsApplicantHead.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.IsApplicantHead + "\n";
                            }

                    }
                    else
                    {

                        var householdmembers = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", reg.Id.ToString()).ToList();
                        if (householdmembers != null && householdmembers.Any())
                        {
                            var eligiblemembers = householdmembers.Where(x => x.AgeInYears >= 15).ToList();
                            var allDisabilities = App.Database.GetTableRows<RegistrationMemberDisability>("RegistrationMemberDisability").ToList();

                            bool allDisabled = eligiblemembers.All(member =>  allDisabilities.Any(d => d.MemberId == member.Id) );

                            if (eligiblemembers != null && eligiblemembers.Any() || !allDisabled)
                            {
                                errorMessage += "The Household has Eligible Members who qualify to be Household Respondent's.One of the  Household members should be a Respondent" +
                                    ".Respondent cannot be a member of the Household only if all Member are below 15 years of age or all members above 15 years of age are disabled" + "\n";
                            }

                            if (SelectedApplicantRelationship != null)
                            {
                                reg.ApplicantRelationshipId = SelectedApplicantRelationship.Id;
                            }
                            else
                            {
                                errorMessage += AppResources.ApplicantRelationship + "\n";
                            }

                        }
                        else
                        {
                            errorMessage += "Please fill in all the Household Members First before registering respondent information " + "\n";
                        }
                      
                    }
                }

                if (SelectedPhoneOwnership != null)
                {
                    reg.PhoneOwnershipId = SelectedPhoneOwnership.Id;
                }
                else
                {
                    errorMessage += "Who owns the main Phone Number? \n";
                }

                if (SelectedOtherPhoneOwnership != null)
                {
                    reg.AlternatePhoneOwnershipId = SelectedOtherPhoneOwnership.Id;
                }


                if (SelectedAlternativePhoneOption != null)
                {
                    reg.HasAlternatePhoneId = SelectedAlternativePhoneOption.Id;
                    if (SelectedAlternativePhoneOption.Code == "No")
                    {
                        reg.AlternativePhoneNumber = string.Empty;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(reg.AlternativePhoneNumber))
                        {
                            if (reg.PhoneNumber == reg.AlternativePhoneNumber)
                            {
                                errorMessage += AppResources.MainPhoneNumberSameAsAlternate + " \n ";
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.AlternatePhoneNumber + " \n ";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.AlternatePhoneNumber + " \n ";
                }


                if (string.IsNullOrEmpty(reg.FirstName))
                {
                    errorMessage += AppResources.FirstName + "\n";
                }
                if (string.IsNullOrEmpty(reg.MiddleName))
                {
                    errorMessage += AppResources.MiddleName + "\n";
                }
                if (string.IsNullOrEmpty(reg.LastName))
                {
                    errorMessage += AppResources.LastName + "\n";
                }

                if (!string.IsNullOrEmpty(reg.PhoneNumber))
                {
                    var phone = $"252{reg.PhoneNumber}";
                    reg.PhoneNumber = phone;
                }

                if (!string.IsNullOrEmpty(reg.AlternativePhoneNumber))
                {
                    var otherPhone = $"252{reg.AlternativePhoneNumber}";
                    reg.OtherPhoneNumber = otherPhone;
                }


                var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "Username", Settings.UserName.ToString());
                
                errorMessage += DeDUplicationMatrix(reg);

                if (reg != null && errorMessage == "")
                {
                    reg.IsActive = true;
                    reg.HouseholdApplicantProvided = true;
                    reg.SurveyConsentedId = 0;
                    reg.EnumeratorId = logggedInEnumerator.Id;

                    if (IsHouseholdRegistration)
                    {
                        reg.TypeId = 1;
                    }
                  

                    try
                    {
                        if (Registration != null && Registration.Id < 1)
                        {
                            reg.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();

                            reg.HouseholdApplicantProvided = true;

                            //Save the Household Data
                            await App.Database.CreateAsync(reg);

                            HouseholdDataSaved = true;

                            //Get Savedhousehold
                            var SingleHouseholds = App.Database.GetTableRows("Registration", "UniqueId", reg.UniqueId.ToString());
                            if (SingleHouseholds.Count > 0)
                            {
                                Registration = App.Database.GetTableRow<Registration>("Registration", "UniqueId", reg.UniqueId.ToString());

                                IsBusy = false;
                                var toast = Toast.Make(AppResources.HouseholdAdded, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                                await toast.Show();

                                await Shell.Current.GoToAsync($"./{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={Registration.Id}", true);

                            }
                            else
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert(title: AppResources.Sorry, message: AppResources.HouseholdNotAddedd,
                                 AppResources.OK);
                            }

                        }
                        else
                        {
                            IsBusy = false;
                            reg.HouseholdApplicantProvided = true;
                            await App.Database.UpdateAsync<Registration>(reg);

                            //Get Savedhousehold
                            var SingleHouseholds = App.Database.GetTableRow<Registration>("Registration", "UniqueId", reg.UniqueId.ToString());
                            if (SingleHouseholds != null)
                            {
                                Registration = App.Database.GetTableRow<Registration>("Registration", "UniqueId", reg.UniqueId.ToString());
                              
                                IsBusy = false;

                                var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                                await toast.Show();
                                await Shell.Current.GoToAsync($"./{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={Registration.Id}");

                            }
                            else
                            {
                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert(
                                 title: AppResources.Sorry,
                                 message: AppResources.HouseholdNotAddedd,
                                 AppResources.OK
                             );

                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        IsBusy = false;
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.Sorry,
                        message: AppResources.HouseholdNotAddedd + " " + ex.Message,
                        AppResources.OK);
                    }
                }
                else
                {
                    if (errorMessage.Length > 0)
                    {
                        ValidateMessage = $"{errorMessage}";
                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: ValidateMessage,
                         AppResources.OK);
                        IsBusy = false;
                    }
                }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.CheckDataTry,
                message: ex.Message,
                AppResources.OK);
            }
            finally
            {
                Message = string.Empty;
                IsBusy = false;
            }
            return;
        }
        public string DeDUplicationMatrix(Registration household)
        {
            string errorMessage = "";
            var households = App.Database.GetTableRows<Registration>("Registration").ToList();
            if (households != null)
            {
                foreach (var item in households)
                {
                    if (!IsEdit)
                    {

                        if (!string.IsNullOrWhiteSpace(household.ApplicantFullName) && household.ApplicantFullName == item.ApplicantFullName)
                        {
                            errorMessage += AppResources.FirstName + "\n" + AppResources.MiddleName + "\n" + AppResources.LastName + "\n" + AppResources.OtherNames + "\n" + "The Applicant Full Name Provided matches with another Household Applicant Full Names\n";
                        }
                        if (!string.IsNullOrWhiteSpace(household.ApplicantFullName) && hasSpecialChar(item.ApplicantFullName))
                        {
                            errorMessage += AppResources.FirstName + "\n" + AppResources.MiddleName + "\n" + AppResources.LastName + "\n" + AppResources.OtherNames + "\n" + "The Applicant Full Name  has special characters. Kindly provide the correct Applicant Full Names\n";
                        }

                        if (!string.IsNullOrWhiteSpace(household.IdentityNumber) && household.IdentityNumber == item.IdentityNumber)
                        {
                            errorMessage += AppResources.IdenitityNumber + "\n" + "The Applicant  National Id Number Provided matches with another Household Applicant National Id Number\n";
                        }
                        if (!string.IsNullOrWhiteSpace(household.PhoneNumber) && household.PhoneNumber == item.PhoneNumber || household.PhoneNumber == item.AlternativePhoneNumber)
                        {
                            errorMessage += AppResources.TelephoneNumber + "\n" + "The Applicant Phone Number Provided matches with another Household Applicant Phone Number\n";
                        }
                        if (!string.IsNullOrWhiteSpace(household.OtherPhoneNumber) && (household.OtherPhoneNumber == item.OtherPhoneNumber || household.OtherPhoneNumber == item.PhoneNumber))
                        {
                            errorMessage += AppResources.OtherPhoneNumber + "\n" + "The Applicant Phone Number Provided matches with another Household Applicant Phone Number\n";
                        }
                        if (!string.IsNullOrWhiteSpace(household.AlternativePhoneNumber) && (household.AlternativePhoneNumber == item.AlternativePhoneNumber || household.AlternativePhoneNumber == item.PhoneNumber))
                        {
                            errorMessage += AppResources.AlternatePhoneNumber + "\n" + "The Applicant Alternate Phone Number Provided matches with another Household Applicant Phone Number\n";
                        }
                    }
                }
            }
            return errorMessage;
        }

        public static bool hasSpecialChar(string input)
        {
            string specialChar = @"\|!#$%&/()=?»«@£§€{}.-;'<>_,";
            foreach (var item in specialChar)
            {
                if (input.Contains(item)) return true;
            }

            return false;
        }

        public Task Initialization { get; }


        [RelayCommand]
        private async Task HouseholdQRCode()
        {
            try
            {
                await Shell.Current.GoToAsync($"/{nameof(HouseholdQRCodePage)}?{nameof(HouseholdQRCodePage.RegistrationId)}={Registration.Id}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                return;
            }
        }
    }
}
