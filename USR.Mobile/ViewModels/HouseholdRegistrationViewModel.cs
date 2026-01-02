
using Acr.UserDialogs;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using CountryData.Standard;
using Mopups.Services;
using MvvmHelpers;
using System.Text.Json;
using System.Windows.Input;
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Popups;
using USR.Mobile.Rules;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using Regions = USR.Mobile.Database.Regions;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdRegistrationViewModel : LocalBaseViewModel
    {
     
        public ObservableRangeCollection<SystemCodeDetail> AlternatePhoneOptions = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanOptions = new();

        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();

        public ObservableRangeCollection<SystemCodeDetail> IsApplicantHead = new();

        public ObservableRangeCollection<SystemCodeDetail> residesInCommmunity = new();

        public ObservableRangeCollection<SystemCodeDetail> residentialPeriod = new();

        public ObservableRangeCollection<MasterName> suggestedNames = new();

        public ObservableRangeCollection<District> Districts = new();

        public ObservableRangeCollection<Village> Villages = new();

        public ObservableRangeCollection<EnumerationAreaCommunity> Communities = new();

        public ObservableRangeCollection<State> States = new();

        public ObservableRangeCollection<SystemCodeDetail> Gender = new();

        public ObservableRangeCollection<SystemCodeDetail> OwnHouseholdActivitiesAnswers = new();

        public ObservableRangeCollection<Regions> Regions = new();

        public ObservableRangeCollection<SystemCodeDetail> ParentResidence = new();

        public ObservableRangeCollection<SystemCodeDetail> PhoneNumberOwnership = new();

        public ObservableRangeCollection<SystemCodeDetail> MaritalStatus = new();

        public ObservableRangeCollection<RegistrationMember> MemberMother = new();

        public ObservableRangeCollection<SystemCodeDetail> Months = new();

        public ObservableRangeCollection<RegistrationMember> MemberFather = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanSchoolsAnswers = new();

        public ObservableRangeCollection<SystemCodeDetail> AgriculturalActivities = new();


        private bool hasIdentityType;

        private bool isMotherResident;

        private bool isFemale;

        private bool isOver5;

        private bool isFatherResident;

        private bool isICCDocumentType = false;

        private bool is10AndOver;

        private bool isOver16;

        private bool isNotOver5;

        private DateTime dateOfBirth;

        private readonly ErrorLoggerService _logger;

        private MasterName _selectedMasterPopup;


        public HouseholdRegistrationViewModel()
        {

            _validator = new RegistrationValidator();

            CaptureHouseholdStructurePhotoCommand = new Command(DoCaptureHouseholdStructurePhoto, () => MediaPicker.IsCaptureSupported);

           
        }

        public async Task InitializeAsync(int registrationId = 0)
        {
            IsBusy = true; // show loader


            IsEdit = false;

            if (registrationId > 0)
            {
                var household = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());

                if (!string.IsNullOrWhiteSpace(household?.PhoneNumber))
                {
                    household.PhoneNumber = NormalizePhone(household?.PhoneNumber);
                }

                if (!string.IsNullOrWhiteSpace(household?.OtherPhoneNumber))
                {
                    household.OtherPhoneNumber = NormalizePhone(household?.OtherPhoneNumber);

                    household.AlternativePhoneNumber = NormalizePhone(household?.OtherPhoneNumber);
                }

                if (household != null)
                {
                    Registration = household;

                    var qrData = new QRCodeViewModel
                    {
                        TrackingNo = Registration.TrackingNo,
                        SurveyFormId = Registration.UniqueId,
                        EnumeratorId = Convert.ToInt32(Registration.EnumeratorId),
                        Timestamp = DateTime.UtcNow
                    };


                    var payload = JsonSerializer.Serialize(qrData);
                    
                    Registration.SurveyFormQRCode = payload; //Encrypt(payload, Constants.EncryptionKey);

                    SurveyFormQRCode = payload;

                    IsEdit = Registration != null;

                    Registration = Registration != null ? Registration : new Registration
                    {
                        Id = registrationId,
                    };

                    Registration.CountryCode = "+252";
                }
            }
            else
            {
                Registration = new Registration
                {
                    UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString(),
                    CountryCode = "+252"
                };

                var qrData = new QRCodeViewModel
                {
                    TrackingNo = Registration.TrackingNo,
                    SurveyFormId = Registration.UniqueId,
                    EnumeratorId = Settings.EnumeratorId,
                    Timestamp = DateTime.UtcNow
                };

                var payload = JsonSerializer.Serialize(qrData);

                Registration.SurveyFormQRCode = payload;
                SurveyFormQRCode = payload;

                Member = new RegistrationMember();

                IsHouseholdRegistration = true;
            }

            // Now load enumerator + states/districts/communities
            var enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
            var allStates = await App.Database.GetTableRowsAsync<State>("State");

            foreach (var state in allStates)
                LoadedStates.Add(state);

            SelectedState = LoadedStates.FirstOrDefault(x => x.Id == enumerator.StateId);

            var allDistricts = await App.Database.GetTableRowsAsync<District>("District");
            foreach (var district in allDistricts)
                LoadedDistricts.Add(district);

            SelectedDistrict = Registration.DistrictId > 0 ? LoadedDistricts.FirstOrDefault(x => x.Id == Registration.DistrictId)  : LoadedDistricts.FirstOrDefault(x => x.Id == enumerator.DistrictId);


            var allcommunities = App.Database.GetTableRows<EnumerationAreaCommunity>("EnumerationAreaCommunity", "DistrictId", SelectedDistrict.Id.ToString());
            foreach (var communitydet in allcommunities)
            {
                LoadedCommunities.Add((EnumerationAreaCommunity)communitydet);
                if (Registration.CommunityId > 0)
                {
                    SelectedCommunity = LoadedCommunities.FirstOrDefault(x => x.Id == Registration.CommunityId) ?? null;
                }
            }

            var parentalAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("PR");
            foreach (var item in parentalAnswers)
            {
                item.Description = Translate(item.Description);
                LoadedParentResidenceOptions.Add((SystemCodeDetail)item);
            }


            var allRegions = await App.Database.GetTableRowsAsync<Regions>("Regions");
            foreach (var region in allRegions)
            {
                LoadRegions.Add((Regions)region);
                if (SelectedDistrict != null)
                {
                    SelectedRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedDistrict.RegionId) ?? null;
                }
                else
                {
                    if (Registration.DistrictId > 0)
                    {
                        SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Registration.DistrictId) ?? null;
                    }
                    else
                    {
                        SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == enumerator.DistrictId) ?? null;
                    }
                }
            }
            //LoadPhoneOwnership
            var phoneOwnership = await App.Database.SystemCodeDetailsGetByCodeAsync("PhoneOwnership");
            foreach (var item in phoneOwnership)
            {
                item.Description = Translate(item.Code);
                LoadedPhoneOwnership.Add((SystemCodeDetail)item);
            }

            var communitydurations = await App.Database.SystemCodeDetailsGetByCodeAsync("CommunityResidenceDuration");
            foreach (var item in communitydurations)
            {
                item.Description = Translate(item.Code);
                LoadedResidentialPeriod.Add((SystemCodeDetail)item);
            }

            foreach (var state in allStates)
            {

                LoadedAllStates.Add((State)state);
            }


            foreach (var region in allRegions)
            {
                LoadedAllRegions.Add((Regions)region);
            }


            foreach (var district in allDistricts)
            {
                LoadedAllDistricts.Add((District)district);
            }



            foreach (var state in allStates)
            {
                LoadedRelocationStates.Add((State)state);
            }


            foreach (var region in allRegions)
            {
                LoadedRelocationRegions.Add((Regions)region);
            }

            foreach (var district in allDistricts)
            {
                LoadedRelocationDistricts.Add((District)district);
            }


            //LoadIdentityOptions
            var IdenityOptions = await App.Database.SystemCodeDetailsGetByCodeAsync("IDType");
            foreach (var item in IdenityOptions)
            {
                item.Description = Translate(item.Code);
                LoadedIdentityOptions.Add((SystemCodeDetail)item);
            }


            //LoadBooleanOptions
            var bololeanAnswers = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in bololeanAnswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanAnswers.Add((SystemCodeDetail)item);
                LoadedBooleanOptions.Add((SystemCodeDetail)item);
                LoadedIsApplicantHead.Add((SystemCodeDetail)item);
                LoadedHouseholdResideInCommunity.Add((SystemCodeDetail)item);
            }

            if (Registration != null && Registration.Id > 0)
            {
                SelectedCommunity = LoadedCommunities.FirstOrDefault(x => x.CommunityId == Registration.CommunityId) ?? null;
                SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Registration.DistrictId) ?? null;
                SelectedEnumeratorRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedDistrict.RegionId) ?? null;
                SelectedEnumeratorState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.StateId) ?? null;
                SelectedState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorState.Id) ?? null;
                SelectedRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.Id) ?? null;
                SelectedAlternativePhoneOption = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Registration.HasAlternatePhoneId) ?? null;
                SelectedLossWomenDuringBirth = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Registration.WomanDiedDuringBirthId) ?? null;
                SelectedLossOfChildUnder5Years = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Registration.LostChildrenUnder5YearsId) ?? null;
                SelectedIsNomadicHousehold = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Registration.IsNomadicHouseholdId) ?? null;
                SelectedAdultsLocatedTogether = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Registration.AllAdultsLocatedTogetherId) ?? null;
                SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.AlternatePhoneOwnershipId) ?? null;
                SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Registration.PhoneOwnershipId) ?? null;
                SelectedResidesInCommunity = LoadedHouseholdResideInCommunity.FirstOrDefault(x => x.Id == Registration.ResideInCommunityId) ?? null;
                SelectedResidentialPeriod = LoadedResidentialPeriod.FirstOrDefault(x => x.Id == Registration.CommunityResidenceDurationId) ?? null;
                Registration.CountryCode = "+252";
                Registration.OtherCountryCode = "+252";
                HouseholdstructureImagePath = Registration.HouseholdStructurePhoto;

              
            }

            IsBusy = false; // hide loader
        }



        private SystemCodeDetail _selectedMemberFacialConsentNote;
        public SystemCodeDetail  SelectedMemberFacialConsentNote
        {
            get => _selectedMemberFacialConsentNote;
            set
            {
                if (this._selectedMemberFacialConsentNote == value) return;
                this._selectedMemberFacialConsentNote = value;
                if (_selectedMemberFacialConsentNote != null && _selectedMemberFacialConsentNote.Code == "No")
                {
                    IsMemberNotConsented = false;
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
                    IsMemberNotConsented = true;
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

        private string _surveyQrCode;
        public string SurveyFormQRCode
        {
            get => _surveyQrCode;
            set
            {
                if (this._surveyQrCode == value) return;
                this._surveyQrCode = value;
                this.OnPropertyChanged();
            }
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


        private SystemCodeDetail _selectedMulnutritioned;

        public SystemCodeDetail SelectedMulnutritioned
        {
            get => _selectedMulnutritioned;
            set
            {
                if (this._selectedMulnutritioned == value) return;
                this._selectedMulnutritioned = value;
                if (_selectedMulnutritioned != null && _selectedMulnutritioned.Code == "Yes")
                {
                    HasSufferedMalnutrition = _selectedMulnutritioned.Code == "Yes";
                }
                else
                {
                    HasSufferedMalnutrition = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedRelationShip;

        public SystemCodeDetail SelectedRelationship
        {
            get => _selectedRelationShip;
            set
            {
                if (this._selectedRelationShip == value) return;
                this._selectedRelationShip = value;
                this.OnPropertyChanged();
            }

        }


        private bool hasSufferedMulnutrition;
        public bool HasSufferedMalnutrition
        {
            get => hasSufferedMulnutrition;
            set { SetProperty(ref hasSufferedMulnutrition, value); }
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


        private bool isAgricultureActivity;
        public bool IsAgricultureActivity
        {
            get => isAgricultureActivity;
            set { SetProperty(ref isAgricultureActivity, value); }
        }
        private bool _otherTypeOfSector;

        public bool OtherTypeOfSector
        {
            get => _otherTypeOfSector;
            set => SetProperty(ref _otherTypeOfSector, value);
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedMemberWorkedOwnActivities
        {
            get => OwnHouseholdActivitiesAnswers;
            set => SetProperty(ref OwnHouseholdActivitiesAnswers, value);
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
        public bool _isworkingReasonRequired;
        public bool IsWorkingReasonRequired
        {
            get => _isworkingReasonRequired;
            set { SetProperty(ref _isworkingReasonRequired, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedAgriculturalActivities
        {
            get => AgriculturalActivities;
            set => SetProperty(ref AgriculturalActivities, value);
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

        private bool isEverAttendedSchool;
        public bool IsEverAttendedchool
        {
            get => isEverAttendedSchool;
            set { SetProperty(ref isEverAttendedSchool, value); }
        }


        private bool isAttendingSchool;
        public bool IsAttendingSchool
        {
            get => isAttendingSchool;
            set { SetProperty(ref isAttendingSchool, value); }
        }

        public bool IsOver16
        {
            get { return isOver16; }
            set { SetProperty(ref isOver16, value); }
        }

        private bool isEducationCheck;
        public bool IsEducationCheck
        {
            get => isEducationCheck;
            set => SetProperty(ref isEducationCheck, value);

        }

        private bool isHealthCheck;
        public bool IsHealthCheck
        {
            get => isHealthCheck;
            set => SetProperty(ref isHealthCheck, value);
        }

        private bool isEmploymentCheck;
        public bool IsEmploymentCheck
        {
            get => isEmploymentCheck;
            set => SetProperty(ref isEmploymentCheck, value);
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


                var relationship = App.Database.SystemCodeDetailsGetByCode("Relationship");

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
                    IsLactatingWoman = true;
                }
                else
                {
                    IsPreganantWoman = false;
                    IsLactatingWoman = false;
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

        private bool highestEducationalLevel;
        public bool IsHighestEducationalLevel
        {
            get => highestEducationalLevel;
            set { SetProperty(ref highestEducationalLevel, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanSchoolOptions
        {
            get => BooleanSchoolsAnswers;
            set => SetProperty(ref BooleanSchoolsAnswers, value);
        }

        public bool IsNotOver5
        {
            get => isNotOver5;
            set
            {
                if (SetProperty(ref isNotOver5, value)) ;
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedMonths
        {
            get => Months;
            set => SetProperty(ref Months, value);
        }


        private int memberAgeInMonths;
        public int MemberAgeInMonths
        {
            get => memberAgeInMonths;
            set
            {
                if (this.memberAgeInMonths == value) return;
                this.memberAgeInMonths = value;
                if (memberAgeInMonths != null && memberAgeInMonths > 0 && SelectedIsExactBirthDate.Code == "No")
                {
                    if (SelectedMonth != null && SelectedMonth.Code != "0")
                    {
                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // should be 1-12
                        int months = Convert.ToInt32(memberAgeInMonths);
                        var today = DateTime.Now.Date;
                        var correctDateOfBirth = today.AddMonths(-months);

                        int year = correctDateOfBirth.Year;
                        int day = 15;

                        // Validate that the day exists in the selected month
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth; // fallback to the last valid day of the month
                        }

                        DateOfBirth = new DateTime(year, selectedMonth, day);

                    }
                    else
                    {
                        var today = DateTime.Now.Date;
                        int months = Convert.ToInt32(memberAgeInMonths);
                        var correctDateOfBirth = today.AddMonths(-months);
                        int selectedMonth = correctDateOfBirth.Month;
                        int year = correctDateOfBirth.Year;
                        int day = 15;

                        // Validate that the day exists in the selected month
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth; // fallback to the last valid day of the month
                        }

                        DateOfBirth = new DateTime(year, selectedMonth, day);
                    }

                    Member.AgeInMonths = memberAgeInMonths;
                }

                this.OnPropertyChanged();
            }
        }
        private bool allowIPassportPhotoCapture;

        public bool AllowPassportPhotoCapture
        {
            get => allowIPassportPhotoCapture;
            set { SetProperty(ref allowIPassportPhotoCapture, value); }
        }
        public bool IsOver5
        {
            get { return isOver5; }
            set { SetProperty(ref isOver5, value); }
        }

        private bool isOver3;
        public bool IsOver3
        {
            get { return isOver3; }
            set { SetProperty(ref isOver3, value); }
        }



        private SystemCodeDetail _selectedMonth;

        public SystemCodeDetail SelectedMonth
        {
            get => _selectedMonth;
            set
            {
                if (this._selectedMonth == value) return;
                this._selectedMonth = value;
                if (_selectedMonth != null && _selectedMonth.Code != "0")
                {
                    var today = DateTime.Now.Date;

                    if (ActualAgeInYears > 0 && SelectedIsExactBirthDate.Code == "Yes")
                    {
                        var month = Convert.ToInt32(_selectedMonth.Code);
                        int year = today.Year;
                        if (month > today.Month)
                        {
                            year -= 1;
                        }

                        DateOfBirth = new DateTime(year - ActualAgeInYears, month, 15);
                    }

                    if (ActualAgeInYears < 1 && SelectedIsExactBirthDate.Code == "No")
                    {

                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // Month (1-12)
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        var dateOfBirth = new DateTime(year, selectedMonth, day);
                        DateOfBirth = dateOfBirth;
                        MemberAgeInMonths = CalculateAgeInMonths(dateOfBirth);

                    }

                    if (ActualAgeInYears > 0 && SelectedIsExactBirthDate.Code == "No")
                    {
                        int month = Convert.ToInt32(_selectedMonth.Code);
                        int currentYear = today.Year - ActualAgeInYears;

                        // Default to the 15th day
                        int day = 15;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (month > today.Month)
                        {
                            currentYear -= 1;
                        }

                        // Ensure day is valid for that month and year
                        int daysInMonth = DateTime.DaysInMonth(currentYear, month);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = new DateTime(currentYear, month, day);

                    }

                    MemberDoesntKnowMonthOfBirth = false;
                }
                else
                {
                    MemberDoesntKnowMonthOfBirth = true;

                    //Age should be 15/July//CHECK IF  age is > 0
                    if (ActualAgeInYears > 0)
                    {
                        var today = DateTime.Now.Date;
                        int currentYear = today.Year - ActualAgeInYears;
                        int day = 15;
                        int month = 7;
                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (month > today.Month)
                        {
                            currentYear -= 1;
                        }

                        // Ensure day is valid for that month and year
                        int daysInMonth = DateTime.DaysInMonth(currentYear, 7);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = new DateTime(currentYear, month, day);
                    }
                    else
                    {
                        if (MemberAgeInMonths > 0)
                        {

                            int months = Convert.ToInt32(memberAgeInMonths);
                            var today = DateTime.Now.Date;
                            var correctDateOfBirth = today.AddMonths(-months);
                            int selectedMonth = correctDateOfBirth.Month;
                            int year = correctDateOfBirth.Year;
                            int day = 15;

                            // If the selected month is *after* today's month, the date would be in the future,
                            // so we subtract a year to make sure it's in the past.
                            if (selectedMonth > today.Month)
                            {
                                year -= 1;
                            }

                            int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth; // fallback to the last valid day of the month
                            }

                            DateOfBirth = new DateTime(year, selectedMonth, day);
                        }
                    }
                }

                this.OnPropertyChanged();
            }
        }


        private int actualAgeInYears;
        public int ActualAgeInYears
        {
            get => actualAgeInYears;
            set
            {
                if (actualAgeInYears == value) return;

                actualAgeInYears = value;

                if (actualAgeInYears < 1)
                {
                    memberAgeInYears = actualAgeInYears;

                    var today = DateTime.Now.Date;
                    if (SelectedMonth != null && SelectedMonth.Code != "0" && SelectedIsExactBirthDate.Code == "No")
                    {
                        int selectedMonth = Convert.ToInt32(SelectedMonth.Code); // Month (1-12)
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        var dateOfBirth = new DateTime(year, selectedMonth, day);
                        DateOfBirth = dateOfBirth;
                        MemberAgeInMonths = CalculateAgeInMonths(dateOfBirth);

                    }

                    if (SelectedMonth != null && SelectedMonth.Code == "0" && SelectedIsExactBirthDate.Code == "No" && MemberAgeInMonths > 0)
                    {
                        MemberAgeInMonths = Convert.ToInt32(MemberAgeInMonths);
                        int months = Convert.ToInt32(MemberAgeInMonths);
                        int selectedMonth = today.Month;
                        var dateobirth = new DateTime(today.Year, selectedMonth, 15);
                        int year = today.Year;

                        // If the selected month is *after* today's month, the date would be in the future,
                        // so we subtract a year to make sure it's in the past.
                        if (selectedMonth > today.Month)
                        {
                            year -= 1;
                        }

                        int day = 15;
                        // Ensure day is valid in the selected month (in case the day changes later)
                        int daysInMonth = DateTime.DaysInMonth(year, selectedMonth);
                        if (day > daysInMonth)
                        {
                            day = daysInMonth;
                        }

                        DateOfBirth = today.AddMonths(-months);
                    }

                    IsAgeBelowOne = true;
                }
                else
                {

                    var today = DateTime.Now.Date;
                    if (actualAgeInYears > 0)
                    {
                        if (SelectedMonth != null && SelectedMonth.Code != "0" && SelectedIsExactBirthDate.Code == "No")
                        {
                            int selectedMonth = Convert.ToInt32(SelectedMonth.Code);
                            int years = Convert.ToInt32(actualAgeInYears);
                            int day = 15;

                            int birthYear = today.Year - years;

                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = new DateTime(birthYear, selectedMonth, day);
                        }
                        if (SelectedMonth != null && SelectedMonth.Code == "0" && SelectedIsExactBirthDate.Code == "No")
                        {
                            int selectedMonth = 7;
                            int years = Convert.ToInt32(actualAgeInYears);
                            int day = 15;

                            int birthYear = today.Year - years;

                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = new DateTime(birthYear, selectedMonth, day);
                        }
                        else
                        {
                            int years = Convert.ToInt32(actualAgeInYears);
                            int selectedMonth = today.Month;
                            int day = 15;
                            int birthYear = today.Year - years;
                            // If selected month is after the current month, subtract one more year
                            if (selectedMonth > today.Month)
                            {
                                birthYear -= 1;
                            }

                            // Ensure day is valid for the selected month and year
                            int daysInMonth = DateTime.DaysInMonth(birthYear, selectedMonth);
                            if (day > daysInMonth)
                            {
                                day = daysInMonth;
                            }

                            DateOfBirth = today.AddYears(-years);
                        }
                    }

                    // Check pregnancy conditions safely
                    if (actualAgeInYears > 12 && IsFemale && actualAgeInYears <= 49)
                    {
                        IsPreganantWoman = true;
                        IsLactatingWoman = true;
                    }
                    else
                    {
                        IsPreganantWoman = false;
                        IsLactatingWoman = false;
                    }


                    IsAgeBelowOne = false;
                }

                OnPropertyChanged();
            }
        }

        private static int CalculateAgeInMonths(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now) // Prevent future dates
                return 0;

            var today = DateTime.Today;

            int months = (today.Year - dateOfBirth.Year) * 12 + today.Month - dateOfBirth.Month;

            // Adjust if the current day is before the birth day
            if (today.Day < dateOfBirth.Day)
            {
                months--;
            }

            return Math.Max(0, months); // Ensure it's not negative
        }


        // calculate Age
        private static int CalculateAge(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Now) // Prevent future dates
                return 0;

            var today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;

            // Adjust if the birthday hasn't occurred this year
            if (dateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMaritalStatus
        {
            get => MaritalStatus;
            set => SetProperty(ref MaritalStatus, value);
        }


        private bool memberDoesntKnowMonthOfBirth;
        public bool MemberDoesntKnowMonthOfBirth
        {
            get => memberDoesntKnowMonthOfBirth;
            set
            {
                if (this.memberDoesntKnowMonthOfBirth == value) return;
                this.memberDoesntKnowMonthOfBirth = value;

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



        private int memberAgeInYears;
        public int MemberAgeInYears
        {
            get => memberAgeInYears;
            set
            {
                if (this.memberAgeInYears == value) return;
                this.memberAgeInYears = value;
                if (memberAgeInYears < 1)
                {
                    IsAgeBelowOne = true;
                }
                else
                {
                    IsAgeBelowOne = false;
                }
                this.OnPropertyChanged();
            }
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

                    if (Member.AgeInYears < 1)
                    {
                        IsAgeBelowOne = true;
                    }
                    else
                    {
                        IsAgeBelowOne = false;
                    }

                }
                else
                {
                    IsNotExactDateOfBirth = false;
                    IsExactDateOfBirth = true;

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
                if (_selectedPregnantLactatingMother != null && _selectedPregnantLactatingMother.Code == "Yes")
                {
                    NeedsPrenatalCare = IsNotOver5 = _selectedPregnantLactatingMother.Code == "Yes";
                }
                else
                {
                    NeedsPrenatalCare = IsNotOver5 = false;
                }
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedMemberCanRead;

        public SystemCodeDetail SelectedMemberCanRead
        {
            get => _selectedMemberCanRead;
            set
            {
                if (this._selectedMemberCanRead == value) return;
                this._selectedMemberCanRead = value;
                //if (this._selectedMemberCanRead != null && _selectedMemberCanRead.Code == "No")
                //{
                //    MemberCannotWrite = false;
                //}
                //else
                //{
                //    MemberCannotWrite = true;
                //}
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
                if (_selectedHasDisability != null && _selectedHasDisability.Code == "Yes")
                {
                    HasDisbality = true;
                }
                else
                {
                    HasDisbality = false;
                }

                this.OnPropertyChanged();
            }
        }

     
        private bool hasDisbality;
        public bool HasDisbality
        {
            get => hasDisbality;
            set { SetProperty(ref hasDisbality, value); }
        }


        private bool needsPrenatalCare;
        public bool NeedsPrenatalCare
        {
            get => needsPrenatalCare;
            set { SetProperty(ref needsPrenatalCare, value); }
        }
        private bool isAgeBelowOne;
        public bool IsAgeBelowOne
        {
            get => isAgeBelowOne;
            set { SetProperty(ref isAgeBelowOne, value); }
        }

        private bool isExactDateOfBirth;
        public bool IsExactDateOfBirth
        {
            get => isExactDateOfBirth;
            set { SetProperty(ref isExactDateOfBirth, value); }
        }
        private bool isNotExactDateOfBirth;
        public bool IsNotExactDateOfBirth
        {
            get => isNotExactDateOfBirth;
            set { SetProperty(ref isNotExactDateOfBirth, value); }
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

        private SystemCodeDetail _selectedWorkedinMonth;
        public SystemCodeDetail SelectedWorkedInMonth
        {
            get => _selectedWorkedinMonth;
            set
            {
                if (this._selectedWorkedinMonth == value) return;
                this._selectedWorkedinMonth = value;
                if (_selectedWorkedinMonth != null)
                {
                    if (_selectedWorkedinMonth.Description == "Yes")
                    {
                        HasWorked30Days = _selectedWorkedinMonth.Description == "Yes";
                        NotWorked30Days = false;
                    }
                    else
                    {
                        HasWorked30Days = false;
                        NotWorked30Days = true;
                    }
                }
                this.OnPropertyChanged();
            }
        }


        private bool notworked30Days;
        public bool NotWorked30Days
        {
            get => notworked30Days;
            set { SetProperty(ref notworked30Days, value); }
        }

        private bool hasworked30Days;
        public bool HasWorked30Days
        {
            get => hasworked30Days;
            set { SetProperty(ref hasworked30Days, value); }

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



        private SystemCodeDetail _selectedAvaillableInTwoWeeks;
        public SystemCodeDetail SelectedAvaillableInTwoWeeks
        {
            get => _selectedAvaillableInTwoWeeks;
            set
            {
                if (this._selectedAvaillableInTwoWeeks == value) return;
                this._selectedAvaillableInTwoWeeks = value;
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanOptions
        {
            get => BooleanOptions;
            set => SetProperty(ref BooleanOptions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedGender
        {
            get => Gender;
            set => SetProperty(ref Gender, value);
        }

        private SystemCodeDetail _selectedGender;

        public SystemCodeDetail SelectedGender
        {
            get => _selectedGender;
            set
            {
                if (this._selectedGender == value) return;
                this._selectedGender = value;
                if (_selectedGender != null && _selectedGender.Code == "Female")
                {
                    IsFemale = _selectedGender.Code == "Female";

                    if (IsOver12 && IsFemale && Is49YearsAndBelow)
                    {
                        IsPreganantWoman = true;
                        IsLactatingWoman = true;
                    }
                    else
                    {
                        IsLactatingWoman = false;
                        IsPreganantWoman = false;
                    }
                }
                else
                {
                    IsFemale = false;
                    IsPreganantWoman = false;
                    IsLactatingWoman = false;
                }
                this.OnPropertyChanged();
            }

        }

        private bool islactatingWoman;
        public bool IsLactatingWoman
        {
            get => islactatingWoman;
            set { SetProperty(ref islactatingWoman, value); }
        }


        private bool _isPregnantWoman;
        public bool IsPreganantWoman
        {
            get => _isPregnantWoman;
            set => SetProperty(ref _isPregnantWoman, value);
        }

        private bool is49YearsAndBelow;
        public bool Is49YearsAndBelow
        {
            get { return is49YearsAndBelow; }
            set { SetProperty(ref is49YearsAndBelow, value); }
        }


        private bool isOver12;
        public bool IsOver12
        {
            get { return isOver12; }
            set { SetProperty(ref isOver12, value); }
        }
        public bool IsFemale
        {
            get => isFemale;
            set { SetProperty(ref isFemale, value); }
        }

        private SystemCodeDetail _selectedIsFatherResident;

        public SystemCodeDetail SelectedIsFatherResident
        {
            get => _selectedIsFatherResident;
            set
            {
                if (this._selectedIsFatherResident == value) return;
                this._selectedIsFatherResident = value;
                if (_selectedIsFatherResident != null && _selectedIsFatherResident.Description == "Yes")
                {
                    IsFatherResident = _selectedIsFatherResident.Description == "Yes";
                }
                else
                {
                    IsFatherResident = false;
                }

                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<RegistrationMember> LoadedMemberFathers
        {
            get => MemberFather;
            set => SetProperty(ref MemberFather, value);
        }
        public bool IsFatherResident
        {
            get => isFatherResident;
            set { SetProperty(ref isFatherResident, value); }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedParentResidenceOptions
        {
            get => ParentResidence;
            set => SetProperty(ref ParentResidence, value);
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
                    IsMotherResident = false;
                    IsMotherNotResident = true;

                }
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<RegistrationMember> LoadedMemberMothers
        {
            get => MemberMother;
            set => SetProperty(ref MemberMother, value);
        }

        private RegistrationMember _selectedMemberMother;

        public RegistrationMember SelectedMemberMother
        {
            get => _selectedMemberMother;
            set
            {
                if (this._selectedMemberMother == value) return;
                this._selectedMemberMother = value;
                this.OnPropertyChanged();
            }
        }
        public bool IsMotherResident
        {
            get => isMotherResident;
            set { SetProperty(ref isMotherResident, value); }
        }


        public bool _isMotherNotResident;
        public bool IsMotherNotResident
        {
            get => _isMotherNotResident;
            set { SetProperty(ref _isMotherNotResident, value); }
        }


        public ICommand CountrySelectedCommand { get; }

        [RelayCommand]
        private async Task ShowPopup()
        {
            try
            {
                if (SelectedMasterPopup != null)
                {
                    var popup = new ChooseCountryPopup(SelectedMasterPopup)
                    {
                        CountrySelectedCommand = CountrySelectedCommand
                    };

                    // Open the popup
                    await MopupService.Instance.PushAsync(popup);
                }
                else
                {
                    // Perform any post-popup actions here
                    await MopupService.Instance.PopAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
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



        private bool isMemberConsentReasonsOther = false;
        public bool IsMemberConsentReasonsOther
        {
            get => isMemberConsentReasonsOther;
            set { SetProperty(ref isMemberConsentReasonsOther, value); }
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

        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }

        public ObservableRangeCollection<SystemCodeDetail> LoadedResidentialPeriod
        {
            get => residentialPeriod;
            set => SetProperty(ref residentialPeriod, value);
        }

        public ObservableRangeCollection<MasterName> LoadedSuggestedNames
        {
            get => suggestedNames;
            set => SetProperty(ref suggestedNames, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdResideInCommunity
        {
            get => residesInCommmunity;
            set => SetProperty(ref residesInCommmunity, value);
        }

        public ObservableRangeCollection<State> LoadedAllStates
        {
            get { return States; }
            set => SetProperty(ref States, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanAnswers
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }

        public ObservableRangeCollection<Regions> LoadedAllRegions
        {
            get { return Regions; }
            set => SetProperty(ref Regions, value);
        }


        public ObservableRangeCollection<District> LoadedAllDistricts
        {
            get => Districts;
            set => SetProperty(ref Districts, value);
        }



        public ObservableRangeCollection<State> LoadedRelocationStates
        {
            get { return States; }
            set => SetProperty(ref States, value);
        }

        public ObservableRangeCollection<Regions> LoadedRelocationRegions
        {
            get { return Regions; }
            set => SetProperty(ref Regions, value);
        }


        public ObservableRangeCollection<District> LoadedRelocationDistricts
        {
            get => Districts;
            set => SetProperty(ref Districts, value);
        }


        private Country _selectedCountry;
        public Country SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                if (this._selectedCountry == value) return;
                this._selectedCountry = value;
                this.OnPropertyChanged();
            }
        }

        private readonly RegistrationValidator _validator;


        private readonly RegistrationMemberValidator _membervalidator;
      

        public ObservableRangeCollection<Regions> LoadRegions
        {
            get { return Regions; }
            set => SetProperty(ref Regions, value);
        }

        public ObservableRangeCollection<State> LoadedStates
        {
            get { return States; }
            set => SetProperty(ref States, value);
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

      
        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityOptions
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }

        public ObservableRangeCollection<District> LoadedDistricts
        {
            get => Districts;
            set => SetProperty(ref Districts, value);
        }



        public ObservableRangeCollection<Village> LoadedVillages
        {
            get => Villages;
            set => SetProperty(ref Villages, value);
        }

        public ObservableRangeCollection<EnumerationAreaCommunity> LoadedCommunities
        {
            get => Communities;
            set => SetProperty(ref Communities, value);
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
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "Passport")
                {
                    IsPassportNoType = true;
                    IsDrivingLicenseType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "DL")
                {
                    IsDrivingLicenseType = true;
                    IsPassportNoType = false;
                    IsBirthCertificateType = false;
                    IsNationalIdCertificateType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
                }

                if (_selectedIdenityType != null && _selectedIdenityType.Code == "BirthCertificate")
                {
                    IsBirthCertificateType = true;
                    IsPassportNoType = false;
                    IsDrivingLicenseType = false;
                    IsNationalIdCertificateType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = true;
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
                    IsBirthCertificateType = false;
                    IsDrivingLicenseType = false;
                    IsNationalIdCertificateType = false;
                    IsPassportNoType = false;
                    IsNationalIdType = false;
                    AllowIdentityPhotoCapture = false;
                }

                this.OnPropertyChanged();
            }
        }

        public bool _isNationalIdCertificateType;
        public bool IsNationalIdCertificateType
        {
            get => _isNationalIdCertificateType;
            set { SetProperty(ref _isNationalIdCertificateType, value); }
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
                    IsHouseholdHead = _selectedIsApplicantHead.Code == "Yes";
                }
                else
                {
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
                }
                else
                {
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
        private EnumerationAreaCommunity _selectedCommunity;
        public EnumerationAreaCommunity SelectedCommunity
        {
            get => _selectedCommunity;
            set
            {
                if (this._selectedCommunity == value) return;
                this._selectedCommunity = value;
                this.OnPropertyChanged();
            }
        }

        private State _selectedState;
        public State SelectedState
        {
            get => _selectedState;
            set
            {
                if (this._selectedState == value) return;
                this._selectedState = value;
                if (_selectedState != null)
                {
                    LoadRegions.Clear();
                    var allRegions = App.Database.GetTableRows<Regions>("Regions").Where(c => c.StateId == _selectedState.Id).ToList();
                    if (allRegions != null)
                    {
                        LoadRegions.AddRange(allRegions);
                    }
                }
                this.OnPropertyChanged();
            }
        }

        private Regions _selectedRegion;
        public Regions SelectedRegion
        {
            get => _selectedRegion;
            set
            {
                if (this._selectedRegion == value) return;
                this._selectedRegion = value;
                if (_selectedRegion != null)
                {
                    var alldistricts = App.Database.GetTableRows<District>("District").Where(c => c.RegionId == _selectedRegion.Id).ToList();
                    if (alldistricts != null)
                    {
                        LoadedDistricts.Clear();
                        LoadedDistricts.AddRange(alldistricts);
                        if (Registration.DistrictId > 0)
                        {
                            SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Registration.DistrictId) ?? null;
                        }
                    }
                }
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

                if (_selectedAlternativePhoneOption != null && _selectedAlternativePhoneOption.Code == "Yes")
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


        private SystemCodeDetail _selectedHasAlternatePhoneNumber;
        public SystemCodeDetail SelectedHasAlternatePhoneNumber
        {
            get => _selectedHasAlternatePhoneNumber;
            set
            {
                if (this._selectedHasAlternatePhoneNumber == value) return;
                this._selectedHasAlternatePhoneNumber = value;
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
        public bool isNotCommunityResident;
        public bool IsNotCommunityResident
        {
            get => isNotCommunityResident;
            set { SetProperty(ref isNotCommunityResident, value); }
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


                if (_selectedResidesInCommunity != null && _selectedResidesInCommunity.Code == "Yes")
                {

                    IsCommunityResident = true;
                    IsNotCommunityResident = false;
                }
                else
                {
                    IsCommunityResident = false;
                    IsNotCommunityResident = true;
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
                if (_selectedLossWomenDuringBirth != null && _selectedLossWomenDuringBirth.Code == "Yes")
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

        private SystemCodeDetail _selectedHouseholdHeadIsRespondent;
        public SystemCodeDetail SelectedHouseholdHeadIsRespondent
        {
            get => _selectedHouseholdHeadIsRespondent;
            set
            {
                if (this._selectedHouseholdHeadIsRespondent == value) return;
                this._selectedHouseholdHeadIsRespondent = value;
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

        private SystemCodeDetail _selectedIsNomadicHousehold;
        public SystemCodeDetail SelectedIsNomadicHousehold
        {
            get => _selectedIsNomadicHousehold;
            set
            {
                if (this._selectedIsNomadicHousehold == value) return;
                this._selectedIsNomadicHousehold = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedAdultsLocatedTogether;
        public SystemCodeDetail  SelectedAdultsLocatedTogether
        {
            get => _selectedAdultsLocatedTogether;
            set
            {
                if (this._selectedAdultsLocatedTogether == value) return;
                this._selectedAdultsLocatedTogether = value;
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

        private RegistrationMember _selectedMemberFather;

        public RegistrationMember SelectedMemberFather
        {
            get => _selectedMemberFather;
            set
            {
                if (this._selectedMemberFather == value) return;
                this._selectedMemberFather = value;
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


        [RelayCommand]
        private async Task SaveHouseHold()
        {
            try
            {
                IsBusy = true;

                Message = AppResources.Validating;

                var reg = this.Registration;

                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                var residencebooleanyes = App.Database.SystemCodeDetailGetByCode("PR", "Yes");

                var errorMessage = string.Empty;


                //any name should not match with one step next or one step previous name.
                var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");

                if (SelectedResidesInCommunity != null)
                {
                    reg.ResideInCommunityId = SelectedResidesInCommunity.Id;
                    if (SelectedResidesInCommunity.Code == "Yes")
                    {
                        if (SelectedResidentialPeriod != null)
                        {
                            reg.CommunityResidenceDurationId = SelectedResidentialPeriod.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.ResidentialPeriod + "\n";
                        }

                        if (SelectedAdultsLocatedTogether != null)
                        {

                            reg.AllAdultsLocatedTogetherId = SelectedAdultsLocatedTogether.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.IsNomadicHouseholdLocatedTogether + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.ResidesinCommunity + "\n";
                }

                if (SelectedResidesInCommunity != null && SelectedResidesInCommunity.Code == "No")
                {
                    if (SelectedIsNomadicHousehold != null)
                    {
                        reg.IsNomadicHouseholdId = SelectedIsNomadicHousehold.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.IsNomadicHousehold + "\n";
                    }
                }

                if (SelectedPhoneOwnership != null)
                {
                    reg.PhoneOwnershipId = SelectedPhoneOwnership.Id;
                }
                else
                {
                    errorMessage += AppResources.HouseholdPhoneNumberOwnership + "\n";
                }

                if (SelectedAlternativePhoneOption != null)
                {
                    reg.HasAlternatePhoneId = SelectedAlternativePhoneOption.Id;

                    if(SelectedAlternativePhoneOption.Code=="Yes")
                    {
                        if (SelectedOtherPhoneOwnership != null)
                        {
                            reg.AlternatePhoneOwnershipId = SelectedOtherPhoneOwnership.Id;

                            if (string.IsNullOrEmpty(reg.AlternativePhoneNumber))
                            {
                                errorMessage += AppResources.AlternatePhoneNumber + "\n";
                            }
                        }
                        else
                        {
                            errorMessage += AppResources.OtherPhoneNumberHousehold + "\n";
                        }

                    }
                    else
                    {
                        reg.AlternativePhoneNumber = string.Empty;
                    }
                }
                else
                {
                    errorMessage += AppResources.HouseholdAlternatePhoneNumber + "\n";
                }


                if (string.IsNullOrEmpty(reg.Address))
                {
                    errorMessage += AppResources.Address + "\n " ;
                }
             
                if (reg.NumberOfHouseholdMembers > 25)
                {
                    errorMessage += AppResources.NumberofHouseholdNumbers + "\n ";
                }

                if (SelectedState != null)
                {
                    reg.StateId = SelectedState.Id;
                }
                else
                {
                    errorMessage += AppResources.State;
                }
                if (SelectedRegion != null)
                {
                    reg.RegionId = SelectedRegion.Id;
                }
                else
                {
                    errorMessage += AppResources.RegionName;
                }

                if (SelectedDistrict != null)
                {
                    reg.DistrictId = SelectedDistrict.Id;
                }
                else
                {
                    errorMessage += AppResources.DistrictId;
                }
                if (SelectedCommunity != null)
                {
                    reg.CommunityId = SelectedCommunity.CommunityId;
                }
                else
                {
                    errorMessage += AppResources.Community;
                }

                if (SelectedLossOfChildUnder5Years != null)
                {
                    reg.LostChildrenUnder5YearsId = SelectedLossOfChildUnder5Years.Id;
                }
                else
                {
                    errorMessage += AppResources.ExperiencedLossOfChild;
                }


                if (SelectedLossOfChildUnder5Years != null)
                {
                    reg.LostChildrenUnder5YearsId = SelectedLossOfChildUnder5Years.Id;

                    if (SelectedLossOfChildUnder5Years.Code == "Yes" &&  (reg.NumberOfChildrenDied ?? 0) < 1)
                    {
                        errorMessage += AppResources.NumberofChildrenDied; 
                    }
                    if (SelectedLossOfChildUnder5Years.Code == "Yes" && reg.NumberOfChildrenDied > 24 )
                    {
                        errorMessage += AppResources.MaximumAllowedChildren +"\n ";
                    }
                }
                else
                {
                    errorMessage += AppResources.ExperiencedLossOfChild + "\n ";
                }

                if (SelectedLossWomenDuringBirth != null)
                {
                    reg.WomanDiedDuringBirthId = SelectedLossWomenDuringBirth.Id;

                    if (SelectedLossWomenDuringBirth.Code == "Yes" && (reg.NumberOfWomenDied ?? 0) < 1)
                    {
                        errorMessage += AppResources.WomanDiedDuringCHildBirth;
                    }

                    if (SelectedLossWomenDuringBirth.Code == "Yes" && reg.NumberOfWomenDied > 24)
                    {
                        errorMessage += AppResources.MaximumWomenNumber + "\n ";
                    }
                    
                }
                else
                {
                    errorMessage += AppResources.NumberofWomenWhoDied;
                }

                if (reg.NumberOfHouseholdMembers == null || reg.NumberOfHouseholdMembers < 1 )
                {
                    errorMessage += AppResources.NumberofHouseholdMembers;
                }


                var ongoingregistrations = App.Database.SystemCodeDetailGetByCode("HRS", "Pending");
                var logggedInEnumerator = App.Database.GetTableRow<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
                if (logggedInEnumerator.EnumerationAreaId > 0)
                {
                    reg.EnumerationAreaId = logggedInEnumerator.EnumerationAreaId;
                }
                else
                {
                    errorMessage += AppResources.MissingEnumeratorArea + "\n";
                }
                if (logggedInEnumerator.RegistrationPlanId > 0)
                {
                    reg.RegistrationPlanId = logggedInEnumerator.RegistrationPlanId;
                }
                else
                {
                    errorMessage += AppResources.MissingregistrationPlan + "\n";
                }

                var mainNorm = NormalizePhone(reg.PhoneNumber);
                if (string.IsNullOrWhiteSpace(mainNorm))
                {
                    errorMessage += AppResources.HouseholdTelephoneNumber + "\n";
                }
                else if (mainNorm.Length != 9 || !mainNorm.All(char.IsDigit))
                {
                    errorMessage += AppResources.MobilePhoneNumberLength + "\n";
                }

                var altNorm = NormalizePhone(reg.AlternativePhoneNumber);
                if (!string.IsNullOrWhiteSpace(altNorm))
                {
                    if (altNorm.Length != 9 || !altNorm.All(char.IsDigit))
                    {
                        errorMessage += AppResources.AlternatePhoneNumberLength + "\n";
                    }
                    else
                    {
                        if (mainNorm != null && mainNorm == altNorm)
                            errorMessage += AppResources.MainPhoneNumberSameAsAlternate + "\n";
                    }
                }



                if (errorMessage == "")
                {
                    // Show loading while GPS is being fetched
                    UserDialogs.Instance.ShowLoading(AppResources.DetectingCoordinates, MaskType.Black);

                    // try to get location
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    var location = await Geolocation.GetLocationAsync(request);

                    // Always hide loading when done
                    UserDialogs.Instance.HideLoading();

                    if (location == null)
                    {
                        await App.Current.MainPage.DisplayAlert(AppResources.LocationError, AppResources.UnabletoFetchLocations, AppResources.OK);
                        return;
                    }

                    if (location.IsFromMockProvider)
                    {
                        await App.Current.MainPage.DisplayAlert(Constants.LocationMockError, AppResources.LocationPermissionDescription, AppResources.OK);
                        return;
                    }

                    reg.IsActive = true;
                    reg.StatusId = ongoingregistrations.Id;
                    reg.HouseholdStructurePhoto = HouseholdstructureImagePath; //App Photo Details
                    reg.EnumeratorId = logggedInEnumerator.Id;
                    reg.EnumerationAreaId = logggedInEnumerator.EnumerationAreaId;
                    reg.RegistrationPlanId = logggedInEnumerator.RegistrationPlanId;
                    reg.StartTime = DateTime.UtcNow;
                    reg.RegistrationStartTime = DateTime.UtcNow;
                    reg.SurveyDate = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
                    reg.SurveyConsentedId = 0;
                    reg.OtherPhoneNumber = ToFullPhone(reg.OtherPhoneNumber);    
                    reg.PhoneNumber = ToFullPhone(reg.PhoneNumber);

                    if (IsHouseholdRegistration)
                    {
                        reg.TypeId = 1;
                    }
                
                    try
                    {
                        if (Registration != null && Registration.Id < 1)
                        {
                            //GPS Coordinates can only be added during initial registration
                            reg.GpsLatitude = Convert.ToString(location.Latitude);
                            reg.GpsLongitude = Convert.ToString(location.Longitude);
                            reg.GpsAltitude = Convert.ToString(location.Altitude);
                            reg.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                            reg.ActivateHouseholdMembers = true;
                            reg.ActivateDisplacement = true;

                            //Save the Household Data
                            await App.Database.CreateAsync(reg);

                            var enumeratorStatistics = App.Database.GetTableRow<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "HouseholdUniqueId", reg.UniqueId.ToString());
                            //Save Enumerator Statistics
                            if (enumeratorStatistics != null)
                            {
                                enumeratorStatistics.CreatedOn = DateTime.UtcNow;
                                enumeratorStatistics.HouseholdSize = (int)reg.NumberOfHouseholdMembers;
                                await App.Database.UpdateAsync(enumeratorStatistics);
                            }
                            else
                            {
                                enumeratorStatistics = new EnumeratorHouseholdsStatistic
                                {
                                    EnumeratorId = logggedInEnumerator.Id,
                                    EnumerationAreaId = logggedInEnumerator.EnumerationAreaId,
                                    HouseholdSize = (int)reg.NumberOfHouseholdMembers,
                                    HouseholdUniqueId = reg.UniqueId,
                                    CreatedOn = DateTime.UtcNow
                                };
                                await App.Database.CreateAsync(enumeratorStatistics);
                            }

                            HouseholdDataSaved = true;
                            IsBusy = false;

                            var toast = Toast.Make(AppResources.HouseholdAdded, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                            await toast.Show();
                           await Shell.Current.GoToAsync($"{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Registration.Id}");
                            
                           
                        }
                        else
                        {
                            IsBusy = false;
                            reg.ActivateHouseholdMembers = true;
                            reg.ActivateDisplacement = true;
                            await App.Database.UpdateAsync(reg);

                            var enumeratorStatistics = App.Database.GetTableRow<EnumeratorHouseholdsStatistic>("EnumeratorHouseholdsStatistic", "HouseholdUniqueId", reg.UniqueId.ToString());
                            //Save Enumerator Statistics
                            if (enumeratorStatistics != null)
                            {
                                enumeratorStatistics.CreatedOn = DateTime.UtcNow;
                                enumeratorStatistics.HouseholdSize = (int)reg.NumberOfHouseholdMembers;
                                await App.Database.UpdateAsync(enumeratorStatistics);
                            }
                            else
                            {
                                enumeratorStatistics = new EnumeratorHouseholdsStatistic
                                {
                                    EnumeratorId = logggedInEnumerator.Id,
                                    EnumerationAreaId = logggedInEnumerator.EnumerationAreaId,
                                    HouseholdUniqueId = reg.UniqueId,
                                    HouseholdSize = (int)reg.NumberOfHouseholdMembers,
                                    CreatedOn = DateTime.UtcNow
                                };
                                await App.Database.CreateAsync(enumeratorStatistics);
                            }


                                IsBusy = false;
                                await App.Current.MainPage.DisplayAlert(
                                title: AppResources.Success,
                                message: AppResources.HouseholdDetailsUpdated,
                                AppResources.OK);

                                var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                                await toast.Show();

                                await Shell.Current.GoToAsync($"{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Registration.Id}");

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
                        ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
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
        private string? NormalizePhone(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            // Remove non-digits (spaces, +, -, parentheses, etc.)
            var digits = new string(input.Where(char.IsDigit).ToArray());

            // If it begins with 252, strip it once
            if (digits.StartsWith("252"))
                digits = digits.Substring(3);

            return digits;
        }

        private string? ToFullPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var digits = new string(normalized.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("252"))
                return digits;

            return $"252{digits}";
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
    }
}