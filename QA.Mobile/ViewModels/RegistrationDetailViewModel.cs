
using Acr.UserDialogs;
using Android.Graphics;
using AutoMapper.Execution;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Java.Lang.Reflect;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Models;
using QA.Mobile.Translations;
using QA.Mobile.Views;

namespace QA.Mobile.ViewModels
{
    [QueryProperty(nameof(HouseholdId), nameof(HouseholdId))]
    public partial class RegistrationDetailViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<District> Districts = new();
        private ObservableRangeCollection<RegistrationMember> _householdMemberRegistrations = new();
        public ObservableRangeCollection<SystemCodeDetail> allDurableGoods = new();
        public ObservableRangeCollection<SystemCodeDetail> allLivestocks = new();
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _sourcesofIncome = new ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>>();
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _allMonthsAway = new ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>>();
        public ObservableRangeCollection<RegistrationMember> HouseholdMembersWithFingerPrints { get; } = new ObservableRangeCollection<RegistrationMember>();
        public ObservableRangeCollection<RegistrationMember> HouseholdMembers { get; } = new ObservableRangeCollection<RegistrationMember>();
        public ObservableRangeCollection<Community> Communities = new ObservableRangeCollection<Community>();
        public ObservableRangeCollection<RegistrationCentres> RegistrationCentres = new ObservableRangeCollection<RegistrationCentres>();
        public ObservableRangeCollection<State> States = new ObservableRangeCollection<State>();
        public ObservableRangeCollection<Village> Villages = new ObservableRangeCollection<Village>();
        public ObservableRangeCollection<Regions> Regions = new ObservableRangeCollection<Regions>();
        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<RegistrationPeriod> RegistrationPeriods = new ObservableRangeCollection<RegistrationPeriod>();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantHead = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HouseOwnerShip = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HouseType = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsIDHousehold = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsLivingInIDCamp = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsNonLivingInIDCamp = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMoved = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsToiletShared = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdReturnee = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> WaterSource = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> ElectricitySource = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> EnergySource = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HasToiletFacility = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> ToiletId = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HasLandAccess = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> LandOwnershipId = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> UnitOfMeasure = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HasNonAgricultruralLand = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HasRealEstate = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> PhoneNumberOwnership = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> FacilityTravelTime = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> PrimarySchoolNearby = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> RoofTypes = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> FloorTypes = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> HouseholdRaiseLivestock = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMemberFishing = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> NonAgricultureUnitOfMeasure = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsNomadHousehold = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> QuranicPrimarySchoolNearby = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> ClinicFrequency = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantMemberOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> ApplicantRelationshipOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> residesInCommmunity = new();
        public ObservableRangeCollection<SystemCodeDetail> residentialPeriod = new();
        public ObservableRangeCollection<HouseholdApprovalEntry> RejectionReasonsOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> RejectionReasons = new();

        public RegistrationDetailViewModel()
        {

        }
        public async Task InitializeAsync(int id = 0)
        {
            IsBusy = true; // show loader
            OnAppearing();

            // Household
            var householddetails = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", id.ToString());

            if (householddetails == null)
                return;


            if (householddetails != null)
            {


                if (!string.IsNullOrWhiteSpace(householddetails?.PhoneNumber))
                {
                    householddetails.PhoneNumber = NormalizePhone(householddetails?.PhoneNumber);
                }

                if (!string.IsNullOrWhiteSpace(householddetails?.OtherPhoneNumber))
                {
                    householddetails.OtherPhoneNumber = NormalizePhone(householddetails?.OtherPhoneNumber);
                }
                Household = householddetails;
            }
        
            // Status codes
            var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "RPR");
            var incorrectRejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
            var incompleteRejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");
            var awaitingReview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");

            IsRejected = Household.StatusId == rejected?.Id ||  Household.StatusId == incorrectRejected?.Id ||  Household.StatusId == incompleteRejected?.Id;

            RegistrationCompleted = Household.StatusId == awaitingReview?.Id;
            IsConsentGranted = Household.SurveyConsentedId != 0;
            IsConsentPending = Household.SurveyConsentedId == 0 || IsRejected;

            // Load rejection reasons
            var responses = await App.Database.SystemCodeDetailsGetByCodeAsync("EHHR");
            if (responses?.Any() == true)
                LoadedRejectionReasons.AddRange(responses);

            var rejectionReasons = await App.Database.GetTableRowsAsync<HouseholdApprovalEntry>("HouseholdApprovalEntry", "HouseholdId", id.ToString());

            if (rejectionReasons.Any())
            {
                int index = 0;
                foreach (var item in rejectionReasons.Distinct())
                {
                    item.RejectionReason = await App.Database.SystemCodeDetailGetByIdAsync(item.RejectionReasonId);
                    item.RejectionReason.Description = $"({index + 1}) {item.RejectionReason.Description}";
                    index++;

                  
                    //initialized only once
                    if (item.LoadedRejectionReasons == null)
                        item.LoadedRejectionReasons = new ObservableCollection<SystemCodeDetail>();

                    item.LoadedRejectionReasons.Clear();
                    foreach (var reason in LoadedRejectionReasons)
                        item.LoadedRejectionReasons.Add(reason);

                    // default selection
                    item.SelectedReason = item.LoadedRejectionReasons.FirstOrDefault(x => x.Id == item.RejectionResponseId);

                    LoadedRejectionReasonsOptions.Add(item);
                }
            }

            // Communities
            var allCommunities = await App.Database.GetTableRowsAsync<Community>("Community");
            LoadedCommunities.AddRange(allCommunities);

            var service = await App.Database.GetTableRowAsync<HouseholdService>("HouseholdService", "HouseholdId", id.ToString());
            if (service != null)
            {
                IsCompleteHousehold = true;
                IsHouseholdServiceProvided = true;
                HouseholdService = service;
            }

            // Enumerator
            var enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
            var allStates = (await App.Database.GetTableRowsAsync<State>("State")).Distinct();
            LoadedStates.AddRange(allStates);

            SelectedState = LoadedStates.FirstOrDefault(x => x.Id == enumerator?.StateId);

            // Districts
            var allDistricts = await App.Database.GetTableRowsAsync<District>("District");
            LoadedDistricts.AddRange(allDistricts);
            SelectedDistrict = Household.DistrictId > 0 ? LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) : LoadedDistricts.FirstOrDefault(x => x.Id == enumerator?.DistrictId);

            // Regions
            var allRegions = await App.Database.GetTableRowsAsync<Regions>("Regions");
            LoadRegions.AddRange(allRegions);
            SelectedRegion = SelectedDistrict != null ? LoadRegions.FirstOrDefault(x => x.Id == SelectedDistrict.RegionId): null;

            // Lookup lists
            var identityOptions = await App.Database.SystemCodeDetailsGetByCodeAsync("IDType");
            foreach (var item in identityOptions)
            {
                item.Description = Translate(item.Code);
                LoadedIdentityOptions.Add(item);
            }

            var applicantOptions = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in applicantOptions)
            {
                item.Description = Translate(item.Code);
                LoadedIsApplicantMemeberOptions.Add(item);
                LoadedIsApplicantHead.Add(item);
                LoadedHouseholdResideInCommunity.Add(item);
            }

            var communitydurations = App.Database.SystemCodeDetailsGetByCode("CommunityResidenceDuration");
            foreach (var item in communitydurations)
            {
                item.Description = Translate(item.Code);
                LoadedResidentialPeriod.Add(item);
            }

            var phoneOwnership = App.Database.SystemCodeDetailsGetByCode("PhoneOwnership");
            foreach (var item in phoneOwnership)
            {
                item.Description = Translate(item.Code);
                LoadedPhoneOwnership.Add(item);
            }

            // Selections from Household
            if (Household != null)
            {

                SelectedCommunity = LoadedCommunities.FirstOrDefault(x => x.Id == Household.CommunityId) ?? null;
                SelectedIsApplicantHead = LoadedIsApplicantHead.FirstOrDefault(x => x.Id == Household.IsApplicantHeadId) ?? null;
                SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Household.PhoneOwnershipId) ?? null;
                SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) ?? null;
                SelectedEnumeratorRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedDistrict.RegionId) ?? null;
                SelectedEnumeratorState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.StateId) ?? null;
                SelectedState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorState.Id) ?? null;
                SelectedRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.Id) ?? null;
                SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Household.AlternatePhoneOwnershipId) ?? null;
                SelectedApplicantmember = LoadedIsApplicantMemeberOptions.FirstOrDefault(x => x.Id == Household.IsApplicantHHMemberId) ?? null;
                SelectedAlternativePhoneOption = LoadedIsApplicantHead.FirstOrDefault(x => x.Id == Household.HasAlternatePhoneId) ?? null;
                SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Household.AlternatePhoneOwnershipId) ?? null;
                SelectedResidesInCommunity = LoadedHouseholdResideInCommunity.FirstOrDefault(x => x.Id == Household.ResideInCommunityId) ?? null;
                SelectedResidentialPeriod = LoadedResidentialPeriod.FirstOrDefault(x => x.Id == Household.CommunityResidenceDurationId) ?? null;

                IsHouseholdDisplacementActive = Household.ActivateDisplacement;
                IsHouseholdHousingActive = Household.ActivateHouseholdHousing;
                IsHouseholdSourceOfIncomeActive = Household.ActivateSourceOfIncome;
                IsHouseholdAssetsActive = Household.ActivateHouseholdAssets;
                IsHouseholdServiceActive = Household.ActivateHouseholdService;
                IsHouseholdApplicantActive = Household.ActivateHouseholdRespondent;
                IsHouseholdMembersBiometricsActive = Household.ActivateHouseholdFingerprints;

                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
                var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    IdentificationImagePath = householdhead.IdentificationPhoto;
                    HouseholdMember = householdhead;
                    SelectedIdenityType = LoadedIdentityOptions.FirstOrDefault(x => x.Id == householdhead.IdentityTypeId) ?? null;
                    IsHouseholdHeadProvided = true;
                }
                else
                {
                    HouseholdMember = new RegistrationMember();
                }

                if (Household.SurveyConsentedId < 1)
                {
                    //Survey Form QR Code
                    var qrData = new QRCodeViewModel
                    {
                        TrackingNo = Household.TrackingNo,
                        SurveyFormId = Household.UniqueId,
                        EnumeratorId = Convert.ToInt32(Household.EnumeratorId),
                        Timestamp = DateTime.UtcNow
                    };

                    var payload = JsonSerializer.Serialize(qrData);

                    Household.SurveyFormQRCode = payload;
                    //Encrypt(payload, Constants.EncryptionKey);
                }

                IsHouseholdinformationProvided = Household.PhoneOwnershipId != null;
            }

            // Finally set flags
            await SetProvidedHouseholdinformation();

            IsBusy = false; // hide loader
        }
        private string? NormalizePhone(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("252"))
                digits = digits.Substring(3);

            return digits;
        }

        private string? ToFullPhone(string? normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return null;

            var digits = new string(normalized.Where(char.IsDigit).ToArray());

            // If it's already 12 digits (e.g., 252xxxxxxxxx), return as is
            if (digits.Length == 12 && digits.StartsWith("252"))
                return digits;

            // If it's 9 digits (e.g., 6xxxxxxxx), prefix with 252
            if (digits.Length == 9)
                return $"252{digits}";

            // Otherwise, return as is (invalid or unexpected length)
            return digits;
        }
        public async Task SetProvidedHouseholdinformation()
        {

            //Check number of members
            var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
            var listofmembers = members.Where(x => x.StatusId == null).ToList().Count();
            if (members != null && (members.Count != Household.NumberOfHouseholdMembers || listofmembers > 0))
            {
                IsHouseholdMembersProvided = false;
            }
            else
            {
                IsHouseholdMembersProvided = true;
            }


            IsHouseholdApplicantProvided = Household.HouseholdApplicantProvided;

            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
             var householdhead = members.Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
            if (householdhead != null)
            {
                IsHouseholdHeadProvided = true;
            }

            //Provided Household Characteristic
            var householdCharacteristic = (await App.Database.GetTableRowsAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString())).FirstOrDefault();
            if (householdCharacteristic != null)
            {
                IsHouseholdDisplacementProvided = householdCharacteristic.DisplacementProvided;
                IsHouseholdAssetsProvided = householdCharacteristic.HouseholdAssetsProvided;
                IsHouseholdHousingProvided = householdCharacteristic.HouseholdHousingProvided;
                IsHouseholdSourceOfIncomeProvided = householdCharacteristic.HouseholdIncomeProvided;
            }


            // Check if household members have provided biometrics
             var householdmembersbiometrics = members.Where(x=>x.MemberFingerprintConsentId == null && x.AgeInYears >=12).ToList();
            if (householdmembersbiometrics == null)
            {
                IsHouseholdMembersBiometricsProvided = true;
            }

        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedResidentialPeriod
        {
            get => residentialPeriod;
            set => SetProperty(ref residentialPeriod, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdResideInCommunity
        {
            get => residesInCommmunity;
            set => SetProperty(ref residesInCommmunity, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantMemeberOptions
        {
            get => IsApplicantMemberOptions;
            set => SetProperty(ref IsApplicantMemberOptions, value);
        }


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

        public ObservableRangeCollection<SystemCodeDetail> LoadedRejectionReasons
        {
            get => RejectionReasons;
            set => SetProperty(ref RejectionReasons, value);
        }

        public ObservableRangeCollection<HouseholdApprovalEntry> LoadedRejectionReasonsOptions
        {
            get => RejectionReasonsOptions;
            set => SetProperty(ref RejectionReasonsOptions, value);
        }

        private SystemCodeDetail _selectedResidesInCommunity;
        public SystemCodeDetail SelectedResidesInCommunity
        {
            get => _selectedResidesInCommunity;
            set
            {
                if (this._selectedResidesInCommunity == value) return;
                this._selectedResidesInCommunity = value;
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
                this.OnPropertyChanged();
            }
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

        private HouseholdService _householdServices { get; set; }
        public HouseholdService HouseholdService
        {
            get => _householdServices;
            set
            {
                _householdServices = value;
                this.OnPropertyChanged();
            }
        }

        [ObservableProperty]
        private string surveyFormQRCode;


        private string id { get; set; }

        private string householdId { get; set; }

        public string HouseholdId
        {
            get
            {
                return householdId;
            }
            set
            {
                householdId = value;
            }
        }


        private bool isHouseholdFamilyTreeProvided;
        public bool IsHouseholdFamilyTreeProvided
        {
            get => isHouseholdFamilyTreeProvided;
            set
            {
                SetProperty(ref isHouseholdFamilyTreeProvided, value);
                this.OnPropertyChanged();
            }
        }


        private bool isHouseholdMembersBiometricsActive;
        public bool IsHouseholdMembersBiometricsActive
        {
            get => isHouseholdMembersBiometricsActive;
            set
            {
                SetProperty(ref isHouseholdMembersBiometricsActive, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdMembersBiometricsProvided;
        public bool IsHouseholdMembersBiometricsProvided
        {
            get => isHouseholdMembersBiometricsProvided;
            set
            {
                SetProperty(ref isHouseholdMembersBiometricsProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdServiceProvided;
        public bool IsHouseholdServiceProvided
        {
            get => isHouseholdServiceProvided;
            set
            {
                SetProperty(ref isHouseholdServiceProvided, value);
                this.OnPropertyChanged();
            }
        }




        private bool isHouseholdServiceActive;
        public bool IsHouseholdServiceActive
        {
            get => isHouseholdServiceActive;
            set
            {
                SetProperty(ref isHouseholdServiceActive, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdinformationProvided;
        public bool IsHouseholdinformationProvided
        {
            get => isHouseholdinformationProvided;
            set
            {
                SetProperty(ref isHouseholdinformationProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdHeadProvided;
        public bool IsHouseholdHeadProvided
        {
            get => isHouseholdHeadProvided;
            set
            {
                SetProperty(ref isHouseholdHeadProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdMembersProvided;
        public bool IsHouseholdMembersProvided
        {
            get => isHouseholdMembersProvided;
            set
            {
                SetProperty(ref isHouseholdMembersProvided, value);
                this.OnPropertyChanged();
            }
        }



        private bool isHouseholdMembersActive;
        public bool IsHouseholdMembersActive
        {
            get => isHouseholdMembersActive;
            set
            {
                SetProperty(ref isHouseholdMembersActive, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdDisplacementProvided;
        public bool IsHouseholdDisplacementProvided
        {
            get => isHouseholdDisplacementProvided;
            set
            {
                SetProperty(ref isHouseholdDisplacementProvided, value);
                this.OnPropertyChanged();
            }
        }


        private bool isHouseholdDisplacementActive;
        public bool IsHouseholdDisplacementActive
        {
            get => isHouseholdDisplacementActive;
            set
            {
                SetProperty(ref isHouseholdDisplacementActive, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdHousingProvided;
        public bool IsHouseholdHousingProvided
        {
            get => isHouseholdHousingProvided;
            set
            {
                SetProperty(ref isHouseholdHousingProvided, value);
                this.OnPropertyChanged();
            }
        }


        private bool isHouseholdHousingActive;
        public bool IsHouseholdHousingActive
        {
            get => isHouseholdHousingActive;
            set
            {
                SetProperty(ref isHouseholdHousingActive, value);
                this.OnPropertyChanged();
            }
        }


        private bool isHouseholdSourceOfIncomeProvided;
        public bool IsHouseholdSourceOfIncomeProvided
        {
            get => isHouseholdSourceOfIncomeProvided;
            set
            {
                SetProperty(ref isHouseholdSourceOfIncomeProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdSourceOfIncomeActive;
        public bool IsHouseholdSourceOfIncomeActive
        {
            get => isHouseholdSourceOfIncomeActive;
            set
            {
                SetProperty(ref isHouseholdSourceOfIncomeActive, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdAssetsProvided;
        public bool IsHouseholdAssetsProvided
        {
            get => isHouseholdAssetsProvided;
            set
            {
                SetProperty(ref isHouseholdAssetsProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdAssetsActive;
        public bool IsHouseholdAssetsActive
        {
            get => isHouseholdAssetsActive;
            set
            {
                SetProperty(ref isHouseholdAssetsActive, value);
                this.OnPropertyChanged();
            }
        }


        private bool isHouseholdAccessServicesProvided;
        public bool IsHouseholdAccessServicesProvided
        {
            get => isHouseholdAccessServicesProvided;
            set
            {
                SetProperty(ref isHouseholdAccessServicesProvided, value);
                this.OnPropertyChanged();
            }
        }

        private bool isHouseholdApplicantProvided;
        public bool IsHouseholdApplicantProvided
        {
            get => isHouseholdApplicantProvided;
            set
            {
                SetProperty(ref isHouseholdApplicantProvided, value);
                this.OnPropertyChanged();
            }

        }


        private bool isHouseholdApplicantActive;
        public bool IsHouseholdApplicantActive
        {
            get => isHouseholdApplicantActive;
            set
            {
                SetProperty(ref isHouseholdApplicantActive, value);
                this.OnPropertyChanged();
            }

        }

        private bool isConsentGranted;
        public bool IsConsentGranted
        {
            get => isConsentGranted;
            set
            {
                SetProperty(ref isConsentGranted, value);
                if (value) IsConsentPending = false;
            }
        }

        private bool _registrationCompleted;
        public bool RegistrationCompleted
        {
            set => SetProperty(ref _registrationCompleted, value);
            get => _registrationCompleted;
        }

        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }

        public bool IsVerificationVisit { get; set; }

        private bool _isCompleteHousehold;
        public bool IsCompleteHousehold
        {
            get => _isCompleteHousehold;
            set => SetProperty(ref _isCompleteHousehold, value);
        }

        public async Task<ObservableCollection<RegistrationMember>> GetHouseholdMembers(int id)
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var items = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", id.ToString());
            var hh = new ObservableCollection<RegistrationMember>();
            foreach (var item in items)
            {
                item.Sex = await App.Database.GetTableRowAsync<SystemCodeDetail>("SystemCodeDetail", "Id", item.SexId.ToString());
                if(relationship.Id== item.RelationshipId)
                {
                    item.SerialNumber = $"Household Head";

                }
                else
                {
                    item.SerialNumber = $"Member {item.SerialNumber}";
                }
                    hh.Add((RegistrationMember)item);
            }
            return hh;
        }

        public async Task<ObservableCollection<RegistrationMember>> GetHouseholdMembersWithFingerPrints(int id)
        {
            var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
            var items = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", id.ToString());
            var memberswithfingerprints = items.Where(x => x.AgeInYears >= 12 ).ToList();
            var hh = new ObservableCollection<RegistrationMember>();
            foreach (var item in memberswithfingerprints)
            {
                item.Sex = await App.Database.GetTableRowAsync<SystemCodeDetail>("SystemCodeDetail", "Id", item.SexId.ToString());
                if (relationship.Id == item.RelationshipId)
                {
                    item.SerialNumber = $"Household Head";
                }
                else
                {
                    item.SerialNumber = $"Member {item.SerialNumber}";
                }

                hh.Add((RegistrationMember)item);
            }
            return hh;
        }

        private bool isICCDocumentType = false;
        private bool hasIdentityType;
        private bool isToiletFacility;
        private bool hasAgricultruralLand;
        private bool hasNonAgriculturalUnitsLand;
        private bool hasLivestock;


        private bool _isConsentPending;
        public bool IsConsentPending
        {
            get => _isConsentPending;
            set
            {
                SetProperty(ref _isConsentPending, value);
            }
        }

        private bool isRejected;
        public bool IsRejected
        {
            get => isRejected;
            set
            {
                SetProperty(ref isRejected, value);
            }
        }
        private string identificationImagePath;

        public string IdentificationImagePath
        {
            get => identificationImagePath;
            set
            {
                SetProperty(ref identificationImagePath, value);
            }
        }

        private string membersCount;
        public string MembersCount
        {
            get => membersCount;
            set => SetProperty(ref membersCount, value);
        }


        private bool _canAddMember;
        public bool CanAddMember
        {
            set => SetProperty(ref _canAddMember, value);
            get => _canAddMember;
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

        public ObservableRangeCollection<Regions> LoadRegions
        {
            get { return Regions; }
            set => SetProperty(ref Regions, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantHead
        {
            get => IsApplicantHead;
            set => SetProperty(ref IsApplicantHead, value);
        }

        public ObservableRangeCollection<RegistrationPeriod> LoadedRegistrationPeriods
        {
            get => RegistrationPeriods;
            set => SetProperty(ref RegistrationPeriods, value);
        }

        public ObservableRangeCollection<RegistrationCentres> LoadedRegistrationCentres
        {
            get => RegistrationCentres;
            set => SetProperty(ref RegistrationCentres, value);
        }

        public ObservableRangeCollection<Community> LoadedCommunities
        {
            get => Communities;
            set => SetProperty(ref Communities, value);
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
                        if (Household.DistrictId > 0)
                        {
                            SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) ?? null;
                        }
                        else
                        {
                            SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == SelectedRegistrationCentre.DistrictId) ?? null;
                        }
                    }
                }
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityOptions
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
        }

        public ObservableRangeCollection<State> LoadedStates
        {
            get { return States; }
            set => SetProperty(ref States, value);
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedPhoneOwnership
        {
            get => PhoneNumberOwnership;
            set => SetProperty(ref PhoneNumberOwnership, value);
        }
        private SystemCodeDetail _selectedPhoneOwnership;
        public SystemCodeDetail SelectedPhoneOwnership
        {
            get => _selectedPhoneOwnership;
            set
            {
                if (this._selectedPhoneOwnership == value) return;
                this._selectedPhoneOwnership = value;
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


        private RegistrationMember _householdmember;
        public RegistrationMember HouseholdMember
        {
            get => _householdmember;
            set
            {
                if (_householdmember != value)
                {
                    _householdmember = value;
                    OnPropertyChanged(nameof(HouseholdMember));
                }
            }
        }

        private Registration _household;
        public Registration Household
        {
            get => _household;
            set
            {
                if (_household != value)
                {
                    _household = value;
                    OnPropertyChanged(nameof(Household));
                }
            }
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

        private SystemCodeDetail _selectedIdenityType;
        public SystemCodeDetail SelectedIdenityType
        {
            get => _selectedIdenityType;
            set
            {
                if (this._selectedIdenityType == value) return;
                this._selectedIdenityType = value;
                if (_selectedIdenityType != null)
                {
                    HasIdentityType = true;
                }
                else
                {
                    HasIdentityType = false;
                }
                if (_selectedIdenityType != null && _selectedIdenityType.Code == "ICC")
                {
                    IsICCDocumentType = true;
                }
                else
                {
                    IsICCDocumentType = false;
                }
                this.OnPropertyChanged();
            }
        }

        public bool HasIdentityType
        {
            get => hasIdentityType;
            set { SetProperty(ref hasIdentityType, value); }
        }

        public bool IsICCDocumentType
        {
            get => isICCDocumentType;
            set { SetProperty(ref isICCDocumentType, value); }
        }

        private SystemCodeDetail _selectedIsApplicantHead;
        public SystemCodeDetail SelectedIsApplicantHead
        {
            get => _selectedIsApplicantHead;
            set
            {
                if (this._selectedIsApplicantHead == value) return;
                this._selectedIsApplicantHead = value;
                if (_selectedIsApplicantHead != null && _selectedIsApplicantHead.Description == "Yes")
                {
                    IsHouseholdHead = _selectedIsApplicantHead.Description == "Yes";
                }
                else
                {
                    IsHouseholdHead = false;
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


        private RegistrationMember selectedFingerPrintMember;

        public RegistrationMember SelectedFingerPrintMember
        {
            get { return selectedFingerPrintMember; }
            set
            {
                selectedFingerPrintMember = value;
                OnPropertyChanged();
                if (selectedFingerPrintMember == null)
                {
                    return;
                }

                OnSelectedFingerPrintRegMember(value);

                return;
            }
        }

        private async void OnSelectedFingerPrintRegMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"./{nameof(FingerPrintHouseholdMemberCapturePage)}?{nameof(FingerPrintHouseholdMemberCapturePage.MemberId)}={item.MemberUniqueId}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.Error, message: e.Message, AppResources.OK);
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
            }
        }

        private async void OnSelectedRegMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;

                //await Shell.Current.GoToAsync($"./{nameof(HouseholdMembersRegistrationPage)}?{nameof(HouseholdMembersRegistrationPage.RegistrationId)}={item.HouseholdId}&{nameof(HouseholdMembersRegistrationPage.MemberId)}={item.Id}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.Error,
                    message: e.Message,
                    AppResources.OK
                );

            }

        }

        [RelayCommand]
        private async Task EditHousehold()
        {
            try
            {

                await Shell.Current.GoToAsync($"./{nameof(HouseHoldRegistrationPage)}?{nameof(HouseHoldRegistrationPage.RegistrationId)}={Household.Id}");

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

        [RelayCommand]
        private async Task EditHouseholdRosta()
        {
            try
            {

                await Shell.Current.GoToAsync($"./{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Household.Id}");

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



        [RelayCommand]
        private async Task EditHouseholdMembers()
        {
            try
            {

                await Shell.Current.GoToAsync($"./{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Household.Id}");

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



        [RelayCommand]
        private async Task EditHouseholdHousing()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationsHousingPage)}?{nameof(HouseholdRegistrationsHousingPage.RegistrationId)}={Household.Id}");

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

        [RelayCommand]
        private async Task EditHouseholdIncome()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdSourceOfIncomepage)}?{nameof(HouseholdSourceOfIncomepage.RegistrationId)}={Household.Id}");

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

        [RelayCommand]
        private async Task EditHouseholdDisplacement()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={Household.Id}");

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



        [RelayCommand]
        private async Task EditHouseholdAssets()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationsAssetsPage)}?{nameof(HouseholdRegistrationsAssetsPage.RegistrationId)}={Household.Id}");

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

        [RelayCommand]
        private async Task EditHouseholdServcies()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdRegistrationServices)}?{nameof(HouseholdRegistrationServices.RegistrationId)}={Household.Id}");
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

        [RelayCommand]
        private async Task EditHouseholdApplicantData()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(ApplicantDataPage)}?{nameof(ApplicantDataPage.RegistrationId)}={Household.Id}");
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

        [RelayCommand]
        private async Task LoadRejectionReasons()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdApprovalFeedbackPage)}?{nameof(HouseholdApprovalFeedbackPage.RegistrationId)}={Household.Id}");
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


        [RelayCommand]
        private async Task LoadFamilyTree()
        {
            try
            {
                await Shell.Current.GoToAsync($"./{nameof(HouseholdFamilyTreePage)}?{nameof(HouseholdFamilyTreePage.RegistrationId)}={Household.Id}");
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

        [RelayCommand]
        public async Task DeclineRegistration()
        {
            try
            {

                IsBusy = true;

                var reg = this.Household;

                DeclinedRegistration declined = new();

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, "Confirm that the Household Declined Registration", AppResources.OK, AppResources.Cancel);
                if (confirm)
                {
                    var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
                    var householdheadinfo = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", reg.Id.ToString());
                    var householdhead = householdheadinfo.FirstOrDefault(c => c.RelationshipId == relationship.Id);

                    var declinedhousehold = await App.Database.GetTableRowAsync<DeclinedRegistration>("DeclinedRegistration", "UniqueId", reg.UniqueId.ToString());
                    if (declinedhousehold != null)
                    {
                        declinedhousehold.UniqueId = reg.UniqueId;
                        declinedhousehold.FirstName = householdhead.FirstName;
                        declinedhousehold.MiddleName = householdhead.MiddleName;
                        declinedhousehold.OtherNames = householdhead.OtherNames;
                        declinedhousehold.LastName = householdhead.LastName;
                        declinedhousehold.Address = reg.Address;
                        declinedhousehold.PhoneNumber = reg.PhoneNumber;
                        declinedhousehold.CommunityId = reg.CommunityId;
                        declinedhousehold.GpsAltitude = reg.GpsAltitude;
                        declinedhousehold.GpsLatitude = reg.GpsLatitude;
                        declinedhousehold.GpsLongitude = reg.GpsLongitude;
                        declinedhousehold.SurveyDate = reg.SurveyDate;
                        declinedhousehold.NoOfMembers = reg.MembersCount;
                        declinedhousehold.EnumeratorId = reg.EnumeratorId;
                        await App.Database.UpdateAsync(declinedhousehold);
                    }
                    else
                    {
                        declined = new DeclinedRegistration();
                        declined.UniqueId = reg.UniqueId;
                        declined.FirstName = householdhead.FirstName;
                        declined.MiddleName = householdhead.MiddleName;
                        declined.OtherNames = householdhead.OtherNames;
                        declined.LastName = householdhead.LastName;
                        declined.Address = reg.Address;
                        declined.PhoneNumber = reg.PhoneNumber;
                        declined.CommunityId = reg.CommunityId;
                        declined.GpsAltitude = reg.GpsAltitude;
                        declined.GpsLatitude = reg.GpsLatitude;
                        declined.GpsLongitude = reg.GpsLongitude;
                        declined.SurveyDate = reg.SurveyDate;
                        declined.NoOfMembers = reg.MembersCount;
                        declined.EnumeratorId = reg.EnumeratorId;
                        await App.Database.CreateAsync(declined);
                    }

                    var household = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", reg.Id.ToString());
                    if (household != null)
                    {

                        App.Database.Delete(household);

                        var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
                        if (members.Any())
                        {
                            foreach (var member in members)
                            {
                                App.Database.Delete(member);
                            }
                        }
                        var incomes = await App.Database.GetTableRowsAsync<HouseholdIncome>("HouseholdIncome", "HouseholdId", Household.Id.ToString());
                        if (incomes.Any())
                        {
                            foreach (var income in incomes)
                            {
                                App.Database.Delete(income);
                            }
                        }
                        var assets = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", Household.Id.ToString());
                        var assetsCount = assets.Count();
                        if (assetsCount > 0)
                        {
                            foreach (var asset in assets)
                            {
                                App.Database.Delete(asset);
                            }
                        }
                        var characteristrics = await App.Database.GetTableRowsAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString());
                        var characteristricsCount = characteristrics.Count();
                        if (characteristricsCount > 0)
                        {
                            foreach (var characteristric in characteristrics)
                            {
                                App.Database.Delete(characteristric);
                            }
                        }
                        var services = await App.Database.GetTableRowsAsync<HouseholdService>("HouseholdService", "HouseholdId", Household.Id.ToString());
                        var servicesCount = services.Count();
                        if (servicesCount > 0)
                        {
                            foreach (var service in services)
                            {
                                App.Database.Delete(service);
                            }
                        }
                    }

                    await App.Current.MainPage.DisplayAlert(title: "Declined Household", message: "Household Registration has been updated as Declined", AppResources.OK);
                   
                    await Shell.Current.GoToAsync($"./{nameof(DeclinedHouseholdRegistrationsListPage)}",true);
                }
                else
                {
                    IsBusy = false;
                    return;
                }
            }
            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);

                return;
            }
        }

        [RelayCommand]
        private async Task GoBackHome()
        {
            try
            {
                await Shell.Current.GoToAsync($"//{nameof(HomePage)}", true);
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


        [RelayCommand]
        private async Task BackToHouseholdDetails()
        {

            await Shell.Current.GoToAsync($"{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={Household.Id}");
        }


        [RelayCommand]
        private async Task NextToHouseholdDisplacement()
        {

            await Shell.Current.GoToAsync($"{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={Household.Id}");
        }

        [RelayCommand]
        private async Task NextToHouseholdMembers()
        {

            await Shell.Current.GoToAsync($"{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={Household.Id}");
        }




        [RelayCommand]
        private async Task CompleteHousehold()
        {
            try
            {
                var reg = this.Household;

                var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());

                var xctis = await App.Database.GetTableRowsAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString());

                var income = await App.Database.GetTableRowsAsync<HouseholdIncome>("HouseholdIncome", "HouseholdId", Household.Id.ToString());

                var service = await App.Database.GetTableRowAsync<HouseholdService>("HouseholdService", "HouseholdId", Household.Id.ToString());

                // Check if household members have provided biometrics consent
                var householdmembersbiometrics = members.Where(x => x.MemberFingerprintConsentId == null && x.AgeInYears >= 12).ToList();
             
                var membersCount = members.Count();

                var relationship = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Self");
                
                var booleanyesoption = await App.Database.SystemCodeDetailGetByCodeAsync("BA", "Yes");
                var residentialoption = await App.Database.SystemCodeDetailGetByCodeAsync("PR", "Yes");


                Random rnd = new Random();

                var valIndex = 0;

                RegistrationMember valMember = null;

                if (membersCount > 0)
                {
                    valIndex = rnd.Next(membersCount);
                }

                var incompletemembers = members.Where(x => x.StatusId == null).ToList();
                if (incompletemembers != null && incompletemembers.Count > 0)
                {
                    await App.Current.MainPage.DisplayAlert(
                   title: AppResources.OperationDeclined,
                   message: $"There are {incompletemembers.Count} household members in the household family tree with incomplete data.Please complete household member details before you proceed",
                   AppResources.OK);
                    return;
                }

                if (xctis == null)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"The Household  Housing information has not been completed.Ensure that all the Household Details are Completely registered before completing the form",
                    AppResources.OK);
                    return;
                }

                if (income.Count == 0)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"The Household Income information has not been completed.Ensure that all the Household Details are Completely registered before completing the form",
                    AppResources.OK);
                    return;
                }

                if (service == null || service.CompleteRegistration == false)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"The Household Access to Service information has not been completed.Ensure that all the Household Details are Completely registered before completing the form",
                    AppResources.OK);
                    return;
                }

                var alternateheads = members.Where(x => x.NominatedAsAlternateHHHeadId != null && x.NominatedAsAlternateHHHeadId == booleanyesoption.Id).ToList();
                if (alternateheads.Count > 1)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"The Household cannot have more than 1 Nominated Household Head.Ensure that you only have 1 Nominated Household Head Member before completing the form",
                    AppResources.OK);
                    return;
                }

                if (members != null && members.Count > 1 &&  alternateheads.Count < 1)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"The Household must have at least 1 Nominated Household Head.Ensure that you only have 1 Nominated Household Head Member before completing the form",
                    AppResources.OK);
                    return;
                }


                if (members != null && members.Count > 0 && householdmembersbiometrics.Count > 0)
                {
                    await App.Current.MainPage.DisplayAlert(
                   title: AppResources.OperationDeclined,
                   message: $"There are {householdmembersbiometrics.Count} household members in the household with above 12 years of age.Please indicate their biometric consent status before you proceed",
                   AppResources.OK);
                    return;
                }

                var allmembers = members.Where(x => x.StatusId == null).ToList();
                if (allmembers != null && allmembers.Count > 0)
                {
                    await App.Current.MainPage.DisplayAlert(
                   title: AppResources.OperationDeclined,
                   message: $"There are {allmembers.Count} household members in the household with incomplete data.Please complete household member details before you proceed",
                   AppResources.OK);
                    return;
                }
                if (reg.NumberOfHouseholdMembers != null && reg.NumberOfHouseholdMembers != members.Count)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: $"There are {members.Count} household members in the household family tree. You are required to provide {reg.NumberOfHouseholdMembers} household members information.Please complete household member details before you proceed",
                    AppResources.OK);
                    return;
                }


                if (reg.IsApplicantHHMemberId == null || reg.IsApplicantHHMemberId < 1)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: "Household Respondent Details has not been provided.Please Provide respondent information",
                    AppResources.OK);
                    return;
                }
                var householdhead = members.Where(x => x.RelationshipId == relationship.Id).ToList();
                if (householdhead != null && householdhead.Count < 1)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: AppResources.HouseholdheadAlert,
                    AppResources.OK);
                    return;
                }
             
                if (householdhead != null && householdhead.Count > 1)
                {
                    await App.Current.MainPage.DisplayAlert(
                    title: AppResources.OperationDeclined,
                    message: AppResources.OneHouseholdHeadAlert,
                    AppResources.OK);
                    return;
                }

                // Validate relationships
                var errorMessages = new StringBuilder();
                var uniqueErrors = new HashSet<string>();
                foreach (var member in members)
                {
                    var memberRelationship = await App.Database.SystemCodeDetailGetByIdAsync((int)member.RelationshipId);
                    if (memberRelationship == null)
                        continue;

                    var parentNodeMember = members.FirstOrDefault(x => x.MemberUniqueId == member.ParentNodeUniqueId);

                    if (parentNodeMember == null)
                        continue;

                    var fathermotherresides = await App.Database.SystemCodeDetailGetByCodeAsync("Relationship", "Wife or husband");
                    var malegender = await App.Database.SystemCodeDetailGetByCodeAsync("Sex", "Male");
                    var femalegender = await App.Database.SystemCodeDetailGetByCodeAsync("Sex", "Female");
                    var marriedstatus = await App.Database.SystemCodeDetailGetByCodeAsync("Mas", "Married");

                    if (!string.IsNullOrEmpty(member.ParentNodeUniqueId))
                    {

                        if (memberRelationship.Code == "Son or daughter" || memberRelationship.Code == "Grandfather or grandmother" || memberRelationship.Code == "Father or mother" || memberRelationship.Code == "Self")
                        {
                            var parent = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "MemberUniqueId", member.ParentNodeUniqueId.ToString());
                            var fatherresides = parent.Where(x => x.SexId == malegender.Id).FirstOrDefault();
                            if (fatherresides != null)
                            {
                                member.FatherId = fatherresides.Id;
                                member.FatherSerialNumber = fatherresides.MemberUniqueId;

                                var spouse = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "ParentNodeUniqueId", fatherresides.MemberUniqueId.ToString());
                                var motherresides = spouse.Where(x => x.SexId == femalegender.Id && x.RelationshipId == fathermotherresides.Id).FirstOrDefault();
                                if (motherresides != null)
                                {
                                    member.MotherId = motherresides.Id;
                                    member.MotherFirstName = motherresides.FirstName;
                                    member.MotherMiddleName = motherresides.MiddleName;
                                    member.MotherLastName = motherresides.LastName;
                                    member.MotherOtherNames = motherresides.OtherNames;
                                    member.MotherSerialNumber = motherresides.MemberUniqueId;
                                }
                                await App.Database.UpdateAsync(member);

                                if (motherresides != null && motherresides.MaritalStatusId != null && motherresides.MaritalStatusId != marriedstatus.Id)
                                {
                                    errorMessages.AppendLine($"Member Mother ({motherresides.MemberFullName}) must have marital status as Married. Since she is recorded as a spouse to Father ({fatherresides.MemberFullName}).");
                                }

                                if (fatherresides != null && motherresides != null && fatherresides.MaritalStatusId != null && fatherresides.MaritalStatusId != marriedstatus.Id)
                                {
                                    errorMessages.AppendLine($"Member Father ({fatherresides.MemberFullName}) must have marital status as Married. Since he is recorded as a spouse to Mother ({motherresides.MemberFullName}).");
                                }
                            }
                        }
                    }
                    else
                    {
                        if (memberRelationship.Code == "Son or daughter" || memberRelationship.Code == "Grandfather or grandmother" || memberRelationship.Code == "Father or mother")
                        {
                            errorMessages.AppendLine($"Member ({member.MemberFullName}) with relationship ({memberRelationship.Code}) must have a Parent assigned.");
                        }
                    }

                    // Son/Daughter: Parent should be at least 12 years older
                    if (memberRelationship != null && memberRelationship.Code == "Son or daughter")
                    {
                        int ageDiff = CalculateAgeDifference(parentNodeMember.DateOfBirth, member.DateOfBirth);
                        if (ageDiff < 12)
                        {
                            errorMessages.AppendLine($"Member Parent ({parentNodeMember.MemberFullName}) ({parentNodeMember.ActualAgeInYears} years) and child ({member.MemberFullName}) ({member.ActualAgeInYears} years) age difference must be at least 12 years.Their Age Difference is {ageDiff} Years.");
                        }

                        if (!string.IsNullOrEmpty(member.ParentNodeUniqueId) && 
                           member.IsMotherResidentId != null && member.IsFatherResidentId != null &&
                           member.IsMotherResidentId != residentialoption.Id &&
                           member.IsFatherResidentId != residentialoption.Id)
                        {
                            errorMessages.AppendLine(
                                $"Inconsistent household data: Child ({member.MemberFullName}) has parent(s) recorded, " +
                                $"but you marked that neither the mother nor the father resides in the household. " +
                                $"Please ensure at least the parent residing in the household is marked as residing in the household."
                            );
                        }
                    }

                    // Father/Mother: Must be at least 12 years older than household head
                    if (memberRelationship != null && memberRelationship.Code == "Father or mother")
                    {
                        int ageDiff = CalculateAgeDifference(member.DateOfBirth, parentNodeMember.DateOfBirth);
                        if (ageDiff < 12)
                        {
                            errorMessages.AppendLine($"Member Father/Mother ({member.MemberFullName}) ({member.ActualAgeInYears} years) must be at least 12 years older than the ({parentNodeMember.MemberFullName})({parentNodeMember.ActualAgeInYears} years). Their Age Difference is {ageDiff} Years.");
                        }
                    }

                    // Grandfather/Grandmother: Must be at least 24 years older than household head
                    if (memberRelationship != null && memberRelationship.Code == "Grandfather or grandmother")
                    {
                        int ageDiff = CalculateAgeDifference(member.DateOfBirth, parentNodeMember.DateOfBirth);
                        if (ageDiff < 24)
                        {
                            errorMessages.AppendLine($"Member Grandparent ({member.MemberFullName}) ({member.ActualAgeInYears} years) must be at least 24 years older than ({parentNodeMember.MemberFullName}) ({parentNodeMember.ActualAgeInYears} years).Their Age Difference is {ageDiff} Years.");
                        }
                    }

                    // Father or Mother in law: At least 24 years older than household head
                    if (memberRelationship != null && memberRelationship.Code == "Father or mother in law")
                    {
                        int ageDiff = CalculateAgeDifference(member.DateOfBirth, parentNodeMember.DateOfBirth);
                        if (ageDiff < 24)
                        {
                            errorMessages.AppendLine($"Member Father/Mother-in-law ({member.MemberFullName}) ({member.ActualAgeInYears} years) must be at least 24 years older than ({parentNodeMember.MemberFullName}) ({parentNodeMember.ActualAgeInYears} years).Their Age Difference is {ageDiff} Years.");
                        }
                    }

                    // Son or Daughter in law: At least 12 years younger than household head
                    if (memberRelationship != null && memberRelationship.Code == "Son or daughter in law")
                    {
                        int ageDiff = CalculateAgeDifference(parentNodeMember.DateOfBirth, member.DateOfBirth);
                        if (ageDiff < 12)
                        {
                            errorMessages.AppendLine($"Member Son/Daughter-in-law ({member.MemberFullName}) ({member.ActualAgeInYears} years) must be at least 12 years younger than ({parentNodeMember.MemberFullName}) ({parentNodeMember.ActualAgeInYears} years).Their Age Difference is {ageDiff} Years");
                        }
                    }

                    //  Wife or Husband: Both must be at least 12 years old
                    if (memberRelationship != null && memberRelationship.Code == "Wife or husband" )
                    {
                        int memberAge = CalculateAge(member.DateOfBirth);
                        if (memberAge < 12)
                            errorMessages.AppendLine($"Member {member.MemberFullName} ({memberRelationship.Code}) must be at least 12 years old.The Member Age is {memberAge} Years.");

                        // Check the other spouse if linked
                        var spouse = members.FirstOrDefault(x => x.MemberUniqueId == member.ParentNodeUniqueId);
                        if (spouse != null)
                        {
                            int spouseAge = CalculateAge(spouse.DateOfBirth);
                            if (spouseAge < 12)
                                errorMessages.AppendLine($"Member Spouse ({spouse.MemberFullName}) must be at least 12 years old.The Member Age is {spouseAge} Years");
                        }
                    }
                }

                // Show all errors at once
                if (errorMessages.Length > 0)
                {
                    await App.Current.MainPage.DisplayAlert( AppResources.OperationDeclined,errorMessages.ToString(),AppResources.OK);
                    return;
                }

                valMember = members[valIndex % membersCount];

                await Shell.Current.GoToAsync( $"./{nameof(RegistrationMemberValidationPage)}?{nameof(RegistrationMemberValidationPage.RegistrationId)}={Household.Id}",true);
                
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }

        public int CalculateAge(DateTime? dob)
        {
            if (!dob.HasValue) return 0;
            var today = DateTime.Today;
            int age = today.Year - dob.Value.Year;
            if (dob.Value.Date > today.AddYears(-age)) age--;
            return age;
        }
        public int CalculateAgeDifference(DateTime? older, DateTime? younger)
        {
            if (!older.HasValue || !younger.HasValue)
                return 0;

            var start = older.Value.Date;
            var end = younger.Value.Date;

            int diff = end.Year - start.Year;

            // Adjust if birthday in this year hasn't been reached yet
            if (end < start.AddYears(diff))
                diff--;

            return diff;
        }

        [RelayCommand]
        private async Task DeleteHousehold()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;

                var reg = this.Household;

                var IsRegistration = 1;

                var IsVerificationVisits = 2;

                var IsRegistrationUpdates = 3;

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.HouseholdMembersDelete, AppResources.Delete, AppResources.Cancel);

                if (confirm)
                {
                    var household = await  App.Database.GetTableRowAsync<Registration>("Registration", "Id", Household.Id.ToString());
                    App.Database.Delete(household);

                    var members = await App.Database.GetTableRowsAsync<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
                    var membersCount = members.Count();
                    if (membersCount > 0)
                    {
                        foreach (var member in members)
                        {
                            //delete member
                            App.Database.Delete(member);
                        }
                    }
                    var incomes = await App.Database.GetTableRowsAsync<HouseholdIncome>("HouseholdIncome", "HouseholdId", Household.Id.ToString());
                    var incomesCount = incomes.Count();
                    if (incomesCount > 0)
                    {
                        foreach (var income in incomes)
                        {
                            //delete member
                            App.Database.Delete(income);
                        }
                    }
                    var assets = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", Household.Id.ToString());
                    var assetsCount = assets.Count();
                    if (assetsCount > 0)
                    {
                        foreach (var asset in assets)
                        {
                            //delete member
                            App.Database.Delete(asset);
                        }
                    }
                    var characteristrics = await App.Database.GetTableRowsAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString());
                    var characteristricsCount = characteristrics.Count();
                    if (characteristricsCount > 0)
                    {
                        foreach (var characteristric in characteristrics)
                        {
                            //delete member
                            App.Database.Delete(characteristric);
                        }
                    }
                    var services = await App.Database.GetTableRowsAsync<HouseholdService>("HouseholdService", "HouseholdId", Household.Id.ToString());
                    var servicesCount = services.Count();
                    if (servicesCount > 0)
                    {
                        foreach (var service in services)
                        {
                            //delete member
                            App.Database.Delete(service);
                        }
                    }

                 

                    await App.Current.MainPage.DisplayAlert(title: AppResources.OperationSuccessful, message: AppResources.HouseholdDeleted,
                     AppResources.OK);


                    IsBusy = false;
                    if (!IsVerificationVisit && reg.TypeId == IsRegistration)
                    {
                        await Shell.Current.GoToAsync($"/{nameof(RegistrationLandingPage)}");

                    }
                    if (!IsVerificationVisit && reg.TypeId == IsRegistrationUpdates)
                    {
                        await Shell.Current.GoToAsync($"/{nameof(HouseholdUpdatesListPage)}");
                    }
                    
                }
                IsBusy = false;
                return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.PleaseTryAgain,
                    message: e.Message,
                    AppResources.OK
                );
                IsBusy = false;
                return;
            }
        }

        [RelayCommand]
        private async Task NewHouseholdMember()
        {
            try
            {
               // await Shell.Current.GoToAsync($"{nameof(HouseholdMembersRegistrationPage)}?{nameof(HouseholdMembersRegistrationPage.RegistrationId)}={Household.Id}");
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

        [RelayCommand]
        private async Task EditHouseholdMemberFingerPrints()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(HouseholdMemberFingerPrintsPage)}?{nameof(HouseholdMemberFingerPrintsPage.RegistrationId)}={Household.Id}");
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



        [RelayCommand]
        private async Task RejectHousehold()
        {
            try
            {
                if (LoadedRejectionReasonsOptions != null && LoadedRejectionReasonsOptions.Any())
                {
                    foreach (var response in LoadedRejectionReasonsOptions)
                    {
                        var updatedResponse = response;

                        if (updatedResponse.SelectedReason != null) 
                        {
                            updatedResponse.ResponseDate = DateTime.UtcNow;
                            updatedResponse.RejectionResponseId = updatedResponse.SelectedReason.Id;

                            await App.Database.AddOrUpdateAsync(updatedResponse);
                        }
                        else
                        {
                            await App.Current.MainPage.DisplayAlert(title: "Missing responses!", message: $"Household Rejection response was not provided for", "OK");
                        }
                    }
                }

                await App.Current.MainPage.DisplayAlert( title: "Saved Successfully!",message: $"Household Rejection Comments Saved Successfully", "OK");
             
                await Shell.Current.GoToAsync($"./{nameof(RegistrationDetailPage)}?{nameof(RegistrationDetailPage.RegistrationId)}={Household.Id}");

                return;
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: ex.Message,
                AppResources.OK);
                return;

            }
        }
    }
}



