using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Popups;
using USR.Mobile.Rules;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{

    public partial class HouseholdRegistrationDisplacementPageViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdReturnee = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpCamps = new();
        public ObservableRangeCollection<SystemCodeDetail> IsIDHousehold = new();
        public ObservableRangeCollection<SystemCodeDetail> IDPHouseholdDuration = new();
        public ObservableRangeCollection<SystemCodeDetail> IsLivingInIDCamp = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpReturningAreas = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpReturningCountries = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdRefugee = new();
        public ObservableRangeCollection<SystemCodeDetail> allRefugeeOriginCountries = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMoved = new();
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _allMonthsAway = new();
        public ObservableRangeCollection<SystemCodeDetail> IsNonLivingInIDCamp = new();
        public ObservableRangeCollection<RegistrationCentres> RegistrationCentres = new ();
        public ObservableRangeCollection<RegistrationPeriod> RegistrationPeriods = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantMemberOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> ApplicantRelationshipOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantHead = new();
        public ObservableRangeCollection<SystemCodeDetail> residesInCommmunity = new();
        public ObservableRangeCollection<District> Districts = new();
        public ObservableRangeCollection<Village> Villages = new();
        public ObservableRangeCollection<Community> Communities = new();
        public ObservableRangeCollection<State> States = new();
        public ObservableRangeCollection<State> relocationStates = new();
        public ObservableRangeCollection<State> allStates = new();
        public ObservableRangeCollection<Regions> Regions = new();
        private bool hasIdentityType;
        private bool isICCDocumentType = false;

        public HouseholdRegistrationDisplacementPageViewModel()
        {

            _validator = new RegistrationValidator(); 

            CaptureICCPhotoCommand = new Command(DoCaptureICCPhoto, () => MediaPicker.IsCaptureSupported);


            IDPCampNameSelectedCommand = new Command(name => ExecuteIDPCampSelectedCommand(name as SystemCodeDetail));

        }

        public async Task InitializeAsync(int registrationId)
        {
            if (registrationId > 0)
            {
                Registration = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());

                if (Registration != null)
                {
                    IsEdit = true;

                    IsHouseholdRegistration = Registration.TypeId == 1;

                    // Load HouseholdCharacteristics
                    var characteristics = await App.Database.GetTableRowAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", registrationId.ToString());
                    HouseholdCharacteristics = characteristics ?? new HouseholdCharacteristics { HouseholdId = registrationId };

                }
            }
            else
            {
                // new registration defaults
                Registration = new Registration
                {
                    CountryCode = "+252",
                    OtherCountryCode = "+252"
                };
                IsHouseholdRegistration = true;
                HouseholdCharacteristics = new HouseholdCharacteristics();
            }

            var IsIDPHousehold = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in IsIDPHousehold)
            {
                item.Description = Translate(item.Code);
                LoadedIsIdpHousehold.Add((SystemCodeDetail)item);
            }

            var IDPDuration = await App.Database.SystemCodeDetailsGetByCodeAsync("IDPYears");
            foreach (var item in IDPDuration)
            {
                item.Description = Translate(item.Code);
                LoadedIdpHouseholdDuration.Add((SystemCodeDetail)item);
            }

            var IsLivingInIDPCamp = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in IsLivingInIDPCamp)
            {
                item.Description = Translate(item.Code);
                LoadedIsLivingInIdpCamp.Add((SystemCodeDetail)item);
            }


            var allstates = await App.Database.GetTableRowsAsync<State>("State");
            foreach (var state in allstates)
            {

                LoadedStates.Add((State)state);

            }

            var alldistricts = await App.Database.GetTableRowsAsync<District>("District");
            foreach (var district in alldistricts)
            {
                LoadedDistricts.Add((District)district);

            }

            var Enumerator = await App.Database.GetTableRowAsync<Enumerator>("Enumerator", "UserName", Settings.UserName.ToString());
            var allcommunities = await App.Database.GetTableRowsAsync<Community>("Community", "DistrictId", Enumerator.DistrictId.ToString());
            foreach (var communitydet in allcommunities)
            {
                LoadedCommunities.Add((Community)communitydet);
            }


            var allRegions = await App.Database.GetTableRowsAsync<Regions>("Regions");

            foreach (var state in allstates)
            {

                LoadedAllStates.Add((State)state);
            }

            foreach (var region in allRegions)
            {

                LoadedAllRegions.Add((Regions)region);
            }

            foreach (var district in alldistricts)
            {
                LoadedAllDistricts.Add((District)district);
            }

            foreach (var region in allRegions)
            {
                LoadedRelocationRegions.Add((Regions)region);
            }


            //LoadBooleanOptions
            var bololeanAnswers =await  App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in bololeanAnswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanAnswers.Add((SystemCodeDetail)item);
                LoadedIsApplicantHead.Add((SystemCodeDetail)item);
                LoadedHouseholdResideInCommunity.Add((SystemCodeDetail)item);
                LoadedIsNonLivingInIdpCamp.Add((SystemCodeDetail)item);
                LoadedHouseholdMoved.Add((SystemCodeDetail)item);
                LoadedIsApplicantMemeberOptions.Add((SystemCodeDetail)item);
                LoadedIsHouseHoldReturnee.Add((SystemCodeDetail)item);
                LoadedIsRefugeeOptions.Add((SystemCodeDetail)item);
            }
            var relationships = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
            foreach (var item in relationships)
            {
                item.Description = Translate(item.Code);
                LoadedApplicantRelationshipOptions.Add((SystemCodeDetail)item);
            }



            var existingidpCamps = await App.Database.SystemCodeDetailsGetByCodeAsync("IDPCamps");
            foreach (var item in existingidpCamps)
            {
                item.Description = Translate(item.Code);
                LoadedIdpCamps.Add((SystemCodeDetail)item);
            }

            var returningFromAreas = await App.Database.SystemCodeDetailsGetByCodeAsync("ReturneeFrom");
            foreach (var item in returningFromAreas)
            {
                item.Description = Translate(item.Code);
                LoadedIdpReturningAreas.Add((SystemCodeDetail)item);
            }


            var returningCountries = await App.Database.SystemCodeDetailsGetByCodeAsync("ReturneeCountry");
            foreach (var item in returningCountries)
            {
                item.Description = Translate(item.Code);
                LoadedIdpReturningCountries.Add((SystemCodeDetail)item);
            }

            var refugeeOriginCountries = await App.Database.SystemCodeDetailsGetByCodeAsync("RefugeeCountry");
            foreach (var item in refugeeOriginCountries)
            {
                item.Description = Translate(item.Code);
                LoadedRefugeeOriginCountries.Add((SystemCodeDetail)item);
            }


            foreach (var state in allstates)
            {
                LoadedRelocationStates.Add((State)state);
            }


            if (HouseholdCharacteristics != null)
            {
                SelectedIsIdpHousehold = LoadedIsIdpHousehold.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsIdpHouseholdId) ?? null;
                SelectedRelocationState = LoadedRelocationStates.FirstOrDefault(x => x.Id == HouseholdCharacteristics.OriginStateId) ?? null;
                SelectedRelocationRegion = LoadedRelocationRegions.FirstOrDefault(x => x.Id == HouseholdCharacteristics.OriginRegionId) ?? null;
                SelectedRelocationDistrict = LoadedRelocationDistricts.FirstOrDefault(x => x.Id == HouseholdCharacteristics.OriginDistrictId) ?? null;
                SelectedIsLivingInIdpCamp = LoadedIsLivingInIdpCamp.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsLivingInIdpCampId) ?? null;
                SelectedIdpCamp = LoadedIdpCamps.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IdpCampId) ?? null;
                SelectedIsHouseHoldReturnee = LoadedIsHouseHoldReturnee.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsHouseholdReturneeId) ?? null;
                SelectedIdpReturningArea = LoadedIdpReturningAreas.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReturneeFromId) ?? null;
                SelectedReturneeStateId = LoadedAllStates.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReturneeStateId) ?? null;
                SelectedReturningCountry = LoadedIdpReturningCountries.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReturneeCountryId) ?? null;
                SelectedIsRefugee = LoadedIsRefugeeOptions.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsRefugeeId) ?? null;
                SelectedRefugeeCountry = LoadedRefugeeOriginCountries.FirstOrDefault(x => x.Id == HouseholdCharacteristics.RefugeeCountryId) ?? null;
                SelectedHouseholdMovedCamp = LoadedHouseholdMoved.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ChangeLivingArrangementId) ?? null;
                SelectedIsNonLivingInIdpCamp = LoadedIsNonLivingInIdpCamp.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsNonIdpLivingAroundCampId) ?? null;
                SelectedReturneeRegionId = LoadedAllRegions.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReturneeRegionId) ?? null;
                SelectedReturneeDistrict = LoadedAllDistricts.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ReturneeDistrictId) ?? null;
                SelectedIDPCampNamePopup = LoadedIdpCamps.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IdpCampId) ?? null;
            }
        }

        public ObservableRangeCollection<RegistrationCentres> LoadedRegistrationCentres
        {
            get => RegistrationCentres;
            set => SetProperty(ref RegistrationCentres, value);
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsNonLivingInIdpCamp
        {
            get => IsNonLivingInIDCamp;
            set => SetProperty(ref IsNonLivingInIDCamp, value);
        }



        private SystemCodeDetail _selectedReturningCountry;
        public SystemCodeDetail SelectedReturningCountry
        {
            get => _selectedReturningCountry;
            set
            {
                if (this._selectedReturningCountry == value) return;
                this._selectedReturningCountry = value;

                if (SelectedIsHouseHoldReturnee != null && SelectedIsHouseHoldReturnee.Code=="Yes" && _selectedReturningCountry.Code == "Other")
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


        //IDP Camp Name
        public ICommand IDPCampNameSelectedCommand { get; }

        [RelayCommand]
        private async Task IDPCampNamePopup()
        {
            try
            {
                var popup = new ChooseIDPCamps(SelectedIDPCampNamePopup)
                {
                    IDPCampNameSelectedCommand = IDPCampNameSelectedCommand
                };

                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                if (result is SystemCodeDetail chosenName)
                {
                    SelectedIDPCampNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteIDPCampSelectedCommand(SystemCodeDetail idpCampName)
        {
            SelectedIDPCampNamePopup = idpCampName;
        }

        private SystemCodeDetail _selectedIDPCampNamePopup;
        public SystemCodeDetail SelectedIDPCampNamePopup
        {
            get => _selectedIDPCampNamePopup;
            set
            {
                if (this._selectedIDPCampNamePopup == value) return;
                this._selectedIDPCampNamePopup = value;
                if (_selectedIDPCampNamePopup != null)
                {
                    HouseholdCharacteristics.IdpCampId = _selectedIDPCampNamePopup.Id;
                }
                if (_selectedIDPCampNamePopup != null && _selectedIDPCampNamePopup.Code=="Other")
                {
                    IsOtherIdp = true;
                }
                else
                {
                    IsOtherIdp = false;
                }
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllMonthsAway
        {
            get { return _allMonthsAway; }
            set => SetProperty(ref _allMonthsAway, value);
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdMoved
        {
            get => IsHouseholdMoved;
            set => SetProperty(ref IsHouseholdMoved, value);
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedRefugeeOriginCountries
        {
            get => allRefugeeOriginCountries;
            set => SetProperty(ref allRefugeeOriginCountries, value);

        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsRefugeeOptions
        {
            get => IsHouseholdRefugee;
            set => SetProperty(ref IsHouseholdRefugee, value);

        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpReturningCountries
        {
            get => allIdpReturningCountries;
            set => SetProperty(ref allIdpReturningCountries, value);

        }

        private District _selectedReturneeDistrict;
        public District SelectedReturneeDistrict
        {
            get => _selectedReturneeDistrict;
            set
            {
                if (this._selectedReturneeDistrict == value) return;
                this._selectedReturneeDistrict = value;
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

        private Regions _selectedReturneeRegionId;
        public Regions SelectedReturneeRegionId
        {
            get => _selectedReturneeRegionId;
            set
            {
                if (this._selectedReturneeRegionId == value) return;
                this._selectedReturneeRegionId = value;

                if (_selectedReturneeRegionId != null)
                {
                    LoadedAllDistricts.Clear();
                    var allDistricts = App.Database.GetTableRows<District>("District").Where(c => c.RegionId == _selectedReturneeRegionId.Id).ToList();
                    if (allDistricts != null)
                    {
                        LoadedAllDistricts.AddRange(allDistricts);

                    }

                }

                this.OnPropertyChanged();
            }
        }
        private State _selectedReturneeStateId;
        public State SelectedReturneeStateId
        {
            get => _selectedReturneeStateId;
            set
            {
                if (this._selectedReturneeStateId == value) return;
                this._selectedReturneeStateId = value;

                if (_selectedReturneeStateId != null)
                {
                    LoadedAllRegions.Clear();
                    var allRegions = App.Database.GetTableRows<Regions>("Regions").Where(c => c.StateId == _selectedReturneeStateId.Id).ToList();
                    if (allRegions != null)
                    {
                        LoadedAllRegions.AddRange(allRegions);

                        LoadedAllDistricts.Clear();
                        foreach (var region in allRegions)
                        {
                            var allDistricts = App.Database.GetTableRows<District>("District").Where(c => c.RegionId == region.Id).FirstOrDefault();
                            LoadedAllDistricts.Add(allDistricts);
                        } 
                    }

                }

                this.OnPropertyChanged();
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpReturningAreas
        {
            get => allIdpReturningAreas;
            set => SetProperty(ref allIdpReturningAreas, value);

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
                    IsOtherReturneeCountry = false;
                    IsNotSomaliaReturnee = false;
                    IsSomaliaReturnee = false;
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsHouseHoldReturnee
        {
            get => IsHouseholdReturnee;
            set => SetProperty(ref IsHouseholdReturnee, value);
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
        private bool isOtherIdp;
        public bool IsOtherIdp
        {
            get => isOtherIdp;
            set
            {
                SetProperty(ref isOtherIdp, value);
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

                }

                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedIdpHouseholdDuration;
        public SystemCodeDetail SelectedIdpHouseholdDuration
        {
            get => _selectedIdpHouseholdDuration;
            set
            {
                if (this._selectedIdpHouseholdDuration == value) return;
                this._selectedIdpHouseholdDuration = value;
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
                if (_selectedIdpCamp != null && _selectedIdpCamp.Code == "Other")
                {
                    IsOtherIdp = true;

                }
                else
                {
                    IsOtherIdp = false;

                }
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpCamps
        {
            get => allIdpCamps;
            set => SetProperty(ref allIdpCamps, value);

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


        public ObservableRangeCollection<SystemCodeDetail> LoadedIsLivingInIdpCamp
        {
            get => IsLivingInIDCamp;
            set => SetProperty(ref IsLivingInIDCamp, value);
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsIdpHousehold
        {
            get => IsIDHousehold;
            set => SetProperty(ref IsIDHousehold, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpHouseholdDuration
        {
            get => IDPHouseholdDuration;
            set => SetProperty(ref IDPHouseholdDuration, value);
        }


        public ObservableRangeCollection<District> LoadedRelocationDistricts
        {
            get => Districts;
            set => SetProperty(ref Districts, value);
        }

        private Regions _selectedRelocationRegion;
        public Regions SelectedRelocationRegion
        {
            get => _selectedRelocationRegion;
            set
            {
                if (this._selectedRelocationRegion == value) return;
                this._selectedRelocationRegion = value;

                if (_selectedRelocationRegion != null)
                {
                    LoadedRelocationDistricts.Clear();
                    var allDistricts = App.Database.GetTableRows<District>("District").Where(c => c.RegionId == _selectedRelocationRegion.Id).ToList();
                    if (allDistricts != null)
                    {
                        LoadedRelocationDistricts.AddRange(allDistricts);
                    }

                }

                this.OnPropertyChanged();
            }
        }


        public ObservableRangeCollection<State> LoadedRelocationStates
        {
            get { return relocationStates; }
            set => SetProperty(ref relocationStates, value);
        }


        private State _selectedRelocationState;
        public State SelectedRelocationState
        {
            get => _selectedRelocationState;
            set
            {
                if (this._selectedRelocationState == value) return;
                this._selectedRelocationState = value;

                if (_selectedRelocationState != null)
                {
                    LoadedRelocationRegions.Clear();
                    var allRegions = App.Database.GetTableRows<Regions>("Regions").Where(c => c.StateId == _selectedRelocationState.Id).ToList();
                    if (allRegions != null)
                    {
                        LoadedRelocationRegions.AddRange(allRegions);

                        LoadedRelocationDistricts.Clear();
                        foreach ( var region in allRegions)
                        {
                            var allDistricts = App.Database.GetTableRows<District>("District").Where(c => c.RegionId == region.Id).ToList();
                            if (allDistricts != null)
                            {
                                LoadedRelocationDistricts.AddRange(allDistricts);
                            }
                        }
                    }

                }

                this.OnPropertyChanged();
            }
        }

        public bool IsHouseholdRegistration { get; set; }
        public bool IsHouseholdUpdate { get; set; }
        public RegistrationMember Member { get; set; }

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

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdResideInCommunity
        {
            get => residesInCommmunity;
            set => SetProperty(ref residesInCommmunity, value);
        }

        public ObservableRangeCollection<State> LoadedAllStates
        {
            get { return allStates; }
            set => SetProperty(ref allStates, value);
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




        public ObservableRangeCollection<Regions> LoadedRelocationRegions
        {
            get { return Regions; }
            set => SetProperty(ref Regions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedApplicantRelationshipOptions
        {
            get => ApplicantRelationshipOptions;
            set => SetProperty(ref ApplicantRelationshipOptions, value);
        }

        private readonly RegistrationValidator _validator;

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantMemeberOptions
        {
            get => IsApplicantMemberOptions;
            set => SetProperty(ref IsApplicantMemberOptions, value);
        }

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

        public ObservableRangeCollection<Community> LoadedCommunities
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
                        else
                        {
                            SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == SelectedRegistrationCentre.DistrictId) ?? null;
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

        public ICommand CaptureICCPhotoCommand { get; }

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


        [RelayCommand]
        private async Task SaveHouseHoldDisplacement()
        {
            try
            {
                IsBusy = true;
                Message = AppResources.Validating;

                var reg = this.Registration;

                var characteristics = this.HouseholdCharacteristics;

                var errorMessage = "";
                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                //Household Characteristics
                if (SelectedIsIdpHousehold != null)
                {
                    characteristics.IsIdpHouseholdId = SelectedIsIdpHousehold.Id;

                    if (SelectedIsIdpHousehold.Code=="Yes")
                    {
                        if(characteristics.YearsDisplaced == null)
                        {
                            errorMessage += AppResources.IDPYears + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.IsIdphousehold + "\n";
                }

                if (SelectedIsLivingInIdpCamp != null)
                {
                    characteristics.IsLivingInIdpCampId = SelectedIsLivingInIdpCamp.Id;
                }


                if (SelectedIsHouseHoldReturnee != null)
                {
                    characteristics.IsHouseholdReturneeId = SelectedIsHouseHoldReturnee.Id;
                }


                if (SelectedIsNonLivingInIdpCamp != null)
                {
                    characteristics.IsNonIdpLivingAroundCampId = SelectedIsNonLivingInIdpCamp.Id;
                }

                //if (SelectedIdpCamp != null)
                //{
                //    characteristics.IdpCampId = SelectedIdpCamp.Id;
                //}

                if (SelectedIDPCampNamePopup != null)
                {
                    characteristics.IdpCampId = SelectedIDPCampNamePopup.Id;
                }

                if (SelectedReturneeDistrict != null)
                {
                    characteristics.ReturneeDistrictId = SelectedReturneeDistrict.Id;
                }

                if (SelectedReturneeStateId != null)
                {
                    characteristics.ReturneeStateId = SelectedReturneeStateId.Id;
                }

                if (SelectedReturneeRegionId != null)
                {
                    characteristics.ReturneeRegionId = SelectedReturneeRegionId.Id;
                }
                
                if (SelectedRelocationRegion != null)
                {
                    characteristics.OriginRegionId = SelectedRelocationRegion.Id;
                }

                if (SelectedRelocationState != null)
                {
                    characteristics.OriginStateId = SelectedRelocationState.Id;
                }

                if (SelectedRelocationDistrict != null)
                {
                    characteristics.OriginDistrictId = SelectedRelocationDistrict.Id;
                }

                if (SelectedReturningCountry != null)
                {
                    characteristics.ReturneeCountryId = SelectedReturningCountry.Id;
                }

                if (SelectedIdpReturningArea != null)
                {
                    characteristics.ReturneeFromId = SelectedIdpReturningArea.Id;
                }

                if (SelectedRefugeeCountry != null)
                {
                    characteristics.RefugeeCountryId = SelectedRefugeeCountry.Id;
                }

                if (SelectedIsRefugee != null)
                {
                    characteristics.IsRefugeeId = SelectedIsRefugee.Id;
                }

                if (characteristics != null && errorMessage == "")
                {
                    characteristics.DisplacementProvided = true;
                    characteristics.HouseholdId = reg.Id;
                    await App.Database.AddOrUpdateAsync(characteristics);


                    //Activate the reg
                    reg.ActivateHouseholdHousing = true;
                    reg.ActivateDisplacement = true;
                    await App.Database.AddOrUpdateAsync(reg);

                    IsBusy = false;
                    var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(HouseholdRegistrationsHousingPage)}?{nameof(HouseholdRegistrationsHousingPage.RegistrationId)}={Registration.Id}");

                }
                else
                {
                    if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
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
        }

        [RelayCommand]
        private async Task BackToHouseHoldMembers()
        {
            var reg = this.Registration;
            await Shell.Current.GoToAsync($"{nameof(RegistrationMembersListPage)}?{nameof(RegistrationMembersListPage.RegistrationId)}={reg.Id}");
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

