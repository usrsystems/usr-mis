using Acr.UserDialogs;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
	
    public partial class HouseholdRegistrationsAssetsPageViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SystemCodeDetail> HasLandAccess = new ();
        public ObservableRangeCollection<SystemCodeDetail> UnitOfMeasure = new ();
        public ObservableRangeCollection<SystemCodeDetail> PastoralLandAccess = new();
        public ObservableRangeCollection<SystemCodeDetail> HasNonAgricultruralLand = new ();
        public ObservableRangeCollection<SystemCodeDetail> NonAgricultureUnitOfMeasure = new ();
        public ObservableRangeCollection<SystemCodeDetail> HasRealEstate = new ();
        public ObservableRangeCollection<SystemCodeDetail> HouseholdRaiseLivestock = new ();
        public ObservableRangeCollection<SystemCodeDetail> allLivestocks = new ();
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> allDurableGoods = new ();
        public ObservableRangeCollection<SystemCodeDetail> PrimarySchoolNearby = new ();
        public ObservableRangeCollection<SystemCodeDetail> QuranicPrimarySchoolNearby = new ();
        public ObservableRangeCollection<SystemCodeDetail> FacilityTravelTime = new();
        public ObservableRangeCollection<SystemCodeDetail> ClinicFrequency = new ();


        private bool hasIdentityType;
        private bool hasNonAgriculturalUnitsLand;
        private bool hasotherToilet;
        private bool isICCDocumentType = false;
        private bool hasLivestock;

        public HouseholdRegistrationsAssetsPageViewModel()
        {
           
            CaptureAssetPhotoCommand = new Command(DoCaptureAssetPhoto, () => MediaPicker.IsCaptureSupported);

            _validator = new RegistrationValidator();

           

        }

        public async Task InitializeAsync(int registrationId = 0)
        {

            HouseholdCharacteristics characteristics = null;

            IsEdit = false;

            if (registrationId > 0)
            {
                Registration = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());

                if (Registration != null)
                {
                    IsEdit = Registration != null;
                    Registration = Registration ?? new Registration { Id = registrationId };
                    Registration.CountryCode = "+252";
                    Registration.OtherCountryCode = "+252";

                    // Get HouseholdCharacteristics
                    HouseholdCharacteristics = await App.Database.GetTableRowAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", registrationId.ToString());

                    HouseholdCharacteristics ??= new HouseholdCharacteristics { HouseholdId = registrationId };

                    // Load Livestock
                    LoadedLivestocks.Clear();
                    var householdassets = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", registrationId.ToString());
                    var livestockstypes = await App.Database.SystemCodeDetailsGetByCodeAsync("Livestock");

                    if (householdassets?.Count > 0 && livestockstypes != null)
                    {
                        foreach (var item in livestockstypes)
                        {
                            item.Description = Translate(item.Code);
                            var asset = householdassets.FirstOrDefault(s => s.AssetId == item.Id);
                            item.amount = asset?.AssetNumber > 0 ? asset.AssetNumber : null;
                            LoadedLivestocks.Add(item);
                        }
                    }
                    else
                    {
                        var alllivestocks = await App.Database.SystemCodeDetailsGetByCodeAsync("Livestock");
                        foreach (var item in alllivestocks)
                        {
                            item.Description = Translate(item.Code);
                            LoadedLivestocks.Add(item);
                        }
                    }

                    // Load Durable Goods
                    LoadedAllDurableGoods.Clear();
                    var durablegoods = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", registrationId.ToString());
                    var allldurablegoods = await  App.Database.SystemCodeDetailsGetByCodeAsync("Durable");
                    var allldurablegoodslist = new List<SelectableItemWrapper<SystemCodeDetail>>();

                    if (durablegoods?.Count > 0 && allldurablegoods != null)
                    {
                        foreach (var item in allldurablegoods)
                        {
                            item.Description = Translate(item.Code);

                            var asset = durablegoods.FirstOrDefault(s => s.AssetId == item.Id);
                            if (asset != null)
                            {
                                if (asset?.AssetPhoto != null && !string.IsNullOrWhiteSpace(asset.AssetPhoto))
                                {
                                    HasAssetPhoto = true;
                                    AssetImagePath = asset.AssetPhoto;
                                    SelectedAsset = asset;
                                }
                                else
                                {
                                    HasAssetPhoto = false;
                                }
                                allldurablegoodslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });
                            }
                            else
                            {
                                allldurablegoodslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                            }
                        }
                        LoadedAllDurableGoods.AddRange(allldurablegoodslist);
                    }
                    else
                    {
                        foreach (var item in allldurablegoods)
                        {
                            item.Description = Translate(item.Code);
                            allldurablegoodslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                        }
                        LoadedAllDurableGoods.AddRange(allldurablegoodslist);
                    }
                }
            }
            else
            {
                Registration = new Registration();
                IsHouseholdRegistration = true;
                HouseholdCharacteristics = new HouseholdCharacteristics();
                Registration.CountryCode = "+252";
                Registration.OtherCountryCode = "+252";

                var alllivestocks = await App.Database.SystemCodeDetailsGetByCodeAsync("Livestock");
                foreach (var item in alllivestocks)
                {
                    item.Description = Translate(item.Code);
                    LoadedLivestocks.Add(item);
                }
            }

            // Common Lookups
            var hasrealestate = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in hasrealestate)
            {
                item.Description = Translate(item.Code);
                LoadedHasRealEstate.Add((SystemCodeDetail)item);
                LoadedHouseholdRaiseLivestock.Add((SystemCodeDetail)item);
                LoadedPrimarySchoolNearby.Add((SystemCodeDetail)item);
                LoadedHasLandAccess.Add((SystemCodeDetail)item);
                LoadedHasNonAgriculturalLand.Add((SystemCodeDetail)item);
                LoadedAccessPostoralLand.Add((SystemCodeDetail)item);
            }

            var unitofmeasure = await App.Database.SystemCodeDetailsGetByCodeAsync("UnitOfMeasure");
            foreach (var item in unitofmeasure)
            {
                item.Description = Translate(item.Code);
                LoadLandUnitofMeasure.Add((SystemCodeDetail)item);
            }


            var HealthFacilityTime = await App.Database.SystemCodeDetailsGetByCodeAsync("Health Facility Travel Time");
            foreach (var item in HealthFacilityTime)
            {
                item.Description = Translate(item.Code);
                LoadedHealthFacilityTravelTime.Add((SystemCodeDetail)item);
            }

            //LoadUnitOfNonAgricultureMeasure
            var nonagricultureunitofmeasure = await App.Database.SystemCodeDetailsGetByCodeAsync("UnitOfMeasure");
            foreach (var item in nonagricultureunitofmeasure)
            {
                item.Description = Translate(item.Code);
                LoadNonAgricultureLandUnitofMeasure.Add((SystemCodeDetail)item);
            }

            if (HouseholdCharacteristics != null)
            {
                SelectedRaiseLivestock = LoadedHouseholdRaiseLivestock.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HouseHoldRaiseLivestockId);
                SelectedNonAgricultureUnitOfMeasure = LoadNonAgricultureLandUnitofMeasure.FirstOrDefault(x => x.Id == HouseholdCharacteristics.NonAgriculturalLandUnitOfMeasureId);
                SelectedHasRealEstate = LoadedHasRealEstate.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HasRealEstateId);
                SelectedHasLandAccess = LoadedHasLandAccess.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HasLandAccessId);
                SelectedUnitOfMeasure = LoadLandUnitofMeasure.FirstOrDefault(x => x.Id == HouseholdCharacteristics.UnitOfMeasureId);
                SelectedHasNonAgriculturalLand = LoadedHasNonAgriculturalLand.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HasNonAgriculturalLandId);
                SelectedAccessPastoralLand = LoadedAccessPostoralLand.FirstOrDefault(x => x.Id == HouseholdCharacteristics.LandOwnershipId);
            }
        }


        public ICommand CaptureAssetPhotoCommand { get; }
        private async void DoCaptureAssetPhoto()
        {
            try
            {
                if (SelectedAssetPhoto != null)
                {
                    var photo = await MediaPicker.CapturePhotoAsync();

                    AssetImagePath = await LoadPhotoAsync(photo);

                    // Show loading while GPS is being fetched
                    UserDialogs.Instance.ShowLoading("Detecting GPS Coordinates...", MaskType.Black);
                    //setup the location accuracy
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    var location = await Geolocation.GetLocationAsync(request);
                    if (location == null)
                    {
                        await App.Current.MainPage.DisplayAlert(Constants.LocationNullError, AppResources.Error, AppResources.OK);

                        return;
                    }
                    if (location.IsFromMockProvider)
                    {
                        await App.Current.MainPage.DisplayAlert(Constants.LocationMockError, AppResources.Error, AppResources.OK);
                        return;
                    }

                    // Always hide loading when done
                    UserDialogs.Instance.HideLoading();


                    SelectedAsset = new HouseholdAsset();
                    SelectedAsset.AssetId = SelectedAssetPhoto.Id;
                    SelectedAsset.AssetPhoto = AssetImagePath;
                    SelectedAsset.GpsLatitude = Convert.ToString(location.Latitude);
                    SelectedAsset.GpsLongitude = Convert.ToString(location.Longitude);
                    SelectedAsset.GpsAltitude = Convert.ToString(location.Altitude);

                    Console.WriteLine($"CapturePhotoAsync COMPLETED: {AssetImagePath}");
                }else
                {
                    Console.WriteLine($"Missing Asset Photo");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedClinicFrequency
        {
            get => ClinicFrequency;
            set => SetProperty(ref ClinicFrequency, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHealthFacilityTravelTime
        {
            get => FacilityTravelTime;
            set => SetProperty(ref FacilityTravelTime, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedQuranicPrimarySchoolNearby
        {
            get => QuranicPrimarySchoolNearby;
            set => SetProperty(ref QuranicPrimarySchoolNearby, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedPrimarySchoolNearby
        {
            get => PrimarySchoolNearby;
            set => SetProperty(ref PrimarySchoolNearby, value);
        }
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllDurableGoods
        {
            get { return allDurableGoods; }
            set => SetProperty(ref allDurableGoods, value);
        }


        private SystemCodeDetail _selectedRaiseLivestock;

        public SystemCodeDetail SelectedRaiseLivestock
        {
            get => _selectedRaiseLivestock;
            set
            {
                if (this._selectedRaiseLivestock == value) return;
                this._selectedRaiseLivestock = value;

                if (_selectedRaiseLivestock != null && _selectedRaiseLivestock.Code == "Yes")
                {
                    HasLivestock = _selectedRaiseLivestock.Code == "Yes";
                }
                else
                {
                    HasLivestock = false;
                }

                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLivestocks
        {
            get { return allLivestocks; }
            set => SetProperty(ref allLivestocks, value);
        }

        public bool HasLivestock
        {
            get => hasLivestock;
            set { SetProperty(ref hasLivestock, value); }
        }
        
        public ObservableRangeCollection<SystemCodeDetail> LoadedHasLandAccess
        {
            get => HasLandAccess;
            set => SetProperty(ref HasLandAccess, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadLandUnitofMeasure
        {
            get => UnitOfMeasure;
            set => SetProperty(ref UnitOfMeasure, value);
        }


        private SystemCodeDetail _selectedHasLandAccess;
        public SystemCodeDetail SelectedHasLandAccess
        {
            get => _selectedHasLandAccess;
            set
            {
                if (this._selectedHasLandAccess == value) return;
                this._selectedHasLandAccess = value;
                if (_selectedHasLandAccess != null && _selectedHasLandAccess.Code == "Yes")
                {
                    HasAgricultruralLand = _selectedHasLandAccess.Code == "Yes";
                }
                else
                {
                    HasAgricultruralLand = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHasRealEstate;
        public SystemCodeDetail SelectedHasRealEstate
        {
            get => _selectedHasRealEstate;
            set
            {
                if (this._selectedHasRealEstate == value) return;
                this._selectedHasRealEstate = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdRaiseLivestock
        {
            get => HouseholdRaiseLivestock;
            set => SetProperty(ref HouseholdRaiseLivestock, value);
        }


        private SystemCodeDetail _selectedNonAgricultureUnitOfMeasure;
        public SystemCodeDetail SelectedNonAgricultureUnitOfMeasure
        {
            get => _selectedNonAgricultureUnitOfMeasure;
            set
            {
                if (this._selectedNonAgricultureUnitOfMeasure == value) return;
                this._selectedNonAgricultureUnitOfMeasure = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasRealEstate
        {
            get => HasRealEstate;
            set => SetProperty(ref HasRealEstate, value);
        }

        private bool hasAgricultruralLand;
        public bool HasAgricultruralLand
        {
            get => hasAgricultruralLand;
            set { SetProperty(ref hasAgricultruralLand, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasNonAgriculturalLand
        {
            get => HasNonAgricultruralLand;
            set => SetProperty(ref HasNonAgricultruralLand, value);
        }

        private SystemCodeDetail _selectedHasNonAgriculturalLand;
        public SystemCodeDetail SelectedHasNonAgriculturalLand
        {
            get => _selectedHasNonAgriculturalLand;
            set
            {
                if (this._selectedHasNonAgriculturalLand == value) return;
                this._selectedHasNonAgriculturalLand = value;
                if (_selectedHasNonAgriculturalLand != null && _selectedHasNonAgriculturalLand.Code == "Yes")
                {

                    HasNonAgriculturalUnitsLand = _selectedHasNonAgriculturalLand.Code == "Yes";
                }
                else
                {
                    HasNonAgriculturalUnitsLand = false;

                }
                this.OnPropertyChanged();
            }
        }

        public bool HasNonAgriculturalUnitsLand
        {
            get => hasNonAgriculturalUnitsLand;
            set { SetProperty(ref hasNonAgriculturalUnitsLand, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadNonAgricultureLandUnitofMeasure
        {
            get => NonAgricultureUnitOfMeasure;
            set => SetProperty(ref NonAgricultureUnitOfMeasure, value);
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

                    if (_selectedMainIncome.Code== "Other")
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

        

        private SystemCodeDetail _selectedAccessPastoralLand;
        public SystemCodeDetail SelectedAccessPastoralLand
        {
            get => _selectedAccessPastoralLand;
            set
            {
                if (this._selectedAccessPastoralLand == value) return;
                this._selectedAccessPastoralLand = value;
                this.OnPropertyChanged();
            }
        }

        private bool _otherLandTenure;
        public bool OtherLandTenure
        {
            get => _otherLandTenure;
            set => SetProperty(ref _otherLandTenure, value);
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
        private HouseholdAsset _selectedAsset;
        public HouseholdAsset SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                if (this._selectedAsset == value) return;
                this._selectedAsset = value;
                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedAssetPhoto;
        public SystemCodeDetail SelectedAssetPhoto
        {
            get => _selectedAssetPhoto;
            set
            {
                if (this._selectedAssetPhoto == value) return;
                this._selectedAssetPhoto = value;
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

        private string assetImagePath;

        public string AssetImagePath
        {
            get => assetImagePath;

            set
            {
                SetProperty(ref assetImagePath, value);
                HasAssetPhoto = assetImagePath != null;
            }
        }

        private bool _allowAssetPhoto;
        public bool AllowAssetPhoto
        {
            get => _allowAssetPhoto;
            set => SetProperty(ref _allowAssetPhoto, value);
        }

        private bool _hasAssetPhoto;

        public bool HasAssetPhoto
        {
            get => _hasAssetPhoto;
            set => SetProperty(ref _hasAssetPhoto, value);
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


        public ObservableRangeCollection<SystemCodeDetail> LoadedAccessPostoralLand
        {
            get => PastoralLandAccess;
            set => SetProperty(ref PastoralLandAccess, value);
        }


        private SystemCodeDetail _selectedUnitOfMeasure;
        public SystemCodeDetail SelectedUnitOfMeasure
        {
            get => _selectedUnitOfMeasure;
            set
            {
                if (this._selectedUnitOfMeasure == value) return;
                this._selectedUnitOfMeasure = value;
                this.OnPropertyChanged();
            }
        }

        private ObservableCollection<SystemCodeDetail> GetKeyedLivestockAmount()
        {
            var selected = LoadedLivestocks.Where(x=>x.amount > 0).ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        private ObservableCollection<SelectableItemWrapper<SystemCodeDetail>> GetKeyedDurableGoodsAmount()
        {
            var selected = LoadedAllDurableGoods.Where(x => x.IsSelected ==true).ToList();
            return new ObservableCollection<SelectableItemWrapper<SystemCodeDetail>>(selected);
        }
        public SystemCodeDetail GetRandomDurableGood()
        {
            var selectedAssets = LoadedAllDurableGoods.Where(x => x.IsSelected == true 
               && (x.Item.Code == "Air conditioner" || x.Item.Code == "Refrigerator"
               || x.Item.Code == "WashingMachine"
               || x.Item.Code == "ElectricStove"
               || x.Item.Code == "GasStove"
               || x.Item.Code == "Cupboard"
               || x.Item.Code == "TV"
               || x.Item.Code == "ComputerEquipment"
               || x.Item.Code == "CellularPhone"
               || x.Item.Code == "SmartPhone"
               || x.Item.Code == "Generator"))
                .ToList();

            if (selectedAssets.Count == 0)
                return null;

            Random random = new Random();
            int index = random.Next(selectedAssets.Count);
            HasAssetPhoto = false;
            AssetImagePath = string.Empty;

            return selectedAssets[index].Item;
        }


        [RelayCommand]
         private async Task SaveHouseHoldAssets()
        {
            try
            {
                IsBusy = true;
                Message = AppResources.Validating;

                var reg = this.Registration;

                var applicant = this.Member;

                var verificationreg = this.VerificationVisitHousehold;

                var characteristics = this.HouseholdCharacteristics;

                var errorMessage = "";

                var boleanoptionyes = App.Database.SystemCodeDetailGetByCode("BA", "Yes");

                if (SelectedHasLandAccess != null)
                {
                    characteristics.HasLandAccessId = SelectedHasLandAccess.Id;
                }
                else
                {
                    errorMessage += AppResources.HasLandAccess + "\n";
                }

                if (SelectedHasLandAccess != null)
                {
                    if (SelectedHasLandAccess.Id == boleanoptionyes.Id)
                    {

                        if (characteristics.TotalPlotsArea == null)
                        {
                            errorMessage += AppResources.TotalPlotArea + "\n";
                        }
                        if (SelectedUnitOfMeasure != null)
                        {
                            characteristics.UnitOfMeasureId = SelectedUnitOfMeasure.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.LandUnitofMeasure + "\n";
                        }
                    }
                }

                if (SelectedUnitOfMeasure != null)
                {
                    characteristics.UnitOfMeasureId = SelectedUnitOfMeasure.Id;
                }

                if (SelectedAccessPastoralLand != null)
                {
                    characteristics.LandOwnershipId = SelectedAccessPastoralLand.Id;
                }
                else
                {
                    errorMessage += AppResources.AccessToPastoralLand + "\n";
                }

                if (SelectedRaiseLivestock != null)
                {
                    characteristics.HouseHoldRaiseLivestockId = SelectedRaiseLivestock.Id;
                }
                else
                {
                    errorMessage += AppResources.HouseholdOwnLivestock + "\n";
                }

                if (SelectedHasNonAgriculturalLand != null)
                {
                    characteristics.HasNonAgriculturalLandId = SelectedHasNonAgriculturalLand.Id;
                }
                else
                {
                    errorMessage += AppResources.AccessAnyOtherLand + "\n";
                }

                if (SelectedHasRealEstate != null)
                {
                    characteristics.HasRealEstateId = SelectedHasRealEstate.Id;
                }
                else
                {
                    errorMessage += AppResources.HasRealEstate + "\n";
                }
                if (SelectedRaiseLivestock != null && SelectedRaiseLivestock.Code == "Yes")
                {
                    var livestockitems = GetKeyedLivestockAmount();
                    //sum the number of livestock
                    var totallivestocks = livestockitems.Sum(x => x.amount);
                    if (totallivestocks < 1)
                    {
                        errorMessage += "Please provide the number of Livestock or poultry owned \n";
                    }
                }
                
                if (characteristics != null && errorMessage == "")
                {
                    //Save the Household Characteristics
                    characteristics.HouseholdAssetsProvided = true;
                    characteristics.HouseholdId = reg.Id;

                    await App.Database.AddOrUpdateAsync(characteristics);

                    //Add Live LiveStockItems
                    var allAssetsDelete = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", reg.Id.ToString());
                    if (allAssetsDelete.Any())
                        foreach (var item in allAssetsDelete)
                            App.Database.Delete(item);


                    var livestockitems = GetKeyedLivestockAmount();

                    if (livestockitems.Any())
                    {
                        foreach (var item in livestockitems)
                        {
                            HouseholdAsset selectedlivestockitems = new();
                            selectedlivestockitems.Id = item.Id;
                            selectedlivestockitems.AssetId = item.Id;
                            selectedlivestockitems.AssetTypeId = item.SystemCodeId;
                            selectedlivestockitems.AssetNumber = (int)item.amount;
                            selectedlivestockitems.HouseholdId = Registration.Id;
                            await App.Database.CreateAsync(selectedlivestockitems);
                        }
                    }
                    

                    //Add DurableGoodsAmounts
                    var durablegoodsitems = GetKeyedDurableGoodsAmount();
                    if (durablegoodsitems.Any())
                    {
                        foreach (var asset in durablegoodsitems)
                        {
                            HouseholdAsset selectedlivestockitems = new();

                            if (SelectedAsset != null && SelectedAsset.AssetId == asset.Item.Id)
                            {
                                if (!string.IsNullOrEmpty(SelectedAsset.AssetPhoto))
                                {
                                    selectedlivestockitems.GpsAltitude = SelectedAsset.GpsAltitude;
                                    selectedlivestockitems.GpsLatitude = SelectedAsset.GpsLatitude;
                                    selectedlivestockitems.GpsLongitude = SelectedAsset.GpsLongitude;
                                    selectedlivestockitems.AssetPhoto = SelectedAsset.AssetPhoto;
                                }
                                else
                                {
                                    errorMessage += $"Please provide a photo of {asset.Item.Description} \n";
                                }
                            }

                            selectedlivestockitems.AssetId = asset.Item.Id;
                            selectedlivestockitems.AssetTypeId = asset.Item.SystemCodeId;
                            selectedlivestockitems.HouseholdId = Registration.Id;

                            await App.Database.CreateAsync(selectedlivestockitems);
                        }
                    }

                    //activate services
                    reg.ActivateHouseholdService = true;
                    reg.ActivateHouseholdAssets = true;
                    await App.Database.UpdateAsync(reg);


                    IsBusy = false;
                    var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(HouseholdRegistrationServices)}?{nameof(HouseholdRegistrationServices.RegistrationId)}={Registration.Id}");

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
        }


        [RelayCommand]
        private async Task BacktoSourceOfIncome()
        {
            var reg = this.Registration;
            await Shell.Current.GoToAsync($"{nameof(HouseholdSourceOfIncomepage)}?{nameof(HouseholdSourceOfIncomepage.RegistrationId)}={reg.Id}");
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

