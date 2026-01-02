using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.ObjectModel;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
   public partial class HouseholdSourceOfIncomePageViewModel : LocalBaseViewModel
    {


        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _sourcesofIncome = new ();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMemberFishing = new ();
        public ObservableRangeCollection<SystemCodeDetail> MainIncome = new();
        public ObservableRangeCollection<SystemCodeDetail> MovedLivingArrangement = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();


        private bool hasIdentityType;
        private bool isICCDocumentType = false;
        public HouseholdSourceOfIncomePageViewModel()
        {

        }
        public async Task InitializeAsync(int registrationId)
        {


            IsEdit = false;

            if (registrationId > 0)
            {
                // Load Registration
                Registration = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());
               
                Registration.CountryCode = "+252";
                IsEdit = Registration != null;

                IsHouseholdUpdate = (Registration?.TypeId == 3);
                IsHouseholdRegistration = (Registration?.TypeId == 1);

                // Household Characteristics
                var householdxtics = await App.Database.GetTableRowAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", registrationId.ToString());

                if(householdxtics != null)
                {
                    if (!string.IsNullOrWhiteSpace(householdxtics?.PurchasesPhoneNumber))
                    {
                        householdxtics.PurchasesPhoneNumber = NormalizePhone(householdxtics?.PurchasesPhoneNumber);
                    }

                    if (!string.IsNullOrWhiteSpace(householdxtics?.DigitalPaymentsPhoneNumber))
                    {
                        householdxtics.DigitalPaymentsPhoneNumber = NormalizePhone(householdxtics?.DigitalPaymentsPhoneNumber);
                    }

                    HouseholdCharacteristics = householdxtics;
                }
             

                // Household Incomes
                var householdincome = await App.Database.GetTableRowsAsync<HouseholdIncome>("HouseholdIncome", "HouseholdId", registrationId.ToString());
                var sourcesofIncomesetups = await App.Database.SystemCodeDetailsGetByCodeAsync("Sources of income");

                var allsourcesofIncomelist = new List<SelectableItemWrapper<SystemCodeDetail>>();

                foreach (var item in sourcesofIncomesetups)
                {
                    item.Description = Translate(item.Code);

                    bool hasIncome = householdincome?.Any(s => s.IncomeTypeId == item.Id) ?? false;
                    if (hasIncome)
                    {
                        allsourcesofIncomelist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });
                        if (!LoadMainIncomes.Any(x => x.Code == item.Code))
                        {
                            LoadMainIncomes.Add(item);
                        }

                        IsOtherSourceofIncome = item.Code == "Other";
                    }
                    else
                    {
                        allsourcesofIncomelist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }
                }

                LoadedSourceOfIncome.AddRange(allsourcesofIncomelist);
            }
            else
            {
                // New Registration defaults
                Registration = new Registration { CountryCode = "+252" };
                IsHouseholdRegistration = true;
                HouseholdCharacteristics = new HouseholdCharacteristics();
            }

            // Household Fishing Members
            var householdmemberfishing = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in householdmemberfishing)
            {
                item.Description = Translate(item.Code);
                LoadedHouseholdFishingMembers.Add(item);
                LoadedMovedLivingArrangement.Add(item);
                LoadedBooleanAnswers.Add(item);
            }

            // Preselect existing values
            if (HouseholdCharacteristics != null)
            {
                SelectedMainIncome = LoadMainIncomes.FirstOrDefault(x => x.Id == HouseholdCharacteristics.MainIncomeSourceId);
                SelectedMemberFishing = LoadedHouseholdFishingMembers.FirstOrDefault(x => x.Id == HouseholdCharacteristics.AnyMemberFishId);
                SelectedMovedLivingArrangement = LoadedMovedLivingArrangement.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ChangeLivingArrangementId);
                SelectedUsesPhoneNumberForPurchases = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == HouseholdCharacteristics.PurchasesUsingMobilePhoneNumberId);
                SelectedReceiveHumanitarianAid = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReceivesHumanitarianAidId);
            }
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
            return $"252{normalized}";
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


        private HouseholdCharacteristics _householdCharacteristics;
        public HouseholdCharacteristics HouseholdCharacteristics
        {
            get => _householdCharacteristics;
            set
            {
                if (_householdCharacteristics != value)
                {
                    _householdCharacteristics = value;
                    OnPropertyChanged(nameof(HouseholdCharacteristics));
                }
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanAnswers
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }

        public bool IsOtherSourceofIncome { get; set; }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedSourceOfIncome
        {
            get { return _sourcesofIncome; }
            set => SetProperty(ref _sourcesofIncome, value);
        }



        public ObservableRangeCollection<SystemCodeDetail> LoadedMovedLivingArrangement
        {
            get { return MovedLivingArrangement; }
            set => SetProperty(ref MovedLivingArrangement, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadMainIncomes
        {
            get => MainIncome;
            set => SetProperty(ref MainIncome, value);

        }

        public bool isotherIncome;
        public bool IsotherIncome
        {
            get => isotherIncome;
            set { SetProperty(ref isotherIncome, value); }
        }


        private SystemCodeDetail _selectedMainIncome;
        public SystemCodeDetail SelectedMainIncome
        {
            get => _selectedMainIncome;
            set
            {
                if (this._selectedMainIncome == value) return;
                this._selectedMainIncome = value;

                if (_selectedMainIncome.Code =="Other")
                {

                    IsotherIncome = true;
                }
                else
                {

                    IsotherIncome = false;
                }

                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedReceiveHumanitarianAid;
        public SystemCodeDetail SelectedReceiveHumanitarianAid
        {
            get => _selectedReceiveHumanitarianAid;
            set
            {
                if (this._selectedReceiveHumanitarianAid == value) return;
                this._selectedReceiveHumanitarianAid = value;
                if(_selectedReceiveHumanitarianAid != null && _selectedReceiveHumanitarianAid.Code=="Yes")
                {
                    IsReceivingHumaniterianAid = true;
                }
                else
                {
                    IsReceivingHumaniterianAid = false;
                }
               this.OnPropertyChanged();
            }
        }


        public bool isReceivingHumaniterianAid;
        public bool IsReceivingHumaniterianAid
        {
            get => isReceivingHumaniterianAid;
            set { SetProperty(ref isReceivingHumaniterianAid, value); }
        }


        private SystemCodeDetail _selectedUsesPhoneNumberForPurchases;
        public SystemCodeDetail  SelectedUsesPhoneNumberForPurchases
        {
            get => _selectedUsesPhoneNumberForPurchases;
            set
            {
                if (this._selectedUsesPhoneNumberForPurchases == value) return;
                this._selectedUsesPhoneNumberForPurchases = value;
                if(_selectedUsesPhoneNumberForPurchases != null && _selectedUsesPhoneNumberForPurchases.Code=="Yes")
                {
                    IsUsingMobileMoney = true;
                }
                else
                {
                    IsUsingMobileMoney = false;
                }

                    this.OnPropertyChanged();
            }
        }



        public bool isUsingMobileMoney;
        public bool IsUsingMobileMoney
        {
            get => isUsingMobileMoney;
            set { SetProperty(ref isUsingMobileMoney, value); }
        }


        private SystemCodeDetail _selectedIsNonLivingInIdpCamp;
        public SystemCodeDetail SelectedIsNonLivingInIdpCamp
        {
            get => _selectedIsNonLivingInIdpCamp;
            set
            {
                if (this._selectedIsNonLivingInIdpCamp == value) return;
                this._selectedIsNonLivingInIdpCamp = value;
                this.OnPropertyChanged();
            }
        }
     
        private SystemCodeDetail _selectedReturningCountry;
        public SystemCodeDetail SelectedReturningCountry
        {
            get => _selectedReturningCountry;
            set
            {
                if (this._selectedReturningCountry == value) return;
                this._selectedReturningCountry = value;

                if (_selectedReturningCountry.Code == "Other")
                {
                    IsOtherReturneeCountry = true;

                }
                else
                {
                    IsOtherReturneeCountry = false;

                }

                this.OnPropertyChanged();
            }
        }

   

        private bool _householdMovedMonths;
        public bool HouseholdMovedMonths
        {
            get => _householdMovedMonths;
            set => SetProperty(ref _householdMovedMonths, value);
        }

        private SystemCodeDetail _selectedHouseholdMoved;
        public SystemCodeDetail SelectedHouseholdMovedCamp
        {
            get => _selectedHouseholdMoved;
            set
            {
                if (this._selectedHouseholdMoved == value) return;
                this._selectedHouseholdMoved = value;
                if (_selectedHouseholdMoved != null && _selectedHouseholdMoved.Code == "Yes")
                {
                    HouseholdMovedMonths = _selectedHouseholdMoved.Code == "Yes";
                }
                else
                {
                    HouseholdMovedMonths = false;
                }

                this.OnPropertyChanged();
            }
        }

   

        private bool isOtherRefugeeCountry;
        public bool IsOtherRefugeeCountry
        {
            get => isOtherRefugeeCountry;
            set
            {
                SetProperty(ref isOtherRefugeeCountry, value);
            }
        }

        private SystemCodeDetail _selectedRefugeeCountry;
        public SystemCodeDetail SelectedRefugeeCountry
        {
            get => _selectedRefugeeCountry;
            set
            {
                if (this._selectedRefugeeCountry == value) return;
                this._selectedRefugeeCountry = value;

                if (_selectedRefugeeCountry.Code == "Other")
                {

                    IsOtherRefugeeCountry = true;
                }
                else
                {

                    IsOtherRefugeeCountry = false;
                }

                this.OnPropertyChanged();
            }
        }

        private bool isRefugee;
        public bool IsRefugee
        {
            get => isRefugee;
            set
            {
                SetProperty(ref isRefugee, value);
            }
        }

        private SystemCodeDetail _selectedIsRefugee;
        public SystemCodeDetail SelectedIsRefugee
        {
            get => _selectedIsRefugee;
            set
            {
                if (this._selectedIsRefugee == value) return;
                this._selectedIsRefugee = value;

                if (_selectedIsRefugee.Code == "Yes")
                {
                    IsRefugee = true;

                }
                else
                {

                    IsRefugee = false;
                }

                this.OnPropertyChanged();
            }
        }

  

        private District _selectedReturneeDistrictId;
        public District SelectedReturneeDistrictId
        {
            get => _selectedReturneeDistrictId;
            set
            {
                if (this._selectedReturneeDistrictId == value) return;
                this._selectedReturneeDistrictId = value;
                this.OnPropertyChanged();
            }
        }


        private bool isOtherReturneeCountry;
        public bool IsOtherReturneeCountry
        {
            get => isOtherReturneeCountry;
            set
            {
                SetProperty(ref isOtherReturneeCountry, value);
            }
        }

   
    

        private bool isSomaliaReturnee;
        public bool IsSomaliaReturnee
        {
            get => isSomaliaReturnee;
            set
            {
                SetProperty(ref isSomaliaReturnee, value);
            }
        }

        private bool isNotSomaliaReturnee;
        public bool IsNotSomaliaReturnee
        {
            get => isNotSomaliaReturnee;
            set
            {
                SetProperty(ref isNotSomaliaReturnee, value);
            }
        }

        private SystemCodeDetail _selectedIdpReturningArea;
        public SystemCodeDetail SelectedIdpReturningArea
        {
            get => _selectedIdpReturningArea;
            set
            {
                if (this._selectedIdpReturningArea == value) return;
                this._selectedIdpReturningArea = value;
                if (_selectedIdpReturningArea.Code == "InsideSomalia")
                {
                    IsSomaliaReturnee = true;
                    IsNotSomaliaReturnee = false;

                }
                else
                {
                    IsSomaliaReturnee = false;
                    IsNotSomaliaReturnee = true;

                }

                this.OnPropertyChanged();
            }
        }

  

        private bool isReturnee;
        public bool IsReturnee
        {
            get => isReturnee;
            set
            {
                SetProperty(ref isReturnee, value);
            }
        }

        private SystemCodeDetail _selectedIsHouseHoldReturnee;
        public SystemCodeDetail SelectedIsHouseHoldReturnee
        {
            get => _selectedIsHouseHoldReturnee;
            set
            {
                if (this._selectedIsHouseHoldReturnee == value) return;
                this._selectedIsHouseHoldReturnee = value;
                if (_selectedIsHouseHoldReturnee.Code == "Yes")
                {
                    IsReturnee = true;
                    IsNotReturnee = false;
                }
                else
                {
                    IsReturnee = false;
                    IsNotReturnee = true;
                }

                this.OnPropertyChanged();
            }
        }


        private bool isNotReturnee;
        public bool IsNotReturnee
        {
            get => isNotReturnee;
            set
            {
                SetProperty(ref isNotReturnee, value);
            }
        }

        private bool isIdp;
        public bool IsIdp
        {
            get => isIdp;
            set
            {
                SetProperty(ref isIdp, value);
            }
        }


        private bool isNotIdp;
        public bool IsNotIdp
        {
            get => isNotIdp;
            set
            {
                SetProperty(ref isNotIdp, value);
            }
        }

        private SystemCodeDetail _selectedIsIdpHousehold;
        public SystemCodeDetail SelectedIsIdpHousehold
        {
            get => _selectedIsIdpHousehold;
            set
            {
                if (this._selectedIsIdpHousehold == value) return;
                this._selectedIsIdpHousehold = value;
                if (_selectedIsIdpHousehold.Code == "Yes")
                {
                    IsIdp = true;
                    IsNotIdp = false;

                }
                else
                {
                    IsIdp = false;
                    IsNotIdp = true;
                    //IsReturnee = true;

                }

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedIdpCamp;
        public SystemCodeDetail SelectedIdpCamp
        {
            get => _selectedIdpCamp;
            set
            {
                if (this._selectedIdpCamp == value) return;
                this._selectedIdpCamp = value;
                this.OnPropertyChanged();
            }
        }
 
        private bool isLivingInIdpCamp;
        public bool IsLivingInIdpCamp
        {
            get => isLivingInIdpCamp;
            set
            {
                SetProperty(ref isLivingInIdpCamp, value);
            }
        }

        private SystemCodeDetail _selectedIsLivingInIdpCamp;

        public SystemCodeDetail SelectedIsLivingInIdpCamp
        {
            get => _selectedIsLivingInIdpCamp;
            set
            {
                if (this._selectedIsLivingInIdpCamp == value) return;
                this._selectedIsLivingInIdpCamp = value;

                if (_selectedIsLivingInIdpCamp.Code == "Yes")
                {

                    IsLivingInIdpCamp = true;
                }
                else
                {
                    IsLivingInIdpCamp = false;


                }
                this.OnPropertyChanged();
            }
        }

   
        private District _selectedRelocationDistrict;
        public District SelectedRelocationDistrict
        {
            get => _selectedRelocationDistrict;
            set
            {
                if (this._selectedRelocationDistrict == value) return;


                this._selectedRelocationDistrict = value;
                this.OnPropertyChanged();
            }
        }
    

    



        public bool IsHouseholdRegistration { get; set; }
        public bool IsHouseholdUpdate { get; set; }
        public RegistrationMember Member { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }


        private readonly RegistrationValidator _validator;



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
                else if (_selectedIdenityType != null && _selectedIdenityType.Code == "Other")
                {
                    IsOtherDocumentType = true;

                }
                else
                {
                    IsOtherDocumentType = false;
                    IsICCDocumentType = false;
                }

                this.OnPropertyChanged();
            }
        }


        public bool IsICCDocumentType
        {
            get => isICCDocumentType;
            set { SetProperty(ref isICCDocumentType, value); }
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

        private bool _isHouseholdHead;
        public bool IsHouseholdHead
        {
            get => _isHouseholdHead;
            set => SetProperty(ref _isHouseholdHead, value);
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
                    IsNotHouseholdMember = false;
                    IsHouseholdMember = true;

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
                this.OnPropertyChanged();
            }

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
        public bool isCommunityResident;
        public bool IsCommunityResident
        {
            get => isCommunityResident;
            set { SetProperty(ref isCommunityResident, value); }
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
                }
                else
                {
                    IsCommunityResident = false;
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdFishingMembers
        {
            get => IsHouseholdMemberFishing;
            set => SetProperty(ref IsHouseholdMemberFishing, value);
        }

        private ObservableCollection<SystemCodeDetail> GetSelectedSourcesofIncome()
        {
            var selected = LoadedSourceOfIncome
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        private SystemCodeDetail _selectedMemberFishing;
        public SystemCodeDetail SelectedMemberFishing
        {
            get => _selectedMemberFishing;
            set
            {
                if (this._selectedMemberFishing == value) return;
                this._selectedMemberFishing = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedMovedLivingArrangement;
        public SystemCodeDetail SelectedMovedLivingArrangement
        {
            get => _selectedMovedLivingArrangement;
            set
            {
                if (this._selectedMovedLivingArrangement == value) return;
                this._selectedMovedLivingArrangement = value;
                this.OnPropertyChanged();
            }
        }

        [RelayCommand]
        private async Task SaveHouseHoldIncome()
        {
            try
            {
                IsBusy = true;
                Message = AppResources.Validating;

                var reg = this.Registration;

                var characteristics = this.HouseholdCharacteristics;

                var errorMessage = "";

                if (SelectedMainIncome != null)
                {
                    characteristics.MainIncomeSourceId = SelectedMainIncome.Id;
                }
                else
                {
                    errorMessage += AppResources.MainIncomeSource + "\n";
                }

                if (SelectedReceiveHumanitarianAid != null)
                {
                    characteristics.ReceivesHumanitarianAidId = SelectedReceiveHumanitarianAid.Id;
                    characteristics.PurchasesPhoneNumber = null;
                    SelectedUsesPhoneNumberForPurchases = null;
                }
               

                if (SelectedUsesPhoneNumberForPurchases != null)
                {
                    characteristics.PurchasesUsingMobilePhoneNumberId = SelectedUsesPhoneNumberForPurchases.Id;
                    characteristics.ReceivesHumanitarianAidId = null;
                    characteristics.DigitalPaymentsPhoneNumber = null;
                }

                if (SelectedMovedLivingArrangement != null)
                {
                    characteristics.ChangeLivingArrangementId = SelectedMovedLivingArrangement.Id;
                }
                else
                {
                    errorMessage += AppResources.LivingArrangment + "\n";
                }

                if (SelectedMemberFishing != null)
                {
                    characteristics.AnyMemberFishId = SelectedMemberFishing.Id;
                }
                else
                {
                    errorMessage += AppResources.HouseholdEngagedFishing + "\n";
                }

                var validatesoourceofIncome = GetSelectedSourcesofIncome();

                if (validatesoourceofIncome.Count() < 1)
                {
                    errorMessage += AppResources.WhatareSourceOfIncome;
                }

                var checkMainIncome = validatesoourceofIncome.Where(x => x.Id == SelectedMainIncome.Id).Count();

                if (checkMainIncome < 1)
                {
                    errorMessage += AppResources.MainIncomeSource;
                }


                if (!string.IsNullOrEmpty(characteristics.PurchasesPhoneNumber))
                {
                    var mainNorm = NormalizePhone(characteristics.PurchasesPhoneNumber);
                    if (string.IsNullOrWhiteSpace(mainNorm))
                    {
                        errorMessage += AppResources.DayToDayPhoneNumberPurchases + "\n";
                    }
                    else if (mainNorm.Length != 9 || !mainNorm.All(char.IsDigit))
                    {
                        errorMessage += AppResources.MobilePhoneNumberLength + "\n";
                    }

                    characteristics.PurchasesPhoneNumber = ToFullPhone(characteristics.PurchasesPhoneNumber);
                }

                if (!string.IsNullOrEmpty(characteristics.DigitalPaymentsPhoneNumber))
                {
                    var mainNorm = NormalizePhone(characteristics.DigitalPaymentsPhoneNumber);
                    if (string.IsNullOrWhiteSpace(mainNorm))
                    {
                        errorMessage += AppResources.HumaniterianAidPhoneNumber + "\n";
                    }
                    else if (mainNorm.Length != 9 || !mainNorm.All(char.IsDigit))
                    {
                        errorMessage += AppResources.MobilePhoneNumberLength + "\n";
                    }

                    characteristics.DigitalPaymentsPhoneNumber = ToFullPhone(characteristics.DigitalPaymentsPhoneNumber);
                }




                if (characteristics != null && errorMessage == "")
                {
                    //Save the Household Characteristics
                    characteristics.HouseholdId = reg.Id;
                    characteristics.HouseholdIncomeProvided = true;
                    await App.Database.AddOrUpdateAsync(characteristics);

                    var householdIncomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", reg.Id.ToString());
                    if (householdIncomes.Any())
                        foreach (var item in householdIncomes)
                            App.Database.Delete(item);

                    var items = GetSelectedSourcesofIncome();
                    if (items.Any())
                    {
                        foreach (var item in items)
                        {
                            var selectedsourceofIncome = new HouseholdIncome
                            {
                                HouseholdId = Registration.Id,
                                IncomeTypeId = item.Id,
                            };
                            await App.Database.CreateAsync(selectedsourceofIncome);
                        }
                    }

                    //activate assets
                    reg.ActivateHouseholdAssets = true;
                    reg.ActivateSourceOfIncome = true;
                    await App.Database.UpdateAsync(reg);


                    IsBusy = false;
                    var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(HouseholdRegistrationsAssetsPage)}?{nameof(HouseholdRegistrationsAssetsPage.RegistrationId)}={Registration.Id}");

                }
                else
                {
                    if (errorMessage.Length > 0 )
                    {
                        await App.Current.MainPage.DisplayAlert(
                         title: AppResources.CheckDataTry,
                         message: errorMessage,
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
        }



        [RelayCommand]
       private async Task BackToHouseHoldHousing()
        {
            var reg = this.Registration;

            await Shell.Current.GoToAsync($"{nameof(HouseholdRegistrationsHousingPage)}?{nameof(HouseholdRegistrationsHousingPage.RegistrationId)}={reg.Id}");
        }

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

