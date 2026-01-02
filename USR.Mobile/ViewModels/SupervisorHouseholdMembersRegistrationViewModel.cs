using Acr.UserDialogs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Java.Time.Chrono;
using MvvmHelpers;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public partial class SupervisorHouseholdMembersRegistrationViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<Programme> Programmes = new();

        public ObservableRangeCollection<RegistrationPeriod> RegistrationPeriods = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();

        public ObservableRangeCollection<SystemCodeDetail> Relationships = new();

        public ObservableRangeCollection<SystemCodeDetail> MaritalStatus = new();

        public ObservableRangeCollection<SystemCodeDetail> Gender = new();

        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();

        public ObservableRangeCollection<SystemCodeDetail> MotherResident = new();

        public ObservableRangeCollection<SystemCodeDetail> FatherResident = new();

        public ObservableRangeCollection<SystemCodeDetail> AttendedHighestAcademicLevel = new();

        public ObservableRangeCollection<SystemCodeDetail> MemberWorkSectors = new();

        public ObservableRangeCollection<SystemCodeDetail> MemberCanRead = new();

        public ObservableRangeCollection<SystemCodeDetail> MemberCanWrite = new();

        public ObservableRangeCollection<SystemCodeDetail> CurrentSchoolLevel = new();

        public ObservableRangeCollection<SystemCodeDetail> Sector = new();

        public ObservableRangeCollection<SystemCodeDetail> EmploymentActivities = new();
        public ObservableRangeCollection<RegistrationMember> HouseholdMembers { get; } = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanSchoolsAnswers = new();

        public ObservableRangeCollection<SystemCodeDetail> ResidenceOptions = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> DisabilityTypes = new();

        public ObservableRangeCollection<SystemCodeDetail> ConsentReasons = new();

        private ObservableRangeCollection<HouseholdMemberMissingFingerPrint> _missingMemberFingerPrints = new();

        private ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _missingFingerReasons = new();

        private ObservableRangeCollection<HouseholdMemberFingerPrint> _memberFingerPrint = [];

        public ObservableRangeCollection<SystemCodeDetail> AgriculturalActivities = new();

        public ObservableRangeCollection<SystemCodeDetail> OwnHouseholdActivitiesAnswers = new();

        private SystemCodeDetail _selectedIdenityType;

        private bool isMotherResident;

        private bool isFatherResident;

        private bool isAttendingSchool;

        private bool isEverAttendedSchool;

        private bool highestEducationalLevel;

        private bool hasSufferedMulnutrition;

        private bool islactatingWoman;

        private bool isFemale;

        private bool hasworked30Days;

        private bool notworked30Days;

        private bool hasworked12Months;

        private bool lookingforJob;

        public DateTime fiveYearsAgo;

        public DateTime threeYearsAgo;

        public DateTime seventyYearsAgo;

        public DateTime seventeenYearsAgo;
        private bool isNotOver5;
        private bool isNotOver12;
        private bool hasOtherRelationship;
        private bool is10AndOver;
        public DateTime OneYearsAgo;
        private bool isOver5;
        private bool isOver12;
        private bool isOver16;
        public DateTime hundredThirtyYearsAgo;
        public DateTime twelveYearsAgo;
        public DateTime tenYearsAgo;
        private DateTime dateOfBirth;
        private bool isExactAge;

        public SupervisorHouseholdMembersRegistrationViewModel(int hhId, string memberId)
        {
            var today = DateTime.Now;

            threeYearsAgo = new DateTime(today.Year - 3, today.Month, today.Day);

            fiveYearsAgo = new DateTime(today.Year - 5, today.Month, today.Day);

            seventyYearsAgo = new DateTime(today.Year - 70, today.Month, today.Day);

            seventeenYearsAgo = new DateTime(today.Year - 17, today.Month, today.Day);


            if (hhId > 0)
            {
                Registration = App.Database.GetTableRow<Registration>("Registration", "Id", hhId.ToString());
            }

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


        public async Task InitializeAsync(string memberId)
        {
            IsBusy = true;

            if (!string.IsNullOrEmpty(memberId))
            {
                Member = await App.Database.GetTableRowAsync<RegistrationMember>("RegistrationMember", "MemberUniqueId", memberId);

                if (Member != null && Member.DateOfBirth != null)
                {
                    DateOfBirth = Convert.ToDateTime(Member.DateOfBirth);
                }

                IsEdit = true;

                //Member disabilities
                var memberdisabilities = await App.Database.GetTableRowsAsync<RegistrationMemberDisability>("RegistrationMemberDisability", "MemberId", Member.Id.ToString());
                var alldisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                var disabilitiessetups = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                if (memberdisabilities != null && memberdisabilities.Any())
                {
                    foreach (var item in disabilitiessetups)
                    {
                        item.Description = Translate(item.Code);
                        var disability = memberdisabilities.Where(s => s.DisabilityTypeId == item.Id).FirstOrDefault();
                        if (disability != null)
                        {
                            alldisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });

                        }
                        else
                        {
                            alldisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });

                        }
                    }
                    LoadedTypesOfDisability.AddRange(alldisabilitieslist);
                }
                else
                {
                    var allmemberdisabilitieslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                    var disabilitiessetup = await App.Database.SystemCodeDetailsGetByCodeAsync("DisabilityTypes");
                    foreach (var item in disabilitiessetup)
                    {
                        item.Description = Translate(item.Code);
                        allmemberdisabilitieslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }

                    LoadedTypesOfDisability.AddRange(allmemberdisabilitieslist);
                }

                //Missing FingerPrint Reasons
                var missingfingerprintreasons = await App.Database.GetTableRowsAsync<HouseholdMemberMissingFingerPrint>("HouseholdMemberMissingFingerPrint", "HouseholdMemberId", Member.Id.ToString());
                var allreasonslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                var consentreasonsetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                if (missingfingerprintreasons != null && missingfingerprintreasons.Count > 0)
                {
                    foreach (var item in consentreasonsetup)
                    {
                        item.Description = Translate(item.Code);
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

                    LoadedMissingFingerReasons.AddRange(allreasonslist);
                }
                else
                {
                    var consentreasonssetup = await App.Database.SystemCodeDetailsGetByCodeAsync("MissingFingerReasons");
                    foreach (var item in consentreasonssetup)
                    {
                        item.Description = Translate(item.Code);
                        LoadedMissingFingerReasons.Add(new SelectableItemWrapper<SystemCodeDetail>
                        {
                            Item = item,
                            IsSelected = false
                        });
                    }
                }
            }


            //LoadBooleanOptions
            var bololeanAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in bololeanAnswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanOptions.Add((SystemCodeDetail)item);
            }

            var residentOptions = await App.Database.SystemCodeDetailsGetByCodeAsync("PR");
            foreach (var item in residentOptions)
            {
                item.Description = Translate(item.Code);
                LoadedParentResidenceOptions.Add((SystemCodeDetail)item);
            }


            //LoadRelationship
            var relationship = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
            foreach (var item in relationship)
            {
                item.Description = Translate(item.Code);
                LoadedRelationship.Add((SystemCodeDetail)item);
            }

            //LoadGender
            var memberGender = await App.Database.SystemCodeDetailsGetByCodeAsync("Sex");
            foreach (var item in memberGender)
            {
                item.Description = Translate(item.Code);
                LoadedGender.Add((SystemCodeDetail)item);
            }

            //LoadRMaritalStatus
            var maritalStatus = await App.Database.SystemCodeDetailsGetByCodeAsync("Mas");
            foreach (var item in maritalStatus)
            {
                item.Description = Translate(item.Code);
                LoadedMaritalStatus.Add((SystemCodeDetail)item);
            }
            //LoadAcademicLevel
            var highestlevel = await App.Database.SystemCodeDetailsGetByCodeAsync("SL");
            foreach (var item in highestlevel)
            {
                item.Description = Translate(item.Code);
                LoadedHighestAcademicLevel.Add((SystemCodeDetail)item);
                LoadedCurrentSchoolLevel.Add((SystemCodeDetail)item);
            }

            //LoadMemberWorkSectors
            var memberWorkSectors = await App.Database.SystemCodeDetailsGetByCodeAsync("Sector");
            foreach (var item in memberWorkSectors)
            {
                item.Description = Translate(item.Code);
                LoadedMemberSectors.Add((SystemCodeDetail)item);
            }

            //LoadIdentityTypes
            var identityType = await App.Database.SystemCodeDetailsGetByCodeAsync("IDType");
            foreach (var item in identityType)
            {
                item.Description = Translate(item.Code);
                LoadedIdentityType.Add((SystemCodeDetail)item);
            }


            var bololeanschoolAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("SCHOOLATTENDACE");
            foreach (var item in bololeanschoolAnswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanSchoolOptions.Add((SystemCodeDetail)item);
            }

            var ownactivities = await App.Database.SystemCodeDetailsGetByCodeAsync("MAINACTIVITYINTENTION");
            foreach (var item in ownactivities)
            {
                item.Description = Translate(item.Code);
                LoadedMemberWorkedOwnActivities.Add((SystemCodeDetail)item);
            }


            //LoadConsents
            var consentreasons = await App.Database.SystemCodeDetailsGetByCodeAsync("ConsentReasons");
            foreach (var item in consentreasons)
            {
                item.Description = Translate(item.Code);
                LoadedConsentReasonsOptions.Add((SystemCodeDetail)item);
            }

            var newagricultureActivitysetups = await App.Database.SystemCodeDetailsGetByCodeAsync("AgricultureActivities");
            foreach (var item in newagricultureActivitysetups)
            {
                item.Description = Translate(item.Code);
                LoadedAgriculturalActivities.Add(item);
            }


            //LoadmainActivities
            var employmentactivities = await App.Database.SystemCodeDetailsGetByCodeAsync("Employment Activities");
            foreach (var item in employmentactivities)
            {
                item.Description = Translate(item.Code);
                LoadedEmploymentActivities.Add((SystemCodeDetail)item);
            }

            if (Member != null)
            {
                SelectedIdenityType = LoadedIdentityType.FirstOrDefault(x => x.Id == Member.IdentityTypeId) ?? null;
                SelectedGender = LoadedGender.FirstOrDefault(x => x.Id == Member.SexId) ?? null;
                SelectedRelationship = LoadedRelationship.FirstOrDefault(x => x.Id == Member.RelationshipId) ?? null;
                SelectedIsMotherResident = LoadedParentResidenceOptions.FirstOrDefault(x => x.Id == Member.IsMotherResidentId) ?? null;
                SelectedIsFatherResident = LoadedParentResidenceOptions.FirstOrDefault(x => x.Id == Member.IsFatherResidentId) ?? null;
                SelectedPregnantLactating = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsPregnantId) ?? null;
                SelectedMaritalStatus = LoadedMaritalStatus.FirstOrDefault(x => x.Id == Member.MaritalStatusId) ?? null;
                SelectedMemberWrite = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberCanWriteId) ?? null;
                SelectedMemberCanRead = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberCanReadId) ?? null;
                SelectedIsAttendingSchool = LoadedBooleanSchoolOptions.FirstOrDefault(x => x.Id == Member.IsAttendingSchoolId) ?? null;
                SelectedCurrentSchoolLevel = LoadedCurrentSchoolLevel.FirstOrDefault(x => x.Id == Member.CurrentSchoolLevelId) ?? null;
                SelectedAttendedSchool = LoadedBooleanSchoolOptions.FirstOrDefault(x => x.Id == Member.HasAttendedSchoolId) ?? null;
                SelectedHighestAttendedSchoolLevel = LoadedHighestAcademicLevel.FirstOrDefault(x => x.Id == Member.HighestSchoolLevelId) ?? null;
                SelectedReceivedTreatment = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedTreatmentId) ?? null;
                SelectedhasReceivedVaccine = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedVaccineId) ?? null;
                SelectedReceivedPrenatalCare = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasReceivedPreNatalCareId) ?? null;
                SelectedHasChronicillness = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasChronicIllnessId) ?? null;
                SelectedHasHealthInsurance = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasHealthInsuranceId) ?? null;
                SelectedWorkedInMonth = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasWorkedInMonthId) ?? null;
                SelectedMonthActivity = LoadedEmploymentActivities.FirstOrDefault(x => x.Id == Member.MonthMainActivityId) ?? null;
                SelectedSector = LoadedMemberSectors.FirstOrDefault(x => x.Id == Member.SectorId) ?? null;
                SelectedJobSearching = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.IsJobSearchingId) ?? null;
                SelectedWorkedInYear = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasWorkedInYearId) ?? null;
                SelectedYearActivity = LoadedEmploymentActivities.FirstOrDefault(x => x.Id == Member.YearMainActivityId) ?? null;
                SelectedIsExactBirthDate = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.KnowsDOBId) ?? null;
                SelectedHasJobAbsentReturnTo = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.HasJobAbsentReturnToId) ?? null;
                SelectedMemberFacialConsentNote = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberFacialConsentId) ?? null;
                SelectedMemberFingerprintConsentNote = LoadedBooleanOptions.FirstOrDefault(x => x.Id == Member.MemberFingerprintConsentId) ?? null;
                SelectedMemberConsentReasons = LoadedConsentReasonsOptions.FirstOrDefault(x => x.Id == Member.MemberConsentReasonId) ?? null;
                SelectedAgriculturalActivity = LoadedAgriculturalActivities.FirstOrDefault(x => x.Id == Member.AgriculturalActivityTypeId) ?? null;
                SelectedOwnActivities = LoadedMemberWorkedOwnActivities.FirstOrDefault(x => x.Id == Member.WorkedInOwnHouseholdFarmingId) ?? null;
                IdentificationImagePath = Member?.IdentificationPhoto ?? string.Empty;

                PassportPhotoImagePath = Member?.PassportPhoto ?? string.Empty;

                await LoadMemberAsync(memberId);


            }
        }


        private async Task LoadMemberAsync(string id)
        {
            var loadedMember = await App.Database.GetTableRowAsync<RegistrationMember>("RegistrationMember", "MemberUniqueId", id);
            if (loadedMember == null)
            {
                await UserDialogs.Instance.AlertAsync("Member not found", "Error", "OK");
                return;
            }

            var fingerstypes = await App.Database.SystemCodeDetailsGetByCodeAsync("FingersTypes");

            SelectedMember = loadedMember;

            var items = await App.Database.GetTableRowsAsync<HouseholdMemberFingerPrint>("HouseholdMemberFingerPrint", "HouseholdMemberId", loadedMember.Id.ToString());
            MemberFingerPrints.Clear();
            MemberFingerPrints.AddRange(items);
            if (MemberFingerPrints != null && MemberFingerPrints.Any())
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
            IsBusy = false;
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

        public ObservableRangeCollection<HouseholdMemberMissingFingerPrint> MissingMemberFingerPrints
        {
            get { return _missingMemberFingerPrints; }
            set { SetProperty(ref _missingMemberFingerPrints, value); }
        }


        private string passportPhotoImagePath;

        public string PassportPhotoImagePath
        {
            get => passportPhotoImagePath;

            set
            {
                SetProperty(ref passportPhotoImagePath, value);
                PassportHasPhoto = !string.IsNullOrEmpty(value);
            }
        }
        private bool _passportHasPhoto;
        public bool PassportHasPhoto
        {
            get => _passportHasPhoto;
            set => SetProperty(ref _passportHasPhoto, value);
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedMissingFingerReasons
        {
            get => _missingFingerReasons;
            set => SetProperty(ref _missingFingerReasons, value);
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
        public ObservableRangeCollection<HouseholdMemberFingerPrint> MemberFingerPrints
        {
            get { return _memberFingerPrint; }
            set { SetProperty(ref _memberFingerPrint, value); }
        }
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadeMissingFingerReasons
        {
            get { return _missingFingerReasons; }
            set => SetProperty(ref _missingFingerReasons, value);
        }

        private SystemCodeDetail _selectedMemberFacialConsentNote;
        public SystemCodeDetail SelectedMemberFacialConsentNote
        {
            get => _selectedMemberFacialConsentNote;
            set
            {
                if (this._selectedMemberFacialConsentNote == value) return;
                this._selectedMemberFacialConsentNote = value;
                if (_selectedMemberFacialConsentNote != null && _selectedMemberFacialConsentNote.Code == "No")
                {
                    IsMemberNotConsented = _selectedMemberFacialConsentNote.Code == "No";
                }
                else
                {
                    IsMemberNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMemberFingerprintConsentNote;
        public SystemCodeDetail SelectedMemberFingerprintConsentNote
        {
            get => _selectedMemberFingerprintConsentNote;
            set
            {
                if (this._selectedMemberFingerprintConsentNote == value) return;
                this._selectedMemberFingerprintConsentNote = value;
                if (_selectedMemberFingerprintConsentNote != null && _selectedMemberFingerprintConsentNote.Code == "No")
                {
                    IsMemberNotConsented = _selectedMemberFingerprintConsentNote.Code == "No";
                    IsConsentApplicantBiometric = false;
                }
                else
                {
                    IsConsentApplicantBiometric = true;
                    IsMemberNotConsented = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHasJobAbsentReturnTo;
        public SystemCodeDetail SelectedHasJobAbsentReturnTo
        {
            get => _selectedHasJobAbsentReturnTo;
            set
            {
                if (this._selectedHasJobAbsentReturnTo == value) return;
                this._selectedHasJobAbsentReturnTo = value;
                if (_selectedHasJobAbsentReturnTo != null)
                {
                    if (_selectedHasJobAbsentReturnTo.Code == "Yes")
                    {
                        HasJobAbsentLast7Days = true;
                        HasNoJobAbsentLast7Days = false;
                        HasWorked30Days = true;
                    }
                    else
                    {
                        HasJobAbsentLast7Days = false;
                        HasNoJobAbsentLast7Days = true;
                        HasWorked30Days = false;
                    }
                }
                this.OnPropertyChanged();
            }
        }

        private bool _hasNoJobAbsentLast7Days;
        public bool HasNoJobAbsentLast7Days
        {
            get => _hasNoJobAbsentLast7Days;
            set { SetProperty(ref _hasNoJobAbsentLast7Days, value); }

        }

        private bool _hasJobAbsentLast7Days;
        public bool HasJobAbsentLast7Days
        {
            get => _hasJobAbsentLast7Days;
            set { SetProperty(ref _hasJobAbsentLast7Days, value); }

        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedConsentReasonsOptions
        {
            get => ConsentReasons;
            set => SetProperty(ref ConsentReasons, value);
        }


        private bool _isMemberNotConsented;
        public bool IsMemberNotConsented
        {
            get => _isMemberNotConsented;
            set => SetProperty(ref _isMemberNotConsented, value);
        }

        private bool _isConsentApplicantBiometric;
        public bool IsConsentApplicantBiometric
        {
            get => _isConsentApplicantBiometric;
            set => SetProperty(ref _isConsentApplicantBiometric, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanSchoolOptions
        {
            get => BooleanSchoolsAnswers;
            set => SetProperty(ref BooleanSchoolsAnswers, value);
        }

        private string identificationImagePath;

        public string IdentificationImagePath
        {
            get => identificationImagePath;

            set
            {
                SetProperty(ref identificationImagePath, value);
                ICCHasPhoto = !string.IsNullOrEmpty(value);
            }
        }
        private bool _iccHasPhoto;
        public bool ICCHasPhoto
        {
            get => _iccHasPhoto;
            set => SetProperty(ref _iccHasPhoto, value);
        }
        private bool isEdit;
        public bool IsEdit
        {
            set => SetProperty(ref isEdit, value);
            get => isEdit;
        }
        private Registration _registration;
        public Registration Registration
        {
            get => _registration;
            set
            {
                if (_registration != value)
                {
                    _registration = value;
                    OnPropertyChanged(nameof(Registration));
                }
            }
        }


        private RegistrationMember _member;
        public RegistrationMember Member
        {
            get => _member;
            set
            {
                if (_member != value)
                {
                    _member = value;
                    OnPropertyChanged(nameof(Member));
                }
            }
        }

        private string thumbFingerImagePath;

        public string ThumbFingerImagePath
        {
            get => thumbFingerImagePath;
            set
            {
                SetProperty(ref thumbFingerImagePath, value);
                OnPropertyChanged(nameof(thumbFingerImagePath));
            }
        }

        private string templatethumbFingerImagePath;

        public string TemplateThumbFingerImagePath
        {
            get => templatethumbFingerImagePath;
            set
            {
                SetProperty(ref templatethumbFingerImagePath, value);
                OnPropertyChanged(nameof(templatethumbFingerImagePath));
            }
        }



        private string templateleftThumbFingerImagePath;

        public string TemplateLeftThumbFingerImagePath
        {
            get => templateleftThumbFingerImagePath;
            set
            {
                SetProperty(ref templateleftThumbFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftThumbFingerImagePath));
            }
        }


        private string templaterightIndexFingerImagePath;

        public string TemplateRightIndexFingerImagePath
        {
            get => templaterightIndexFingerImagePath;
            set
            {
                SetProperty(ref templaterightIndexFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIndexFingerImagePath));
            }
        }


        private string templateleftIndexFingerImagePath;

        public string TemplateLeftIndexFingerImagePath
        {
            get => templateleftIndexFingerImagePath;
            set
            {
                SetProperty(ref templateleftIndexFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftIndexFingerImagePath));
            }
        }


        private string templateleftMiddleFingerImagePath;

        public string TemplateLeftMiddleFingerImagePath
        {
            get => templateleftMiddleFingerImagePath;
            set
            {
                SetProperty(ref templateleftMiddleFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftMiddleFingerImagePath));
            }
        }

        private string templateleftRingFingerImagePath;

        public string TemplateLeftRingFingerImagePath
        {
            get => templateleftRingFingerImagePath;
            set
            {
                SetProperty(ref templateleftRingFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftRingFingerImagePath));
            }
        }


        private string templateleftPinkyFingerImagePath;

        public string TemplateLeftPinkyFingerImagePath
        {
            get => templateleftPinkyFingerImagePath;
            set
            {
                SetProperty(ref templateleftPinkyFingerImagePath, value);
                OnPropertyChanged(nameof(templateleftPinkyFingerImagePath));
            }
        }




        private string templaterightIMiddleFingerImagePath;

        public string TemplateRightMiddleFingerImagePath
        {
            get => templaterightIMiddleFingerImagePath;
            set
            {
                SetProperty(ref templaterightIMiddleFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIMiddleFingerImagePath));
            }
        }


        private string rightIRingFingerImagePath;

        public string RightIRingFingerImagePath
        {
            get => rightIRingFingerImagePath;
            set
            {
                SetProperty(ref rightIRingFingerImagePath, value);
                OnPropertyChanged(nameof(rightIRingFingerImagePath));
            }
        }

        private string templaterightIRingFingerImagePath;

        public string TemplateRightIRingFingerImagePath
        {
            get => templaterightIRingFingerImagePath;
            set
            {
                SetProperty(ref templaterightIRingFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightIRingFingerImagePath));
            }
        }

        public bool _disableBiometricQuestions;
        public bool DisableBiometricQuestions
        {
            get => _disableBiometricQuestions;
            set { SetProperty(ref _disableBiometricQuestions, value); }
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
                }
                else
                {
                    IsApplicantConsentedOther = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberConsentReasons;
        public SystemCodeDetail SelectedMemberConsentReasons
        {
            get => _selectedMemberConsentReasons;
            set
            {
                if (this._selectedMemberConsentReasons == value) return;
                this._selectedMemberConsentReasons = value;
                if (_selectedMemberConsentReasons != null && _selectedMemberConsentReasons.Code == "Others")
                {

                    IsMemberConsentReasonsOther = true;
                }
                else
                {
                    IsMemberConsentReasonsOther = false;
                }
                this.OnPropertyChanged();
            }
        }

        private bool isMemberConsentReasonsOther = false;
        public bool IsMemberConsentReasonsOther
        {
            get => isMemberConsentReasonsOther;
            set { SetProperty(ref isMemberConsentReasonsOther, value); }
        }


        public bool isApplicantConsentedOther;
        public bool IsApplicantConsentedOther
        {
            get => isApplicantConsentedOther;
            set { SetProperty(ref isApplicantConsentedOther, value); }
        }

        private string templaterightPinkyFingerImagePath;

        public string TemplateRightPinkyFingerImagePath
        {
            get => templaterightPinkyFingerImagePath;
            set
            {
                SetProperty(ref templaterightPinkyFingerImagePath, value);
                OnPropertyChanged(nameof(templaterightPinkyFingerImagePath));
            }
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedTypesOfDisability
        {
            get => DisabilityTypes;
            set => SetProperty(ref DisabilityTypes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanOptions
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedParentResidenceOptions
        {
            get => ResidenceOptions;
            set => SetProperty(ref ResidenceOptions, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedEmploymentActivities
        {
            get => EmploymentActivities;
            set => SetProperty(ref EmploymentActivities, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedCurrentSchoolLevel
        {
            get => CurrentSchoolLevel;
            set => SetProperty(ref CurrentSchoolLevel, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedSector
        {
            get => Sector;
            set => SetProperty(ref Sector, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationship
        {
            get => Relationships;
            set => SetProperty(ref Relationships, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedMaritalStatus
        {
            get => MaritalStatus;
            set => SetProperty(ref MaritalStatus, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedGender
        {
            get => Gender;
            set => SetProperty(ref Gender, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityType
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }
        public ObservableRangeCollection<Programme> LoadedProgrammes
        {
            get => Programmes;
            set => SetProperty(ref Programmes, value);
        }

        public ObservableRangeCollection<RegistrationPeriod> LoadedRegistrationPeriods
        {
            get => RegistrationPeriods;
            set => SetProperty(ref RegistrationPeriods, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHighestAcademicLevel
        {
            get => AttendedHighestAcademicLevel;
            set => SetProperty(ref AttendedHighestAcademicLevel, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberSectors
        {
            get => MemberWorkSectors;
            set => SetProperty(ref MemberWorkSectors, value);
        }
        public bool IsMotherResident
        {
            get => isMotherResident;
            set { SetProperty(ref isMotherResident, value); }
        }
        public bool IsFatherResident
        {
            get => isFatherResident;
            set { SetProperty(ref isFatherResident, value); }
        }
        public bool IsAttendingSchool
        {
            get => isAttendingSchool;
            set { SetProperty(ref isAttendingSchool, value); }
        }
        public bool IsEverAttendedchool
        {
            get => isEverAttendedSchool;
            set { SetProperty(ref isEverAttendedSchool, value); }
        }
        public bool HighestEducationalLevel
        {
            get => highestEducationalLevel;
            set { SetProperty(ref highestEducationalLevel, value); }
        }

        public bool HasSufferedMalnutrition
        {
            get => hasSufferedMulnutrition;
            set { SetProperty(ref hasSufferedMulnutrition, value); }
        }
        public bool IsLactatingWoman
        {
            get => islactatingWoman;
            set { SetProperty(ref islactatingWoman, value); }
        }
        public bool IsFemale
        {
            get => isFemale;
            set { SetProperty(ref isFemale, value); }
        }
        public bool HasWorked30Days
        {
            get => hasworked30Days;
            set { SetProperty(ref hasworked30Days, value); }

        }
        public bool NotWorked30Days
        {
            get => notworked30Days;
            set { SetProperty(ref notworked30Days, value); }
        }
        public bool HasWorked12Months
        {
            get => hasworked12Months;
            set { SetProperty(ref hasworked12Months, value); }
        }
        public bool LookingforJob
        {
            get => lookingforJob;
            set { SetProperty(ref lookingforJob, value); }
        }

        public bool _isMotherNotResident;
        public bool IsMotherNotResident
        {
            get => _isMotherNotResident;
            set { SetProperty(ref _isMotherNotResident, value); }
        }


        private SystemCodeDetail _selectedIsMotherResident;
        public SystemCodeDetail SelectedIsMotherResident
        {
            get => _selectedIsMotherResident;
            set
            {
                if (this._selectedIsMotherResident == value) return;
                this._selectedIsMotherResident = value;
                if (_selectedIsMotherResident != null && _selectedIsMotherResident.Code == "Yes")
                {

                    IsMotherResident = _selectedIsMotherResident.Code == "Yes";
                    IsMotherNotResident = false;
                }
                else
                {
                    if (SelectedRelationship != null && SelectedRelationship.Code == "Self")
                    {
                        IsMotherResident = false;
                        IsMotherNotResident = true;
                    }
                    else
                    {
                        IsMotherResident = false;
                        IsMotherNotResident = false;
                    }

                }
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberWorkedOwnActivities
        {
            get => OwnHouseholdActivitiesAnswers;
            set => SetProperty(ref OwnHouseholdActivitiesAnswers, value);
        }

        private SystemCodeDetail _selectedOwnActivities;

        public SystemCodeDetail SelectedOwnActivities
        {
            get => _selectedOwnActivities;
            set
            {
                if (this._selectedOwnActivities == value) return;
                this._selectedOwnActivities = value;
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedWorkedInYear;
        public SystemCodeDetail SelectedWorkedInYear
        {
            get => _selectedWorkedInYear;
            set
            {
                if (this._selectedWorkedInYear == value) return;
                this._selectedWorkedInYear = value;
                HasWorked12Months = _selectedWorkedInYear.Code == "Yes";

                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedMonthActivity;
        public SystemCodeDetail SelectedMonthActivity
        {
            get => _selectedMonthActivity;
            set
            {
                if (this._selectedMonthActivity == value) return;
                this._selectedMonthActivity = value;
                if (SelectedSector != null && SelectedSector.Code == "Agriculture"
                    && (_selectedMonthActivity != null && _selectedMonthActivity.Code == "OwnBusiness"
                   || _selectedMonthActivity.Code == "FamilyMemberBusiness"))
                {
                    IsWorkingReasonRequired = true;
                }
                else
                {
                    IsWorkingReasonRequired = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedReceivedPrenatalCare;
        public SystemCodeDetail SelectedReceivedPrenatalCare
        {
            get => _selectedReceivedPrenatalCare;
            set
            {
                if (this._selectedReceivedPrenatalCare == value) return;
                this._selectedReceivedPrenatalCare = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedReceivedTreatment;
        public SystemCodeDetail SelectedReceivedTreatment
        {
            get => _selectedReceivedTreatment;
            set
            {
                if (this._selectedReceivedTreatment == value) return;
                this._selectedReceivedTreatment = value;

                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedIsFatherResident;
        public SystemCodeDetail SelectedIsFatherResident
        {
            get => _selectedIsFatherResident;
            set
            {
                if (this._selectedIsFatherResident == value) return;
                this._selectedIsFatherResident = value;
                IsFatherResident = _selectedIsFatherResident.Code == "Yes";

                this.OnPropertyChanged();
            }
        }

        public bool IsHighestEducationalLevel
        {
            get => highestEducationalLevel;
            set { SetProperty(ref highestEducationalLevel, value); }
        }

        private SystemCodeDetail _selectedIsAttendingSchool;
        public SystemCodeDetail SelectedIsAttendingSchool
        {
            get => _selectedIsAttendingSchool;
            set
            {
                if (this._selectedIsAttendingSchool == value) return;
                this._selectedIsAttendingSchool = value;
                if (_selectedIsAttendingSchool != null)
                {
                    if (_selectedIsAttendingSchool.Code == "YESBOTH" || _selectedIsAttendingSchool.Code == "YesNonQuranic")
                    {

                        IsAttendingSchool = true;
                        IsHighestEducationalLevel = false;
                    }
                    else
                    {
                        IsAttendingSchool = false;
                    }

                    if (_selectedIsAttendingSchool.Code == "No")
                    {
                        IsEverAttendedchool = true;
                    }
                    else
                    {
                        IsEverAttendedchool = false;
                    }

                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedPregnantLactatingMother;
        public SystemCodeDetail SelectedPregnantLactating
        {
            get => _selectedPregnantLactatingMother;
            set
            {
                if (this._selectedPregnantLactatingMother == value) return;
                this._selectedPregnantLactatingMother = value;
                this.OnPropertyChanged();
            }
        }

        private bool isAgricultureActivity;
        public bool IsAgricultureActivity
        {
            get => isAgricultureActivity;
            set { SetProperty(ref isAgricultureActivity, value); }
        }

        public bool _isworkingReasonRequired;
        public bool IsWorkingReasonRequired
        {
            get => _isworkingReasonRequired;
            set { SetProperty(ref _isworkingReasonRequired, value); }
        }

        private bool _otherTypeOfSector;

        public bool OtherTypeOfSector
        {
            get => _otherTypeOfSector;
            set => SetProperty(ref _otherTypeOfSector, value);
        }


        private SystemCodeDetail _selectedSector;
        public SystemCodeDetail SelectedSector
        {
            get => _selectedSector;
            set
            {
                if (this._selectedSector == value) return;
                this._selectedSector = value;
                if (_selectedSector != null && _selectedSector.Code == "Other")
                {
                    OtherTypeOfSector = value != null && value.Code == "Other";
                }
                else
                {
                    OtherTypeOfSector = false;
                }

                if (_selectedSector != null && _selectedSector.Code == "Agriculture")
                {
                    IsAgricultureActivity = true;
                }
                else
                {
                    IsAgricultureActivity = false;
                }
                if (_selectedSector != null && _selectedSector.Code == "Agriculture"
                    && (SelectedMonthActivity.Code == "OwnBusiness" || SelectedMonthActivity.Code == "FamilyMemberBusiness"))
                {
                    IsWorkingReasonRequired = true;
                }
                else
                {
                    IsWorkingReasonRequired = false;
                }

                this.OnPropertyChanged();
            }
        }

      

        private SystemCodeDetail _selectedYearActivity;
        public SystemCodeDetail SelectedYearActivity
        {
            get => _selectedYearActivity;
            set
            {
                if (this._selectedYearActivity == value) return;
                this._selectedYearActivity = value;
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsMotherResident
        {
            get => MotherResident;
            set => SetProperty(ref MotherResident, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsFatherResident
        {
            get => FatherResident;
            set => SetProperty(ref FatherResident, value);
        }
        private SystemCodeDetail _selectedMemberCanRead;
        public SystemCodeDetail SelectedMemberCanRead
        {
            get => _selectedMemberCanRead;
            set
            {
                if (this._selectedMemberCanRead == value) return;
                this._selectedMemberCanRead = value;
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberCanRead
        {
            get => MemberCanRead;
            set => SetProperty(ref MemberCanRead, value);
        }

        public SystemCodeDetail SelectedIdenityType
        {
            get => _selectedIdenityType;
            set
            {
                if (this._selectedIdenityType == value) return;
                this._selectedIdenityType = value;

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "National ID")
                {
                    IsNationalIdType = true;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsNationalIdType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "Passport")
                {
                    IsPassportNoType = true;
                    IsNationalIdType = false;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsPassportNoType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "DL")
                {
                    IsDrivingLicenseType = true;
                    IsNationalIdType = false;
                    IsPassportNoType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsDrivingLicenseType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "BirthCertificate")
                {
                    IsBirthCertificateType = true;
                    IsNationalIdType = false;
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsBirthCertificateType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NationalIDRegistrationCertificate")
                {
                    IsBirthCertificateType = false;
                    IsNationalIdType = false;
                    IsNationalIdCertificateType = true;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = true;
                }
                else
                {
                    IsNationalIdCertificateType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "NONE")
                {
                    Member.IdentityNumber = null;
                    IsNoneIdentityType = true;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsNationalIdType = false;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    AllowIdentityPhotoCapture = false;
                }



                this.OnPropertyChanged();
            }
        }
        private bool allowIdentityPhotoCapture;

        public bool AllowIdentityPhotoCapture
        {
            get => allowIdentityPhotoCapture;
            set { SetProperty(ref allowIdentityPhotoCapture, value); }
        }
        private bool isICCDocumentType = false;
        public bool IsICCDocumentType
        {
            get => isICCDocumentType;
            set { SetProperty(ref isICCDocumentType, value); }
        }

        private bool isNoneIdentityType;

        public bool IsNoneIdentityType
        {
            get => isNoneIdentityType;
            set { SetProperty(ref isNoneIdentityType, value); }
        }

        public bool _isBirthCertificateType;
        public bool IsBirthCertificateType
        {
            get => _isBirthCertificateType;
            set { SetProperty(ref _isBirthCertificateType, value); }
        }


        public bool _isNationalIdCertificateType;
        public bool IsNationalIdCertificateType
        {
            get => _isNationalIdCertificateType;
            set { SetProperty(ref _isNationalIdCertificateType, value); }
        }


        public bool _isDrivingLicenseType;
        public bool IsDrivingLicenseType
        {
            get => _isDrivingLicenseType;
            set { SetProperty(ref _isDrivingLicenseType, value); }
        }

        public bool _isNationalIdType;
        public bool IsNationalIdType
        {
            get => _isNationalIdType;
            set { SetProperty(ref _isNationalIdType, value); }
        }

        public bool _isPassportNoType;
        public bool IsPassportNoType
        {
            get => _isPassportNoType;
            set { SetProperty(ref _isPassportNoType, value); }
        }

        private SystemCodeDetail _selectedGender;
        public SystemCodeDetail SelectedGender
        {
            get => _selectedGender;
            set
            {
                if (this._selectedGender == value) return;
                this._selectedGender = value;
                IsFemale = _selectedGender.Code == "Female";
                this.OnPropertyChanged();
            }
        }


        private bool isNotExactDateOfBirth;
        public bool IsNotExactDateOfBirth
        {
            get => isNotExactDateOfBirth;
            set { SetProperty(ref isNotExactDateOfBirth, value); }
        }

        private bool isExactDateOfBirth;
        public bool IsExactDateOfBirth
        {
            get => isExactDateOfBirth;
            set { SetProperty(ref isExactDateOfBirth, value); }
        }

        private SystemCodeDetail _selectedIsExactBirthDate;

        public SystemCodeDetail SelectedIsExactBirthDate
        {
            get => _selectedIsExactBirthDate;
            set
            {
                if (this._selectedIsExactBirthDate == value) return;
                this._selectedIsExactBirthDate = value;
                if (_selectedIsExactBirthDate != null && _selectedIsExactBirthDate.Code == "No")
                {
                    IsNotExactDateOfBirth = true;
                    IsExactDateOfBirth = false;

                }
                else
                {
                    IsNotExactDateOfBirth = false;
                    IsExactDateOfBirth = true;

                }
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedAgriculturalActivities
        {
            get => AgriculturalActivities;
            set => SetProperty(ref AgriculturalActivities, value);
        }


        private SystemCodeDetail _selectedAgriculturalActivity;

        public SystemCodeDetail SelectedAgriculturalActivity
        {
            get => _selectedAgriculturalActivity;
            set
            {
                if (this._selectedAgriculturalActivity == value) return;
                this._selectedAgriculturalActivity = value;
                this.OnPropertyChanged();
            }
        }

        public bool HasOtherRelationship
        {
            get { return hasOtherRelationship; }
            set { SetProperty(ref hasOtherRelationship, value); }
        }

        private SystemCodeDetail _selectedRelationShip;
        public SystemCodeDetail SelectedRelationship
        {
            get => _selectedRelationShip;
            set
            {
                if (this._selectedRelationShip == value) return;
                this._selectedRelationShip = value;
                if (_selectedRelationShip != null && _selectedRelationShip.Code.Trim() == "Other")
                {
                    HasOtherRelationship = true;
                }
                else
                {
                    HasOtherRelationship = false;
                }
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedMaritalStatus;
        public SystemCodeDetail SelectedMaritalStatus
        {
            get => _selectedMaritalStatus;
            set
            {
                if (this._selectedMaritalStatus == value) return;
                this._selectedMaritalStatus = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedSectorName;
        public SystemCodeDetail SelectedSectorName
        {
            get => _selectedSectorName;
            set
            {
                if (this._selectedSectorName == value) return;
                this._selectedSectorName = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMemberRead;
        public SystemCodeDetail SelectedMemberRead
        {
            get => _selectedMemberRead;
            set
            {
                if (this._selectedMemberRead == value) return;
                this._selectedMemberRead = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedMemberWrite;
        public SystemCodeDetail SelectedMemberWrite
        {
            get => _selectedMemberWrite;
            set
            {
                if (this._selectedMemberWrite == value) return;
                this._selectedMemberWrite = value;
                this.OnPropertyChanged();
            }
        }
        private string membersCount;
        public string MembersCount
        {
            get => membersCount;
            set => SetProperty(ref membersCount, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberCanWrite
        {
            get => MemberCanWrite;
            set => SetProperty(ref MemberCanWrite, value);
        }
        private SystemCodeDetail _selectedAttendingSchool;
        public SystemCodeDetail SelectedAttendingSchool
        {
            get => _selectedAttendingSchool;
            set
            {
                if (this._selectedAttendingSchool == value) return;
                this._selectedAttendingSchool = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedAttendedSchool;
        public SystemCodeDetail SelectedAttendedSchool
        {
            get => _selectedAttendedSchool;
            set
            {
                if (this._selectedAttendedSchool == value) return;
                this._selectedAttendedSchool = value;
                if (_selectedAttendedSchool != null && (_selectedAttendedSchool.Code == "YesNonQuranic" || _selectedAttendedSchool.Code == "YESBOTH"))
                {
                    IsHighestEducationalLevel = true;
                }
                else
                {
                    IsHighestEducationalLevel = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedCurrentSchoolLevel;
        public SystemCodeDetail SelectedCurrentSchoolLevel
        {
            get => _selectedCurrentSchoolLevel;
            set
            {
                if (this._selectedCurrentSchoolLevel == value) return;
                this._selectedCurrentSchoolLevel = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedHighestAttendedSchoolLevel;
        public SystemCodeDetail SelectedHighestAttendedSchoolLevel
        {
            get => _selectedHighestAttendedSchoolLevel;
            set
            {
                if (this._selectedHighestAttendedSchoolLevel == value) return;
                this._selectedHighestAttendedSchoolLevel = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedMulnutritioned;
        public SystemCodeDetail SelectedMulnutritioned
        {
            get => _selectedMulnutritioned;
            set
            {
                if (this._selectedMulnutritioned == value) return;
                this._selectedMulnutritioned = value;
                HasSufferedMalnutrition = _selectedMulnutritioned.Code == "Yes";
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedhasReceivedVaccine;
        public SystemCodeDetail SelectedhasReceivedVaccine
        {
            get => _selectedhasReceivedVaccine;
            set
            {
                if (this._selectedhasReceivedVaccine == value) return;
                this._selectedhasReceivedVaccine = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedVaccine;
        public SystemCodeDetail SelectedVaccine
        {
            get => _selectedVaccine;
            set
            {
                if (this._selectedVaccine == value) return;
                this._selectedVaccine = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedJobSearching;
        public SystemCodeDetail SelectedJobSearching
        {
            get => _selectedJobSearching;
            set
            {
                if (this._selectedJobSearching == value) return;
                this._selectedJobSearching = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedHasDisability;
        public SystemCodeDetail SelectedHasDisability
        {
            get => _selectedHasDisability;
            set
            {
                if (this._selectedHasDisability == value) return;
                this._selectedHasDisability = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedHasHealthInsurance;
        public SystemCodeDetail SelectedHasHealthInsurance
        {
            get => _selectedHasHealthInsurance;
            set
            {
                if (this._selectedHasHealthInsurance == value) return;
                this._selectedHasHealthInsurance = value;
                this.OnPropertyChanged();
            }
        }
        private RegistrationMember selectedMember;

        public RegistrationMember SelectedMember
        {
            get { return selectedMember; }
            set
            {
                selectedMember = value;
                OnPropertyChanged();
                if (selectedMember == null)
                {
                    return;
                }

                OnSelectedRegMember(value);

                return;
                selectedMember = null;
            }
        }
        public bool Is10AndOver
        {
            get { return is10AndOver; }
            set
            {
                SetProperty(ref is10AndOver, value);
            }
        }
        private int actualAgeInYears;
        public int ActualAgeInYears
        {
            get => actualAgeInYears;
            set
            {
                if (actualAgeInYears == value) return;
                this.actualAgeInYears = value;
                OnPropertyChanged();
            }
        }

        private bool isOver3;
        public bool IsOver3
        {
            get { return isOver3; }
            set { SetProperty(ref isOver3, value); }
        }

        public bool IsOver12
        {
            get { return isOver12; }
            set { SetProperty(ref isOver12, value); }
        }

        private bool _isPregnantWoman;
        public bool IsPreganantWoman
        {
            get => _isPregnantWoman;
            set => SetProperty(ref _isPregnantWoman, value);
        }

        public bool IsOver5
        {
            get { return isOver5; }
            set { SetProperty(ref isOver5, value); }
        }

        private bool isEmploymentCheck;
        public bool IsEmploymentCheck
        {
            get => isEmploymentCheck;
            set => SetProperty(ref isEmploymentCheck, value);
        }

        private bool isEducationCheck;
        public bool IsEducationCheck
        {
            get => isEducationCheck;
            set => SetProperty(ref isEducationCheck, value);

        }
        public bool IsOver16
        {
            get { return isOver16; }
            set { SetProperty(ref isOver16, value); }
        }

        public bool IsNotOver5
        {
            get => isNotOver5;
            set
            {
                SetProperty(ref isNotOver5, value);
            }
        }
        private bool isAgeBelowOne;
        public bool IsAgeBelowOne
        {
            get => isAgeBelowOne;
            set { SetProperty(ref isAgeBelowOne, value); }
        }

        private bool allowIPassportPhotoCapture;
        public bool AllowPassportPhotoCapture
        {
            get => allowIPassportPhotoCapture;
            set { SetProperty(ref allowIPassportPhotoCapture, value); }
        }

        private bool is49YearsAndBelow;
        public bool Is49YearsAndBelow
        {
            get { return is49YearsAndBelow; }
            set { SetProperty(ref is49YearsAndBelow, value); }
        }

        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set
            {
                if (this.dateOfBirth == value) return;
                var dob = value;

                var today = DateTime.Now.Date;
                var yearsBack10 = today.AddYears(-10);
                var yearsBack18 = today.AddYears(-18);
                var yearsBack12 = today.AddYears(-12);
                var yearsBack15 = today.AddYears(-15);
                var yearsBack5 = today.AddYears(-5);
                var yearsBack49 = today.AddYears(-49);
                var yearsBack3 = today.AddYears(-3);

                var memberAge = CalculateAge(dob);

                if (memberAge == 0)
                {
                    IsAgeBelowOne = true;
                }

                if (memberAge >= 15)
                {
                    AllowPassportPhotoCapture = true;
                }


                if (memberAge > 0)
                {
                    Member.ActualAgeInYears = memberAge;
                    Member.AgeInYears = memberAge;
                    ActualAgeInYears = memberAge;

                }

                if (memberAge >= 3)
                {
                    IsEducationCheck = true;
                }
                else
                {
                    IsEducationCheck = false;
                }

                if (memberAge >= 10)
                {
                    IsEmploymentCheck = true;
                    Is10AndOver = true;

                }
                else
                {
                    IsEmploymentCheck = false;
                    Is10AndOver = false;
                }

                if (memberAge >= 5)
                {
                    IsOver5 = true;
                    IsNotOver5 = false;
                }
                else
                {
                    IsOver5 = false;
                    IsNotOver5 = true;

                }

                if (memberAge >= 12)
                {
                    IsOver12 = true;
                }
                else
                {
                    IsOver12 = false;
                }

                if (memberAge >= 16)
                {
                    IsOver16 = true;
                }
                else
                {
                    IsOver16 = false;
                }

                Is49YearsAndBelow = DateTime.Compare(dob, yearsBack49) > 0;

                IsOver3 = DateTime.Compare(dob, yearsBack3) <= 0;

                IsOver5 = DateTime.Compare(dob, yearsBack5) <= 0;


                if (IsOver12 && IsFemale && Is49YearsAndBelow)
                {
                    IsPreganantWoman = true;
                }
                else
                {
                    IsPreganantWoman = false;
                }

                if (SelectedIsExactBirthDate != null && SelectedIsExactBirthDate.Code == "Yes" && memberAge < 1)
                {
                    MemberAgeInMonths = CalculateAgeInMonths(dob);
                    Member.AgeInMonths = MemberAgeInMonths;
                    ActualAgeInYears = 0;
                }


                dateOfBirth = value;

                this.OnPropertyChanged();

            }
        }

        private int memberAgeInMonths;
        public int MemberAgeInMonths
        {
            get => memberAgeInMonths;
            set
            {
                if (this.memberAgeInMonths == value) return;
                this.memberAgeInMonths = value;
                this.OnPropertyChanged();
            }
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now)
                return 0;

            var today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        private static int CalculateAgeInMonths(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now)
                return 0;

            var today = DateTime.Today;

            int months = (today.Year - dateOfBirth.Year) * 12 + today.Month - dateOfBirth.Month;
            if (today.Day < dateOfBirth.Day)
            {
                months--;
            }

            return Math.Max(0, months);
        }

        private async void OnSelectedRegMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;
                //await Shell.Current.GoToAsync($"{nameof(HouseholdMembersRegistrationPage)}?{nameof(HouseholdMembersRegistrationPage.RegistrationId)}={item.HouseholdId}&{nameof(HouseholdMembersRegistrationPage.MemberId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: "Error!", message: e.Message, "OK");
            }
        }
        private SystemCodeDetail _selectedHasChronicillness;
        public SystemCodeDetail SelectedHasChronicillness
        {
            get => _selectedHasChronicillness;
            set
            {
                if (this._selectedHasChronicillness == value) return;
                this._selectedHasChronicillness = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedWorkedinMonth;
        public SystemCodeDetail SelectedWorkedInMonth
        {
            get => _selectedWorkedinMonth;
            set
            {
                if (this._selectedWorkedinMonth == value) return;
                this._selectedWorkedinMonth = value;
                HasWorked30Days = _selectedWorkedinMonth.Code == "Yes";
                NotWorked30Days = _selectedWorkedinMonth.Code == "No";
                this.OnPropertyChanged();
            }
        }
        private readonly RegistrationMemberValidator _validator;


        private ICommand _deleteMemberCommand;

        public ICommand DeleteMemberCommand => _deleteMemberCommand ?? (_deleteMemberCommand = new Command(async () => await ExecuteDeleteMember()));

        private async Task ExecuteDeleteMember()
        {
            try
            {
                if (IsBusy) return;
                IsBusy = true;
                var confirm = await App.Current.MainPage.DisplayAlert("Please Confirm!", "The record and associated details will be deleted. This action CANNOT be reversed.", "Delete", "Cancel");

                if (confirm)
                {

                    var member = App.Database.UpdateAsync(Member);

                    App.Database.DeleteMember(Member.Id.ToString());

                    await App.Current.MainPage.DisplayAlert(
                    title: "Operation Successful!",
                    message: "Member details have been successfully deleted.",
                    "OK");

                    IsBusy = false;

                    await Shell.Current.GoToAsync("..");
                }

                IsBusy = false;

                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: "Please  Try Again!!",
                message: e.Message,
                "OK");
                IsBusy = false;
                return;
            }
        }

        [RelayCommand]
        private async Task HouseholdMemberFingerPrints()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorMemberFingerPrintsPage)}?{nameof(SupervisorMemberFingerPrintsPage.MemberId)}={Member.MemberUniqueId}");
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

        public Task Initialization { get; }
    }
}