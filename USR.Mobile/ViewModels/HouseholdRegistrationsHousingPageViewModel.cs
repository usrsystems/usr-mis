using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Rules;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels.DataDownload;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdRegistrationsHousingPageViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<SystemCodeDetail> DryWaterSource = new();
        public ObservableRangeCollection<SystemCodeDetail> DryWaterSourceSameAsRainySeason = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> HouseType = new();
        public ObservableRangeCollection<SystemCodeDetail> HouseOwnerShip = new();
        public ObservableRangeCollection<SystemCodeDetail> WaterSource = new();
        public ObservableRangeCollection<SystemCodeDetail> WaterSourceTime = new();
        public ObservableRangeCollection<SystemCodeDetail> ElectricitySource = new();
        public ObservableRangeCollection<SystemCodeDetail> LightingSource = new();
        public ObservableRangeCollection<SystemCodeDetail> EnergySource = new();
        public ObservableRangeCollection<SystemCodeDetail> HasToiletFacility = new();
        public ObservableRangeCollection<SystemCodeDetail> ToiletType = new();
        public ObservableRangeCollection<SystemCodeDetail> RoofTypes = new();
        public ObservableRangeCollection<SystemCodeDetail> IsToiletShared = new();
        public ObservableRangeCollection<SystemCodeDetail> FloorTypes = new();
        public ObservableRangeCollection<SystemCodeDetail> IsNomadHousehold = new();
        public ObservableRangeCollection<SystemCodeDetail> WallTypes = new();

        private bool isToiletFacility;

        private bool hasIdentityType;

        private bool isICCDocumentType = false;

        public HouseholdRegistrationsHousingPageViewModel()
        {
           
        }
        public async Task InitializeAsync(int registrationid=0)
        {

            IsEdit = false;

            if (registrationid > 0)
            {
                Registration = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationid.ToString());
          

                if (Registration != null)
                {
                    IsEdit = true;

                    IsHouseholdUpdate = Registration.TypeId == 3;
                    IsHouseholdRegistration = Registration.TypeId == 1;
                   
                    HouseholdCharacteristics = await App.Database.GetTableRowAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", registrationid.ToString());
                    if (HouseholdCharacteristics == null)
                    {
                        HouseholdCharacteristics = new HouseholdCharacteristics();
                    }
                }
            }
            else
            {
                Registration = new Registration { CountryCode = "+252", OtherCountryCode = "+252" };
                IsHouseholdRegistration = true;
                HouseholdCharacteristics = new HouseholdCharacteristics();
            }

            var toiletids = await App.Database.SystemCodeDetailsGetByCodeAsync("Toilet Type");
            foreach (var item in toiletids)
            {
                item.Description = Translate(item.Code);
                LoadedToiletTypes.Add((SystemCodeDetail)item);
            }

            var boolanswers = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
            foreach (var item in boolanswers)
            {
                item.Description = Translate(item.Code);
                LoadedHasToiletFacility.Add((SystemCodeDetail)item);
                LoadedBooleanAnswers.Add((SystemCodeDetail)item);
                LoadedDryWaterSourceSameAsRainySeason.Add((SystemCodeDetail)item);
                LoadedHouseholdToiletShared.Add((SystemCodeDetail)item);
            }


            var houseOwnership = await App.Database.SystemCodeDetailsGetByCodeAsync("HouseOwnership");
            foreach (var item in houseOwnership)
            {
                item.Description = Translate(item.Code);
                LoadedHouseOwnership.Add((SystemCodeDetail)item);
            }
            var watersource = await App.Database.SystemCodeDetailsGetByCodeAsync("WaterSource");
            foreach (var item in watersource)
            {
                item.Description = Translate(item.Code);
                LoadedWaterSource.Add((SystemCodeDetail)item);
            }


            var drywatersource = await App.Database.SystemCodeDetailsGetByCodeAsync("WaterSource");
            foreach (var item in drywatersource)
            {
                item.Description = Translate(item.Code);
                LoadedDryWaterSource.Add((SystemCodeDetail)item);
            }



            var watersourceTime = await App.Database.SystemCodeDetailsGetByCodeAsync("WaterSourceTime");
            foreach (var item in watersourceTime)
            {
                item.Description = Translate(item.Code);
                LoadedWaterSourceTime.Add((SystemCodeDetail)item);
            }

            var electricitySource = await App.Database.SystemCodeDetailsGetByCodeAsync("Electricity source");
            foreach (var item in electricitySource)
            {
                item.Description = Translate(item.Code);
                LoadedElectricitySource.Add((SystemCodeDetail)item);
            }

            var lightingSource = await App.Database.SystemCodeDetailsGetByCodeAsync("LightingSource");
            foreach (var item in lightingSource)
            {
                item.Description = Translate(item.Code);
                LoadedLightingSource.Add((SystemCodeDetail)item);
            }


            var walltypes = await App.Database.SystemCodeDetailsGetByCodeAsync("WallMaterials");
            foreach (var item in walltypes)
            {
                item.Description = Translate(item.Code);
                LoadedWallTypes.Add((SystemCodeDetail)item);
            }


            var cookingenergysource = await App.Database.SystemCodeDetailsGetByCodeAsync("CES");
            foreach (var item in cookingenergysource)
            {
                item.Description = Translate(item.Code);
                LoadedEnergySource.Add((SystemCodeDetail)item);
            }

            var houseTypes = await App.Database.SystemCodeDetailsGetByCodeAsync("HouseTypes");
            foreach (var item in houseTypes)
            {
                item.Description = Translate(item.Code);
                LoadedHouseType.Add((SystemCodeDetail)item);
            }

            var rooftypes = await App.Database.SystemCodeDetailsGetByCodeAsync("RoofMaterial");
            foreach (var item in rooftypes)
            {
                item.Description = Translate(item.Code);
                LoadedRoofTypes.Add((SystemCodeDetail)item);
            }


            var floortypes = await App.Database.SystemCodeDetailsGetByCodeAsync("FloorMaterial");
            foreach (var item in floortypes)
            {
                item.Description = Translate(item.Code);
                LoadedFloorTypes.Add((SystemCodeDetail)item);
            }

            // Restore selections
            if ( HouseholdCharacteristics != null)
            {
                SelectedHouseType = LoadedHouseType.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HouseTypeId);
                SelectedHouseOwnership = LoadedHouseOwnership.FirstOrDefault(x => x.Id == HouseholdCharacteristics.HouseOwnershipId);
                SelectedWaterSource = LoadedWaterSource.FirstOrDefault(x => x.Id == HouseholdCharacteristics.WaterSourceId);
                SelectedWaterSourceTime = LoadedWaterSourceTime.FirstOrDefault(x => x.Id == HouseholdCharacteristics.WaterSourceTimeId);
                SelectedElectricitySource = LoadedElectricitySource.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ElectricitySourceId);
                SelectedEnergySource = LoadedEnergySource.FirstOrDefault(x => x.Id == HouseholdCharacteristics.EnergySourceId);
                SelectedToiletType = LoadedToiletTypes.FirstOrDefault(x => x.Id == HouseholdCharacteristics.ToiletId);
                SelectedHouseholdSharedToilet = LoadedHouseholdToiletShared.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsToiletFacilitySharedOtherId);
                SelectedHouseholdRoofType = LoadedRoofTypes.FirstOrDefault(x => x.Id == HouseholdCharacteristics.RoofMaterialId);
                SelectedHouseholdFloorType = LoadedFloorTypes.FirstOrDefault(x => x.Id == HouseholdCharacteristics.FloorMaterialId);
                SelectedIsNomadHouhold = LoadedIsNomadHousehold.FirstOrDefault(x => x.Id == HouseholdCharacteristics.IsNomadHouseholdId);
                SelectedDryWaterSource = LoadedDryWaterSource.FirstOrDefault(x => x.Id == HouseholdCharacteristics.DrySeasonWaterSourceId);
                SelectedDryWaterSourceSameAsRainySeason = LoadedDryWaterSourceSameAsRainySeason.FirstOrDefault(x => x.Id == HouseholdCharacteristics.DrySeasonSameAsRainySeasonWaterSourceId);
                SelectedDrySeasonWaterSourceTime = LoadedWaterSourceTime.FirstOrDefault(x => x.Id == HouseholdCharacteristics.DrySeasonWaterSourceTimeId);
                SelectedLightingSource = LoadedLightingSource.FirstOrDefault(x => x.Id == HouseholdCharacteristics.LightingSourceId);
                SelectedHouseholdWallType = LoadedWallTypes.FirstOrDefault(x => x.Id == HouseholdCharacteristics.WallTypeId);
            }
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseType
        {
            get => HouseType;
            set => SetProperty(ref HouseType, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsNomadHousehold
        {
            get => IsNomadHousehold;
            set => SetProperty(ref IsNomadHousehold, value);
        }

        private bool _otherMainSourceOfCookingEnergy;
        public bool OtherMainSourceOfCookingEnergy
        {
            get => _otherMainSourceOfCookingEnergy;
            set => SetProperty(ref _otherMainSourceOfCookingEnergy, value);
        }

        private bool _otherSourceOfLightingSource;
        public bool OtherSourceOfLightingSource
        {
            get => _otherSourceOfLightingSource;
            set => SetProperty(ref _otherSourceOfLightingSource, value);
        }

        private SystemCodeDetail _selectedIsNomadHouhold;
        public SystemCodeDetail SelectedIsNomadHouhold
        {
            get => _selectedIsNomadHouhold;
            set
            {
                if (this._selectedIsNomadHouhold == value) return;
                this._selectedIsNomadHouhold = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedEnergySource;
        public SystemCodeDetail SelectedEnergySource
        {
            get => _selectedEnergySource;
            set
            {
                if (this._selectedEnergySource == value) return;
                this._selectedEnergySource = value;
                if (_selectedEnergySource != null && _selectedEnergySource.Code == "Other")
                {
                    OtherMainSourceOfCookingEnergy = value != null && value.Code == "Other";
                }
                else
                {
                    OtherMainSourceOfCookingEnergy = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedLightingSource;
        public SystemCodeDetail SelectedLightingSource
        {
            get => _selectedLightingSource;
            set
            {
                if (this._selectedLightingSource == value) return;
                this._selectedLightingSource = value;
                if (_selectedLightingSource != null && _selectedLightingSource.Code == "Other")
                {
                    OtherSourceOfLightingSource = value != null && value.Code == "Other";
                }
                else
                {
                    OtherSourceOfLightingSource = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedDryWaterSource;
        public SystemCodeDetail SelectedDryWaterSource
        {
            get => _selectedDryWaterSource;
            set
            {
                if (this._selectedDryWaterSource == value) return;
                this._selectedDryWaterSource = value;
                if (_selectedDryWaterSource != null && _selectedDryWaterSource.Code.Contains("Other"))
                {
                    OtherDryWaterSource = true;
                }
                else
                {
                    OtherDryWaterSource = false;
                }

                if (_selectedDryWaterSource != null && _selectedDryWaterSource.Code == "PipedWaterHome" || _selectedDryWaterSource.Code == "PipedWaterCompound")
                {
                    IsWalkingtoWaterSource = false;
                }
                else
                {
                    IsWalkingtoWaterSource = true;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedDryWaterSourceSameAsRainySeason;
        public SystemCodeDetail SelectedDryWaterSourceSameAsRainySeason
        {
            get => _selectedDryWaterSourceSameAsRainySeason;
            set
            {
                if (this._selectedDryWaterSourceSameAsRainySeason == value) return;
                this._selectedDryWaterSourceSameAsRainySeason = value;
                if (SelectedDryWaterSourceSameAsRainySeason != null && SelectedDryWaterSourceSameAsRainySeason.Code == "No")
                {
                    DrySeasonWaterSourceNotSameAsRainySeason = true;
                }
                else
                {
                    DrySeasonWaterSourceNotSameAsRainySeason = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedWaterSourceTime;
        public SystemCodeDetail SelectedWaterSourceTime
        {
            get => _selectedWaterSourceTime;
            set
            {
                if (this._selectedWaterSourceTime == value) return;
                this._selectedWaterSourceTime = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedDrySeasonWaterSourceTime;
        public SystemCodeDetail SelectedDrySeasonWaterSourceTime
        {
            get => _selectedDrySeasonWaterSourceTime;
            set
            {
                if (this._selectedDrySeasonWaterSourceTime == value) return;
                this._selectedDrySeasonWaterSourceTime = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHouseType;
        public SystemCodeDetail SelectedHouseType
        {
            get => _selectedHouseType;
            set
            {
                if (this._selectedHouseType == value) return;
                this._selectedHouseType = value;
                if (_selectedHouseType != null && _selectedHouseType.Code == "Other")
                {
                    OtherTypeOfHouse = value != null && value.Code == "Other";
                }
                else
                {
                    OtherTypeOfHouse = false;
                }

                if (_selectedHouseType != null && _selectedHouseType.Code == "Homeless" || _selectedHouseType.Code == "Tent")
                {
                    IsNotHomeless = false;
                }
                else
                {
                    IsNotHomeless = true;
                }


                this.OnPropertyChanged();
            }
        }
        private SystemCodeDetail _selectedHouseholdFloorType;
        public SystemCodeDetail SelectedHouseholdFloorType
        {
            get => _selectedHouseholdFloorType;
            set
            {
                if (this._selectedHouseholdFloorType == value) return;
                this._selectedHouseholdFloorType = value;
                if (_selectedHouseholdFloorType.Code.Contains("Other"))
                {
                    OtherFloorBool = true;
                }
                else
                {
                    OtherFloorBool = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHouseholdWallType;
        public SystemCodeDetail SelectedHouseholdWallType
        {
            get => _selectedHouseholdWallType;
            set
            {
                if (this._selectedHouseholdWallType == value) return;
                this._selectedHouseholdWallType = value;
                if (_selectedHouseholdWallType.Code.Contains("Other"))
                {
                    OtherWall = true;
                }
                else
                {
                    OtherWall = false;
                }
                this.OnPropertyChanged();
            }
        }

        private bool _isWalkingtoWaterSource;
        public bool IsWalkingtoWaterSource
        {
            get => _isWalkingtoWaterSource;
            set => SetProperty(ref _isWalkingtoWaterSource, value);
        }


        private bool _isHomeless;
        public bool IsHomeless
        {
            get => _isHomeless;
            set => SetProperty(ref _isHomeless, value);
        }

        private bool _isNotHomeless;
        public bool IsNotHomeless
        {
            get => _isNotHomeless;
            set => SetProperty(ref _isNotHomeless, value);
        }

        private bool _otherWall;
        public bool OtherWall
        {
            get => _otherWall;
            set => SetProperty(ref _otherWall, value);
        }

        private bool _otherFloor;
        public bool OtherFloorBool
        {
            get => _otherFloor;
            set => SetProperty(ref _otherFloor, value);
        }

        private bool _otherDryWaterSource;
        public bool OtherDryWaterSource
        {
            get => _otherDryWaterSource;
            set => SetProperty(ref _otherDryWaterSource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedFloorTypes
        {
            get => FloorTypes;
            set => SetProperty(ref FloorTypes, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedWallTypes
        {
            get => WallTypes;
            set => SetProperty(ref WallTypes, value);
        }


        private bool _otherRoof;
        public bool OtherRoofBool
        {
            get => _otherRoof;
            set => SetProperty(ref _otherRoof, value);
        }

        private SystemCodeDetail _selectedHouseholdRoofType;
        public SystemCodeDetail SelectedHouseholdRoofType
        {
            get => _selectedHouseholdRoofType;
            set
            {
                if (this._selectedHouseholdRoofType == value) return;
                this._selectedHouseholdRoofType = value;
                if (_selectedHouseholdRoofType.Code.Contains("Other"))
                {
                    OtherRoofBool = true;
                }
                else
                {
                    OtherRoofBool = false;
                }

                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLightingSource
        {
            get => LightingSource;
            set => SetProperty(ref LightingSource, value);

        }



        public ObservableRangeCollection<SystemCodeDetail> LoadedElectricitySource
        {
            get => ElectricitySource;
            set => SetProperty(ref ElectricitySource, value);

        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdToiletShared
        {
            get => IsToiletShared;
            set => SetProperty(ref IsToiletShared, value);
        }

        private bool _canShareToiletWithOthers;
        public bool CanShareToiletWithOthers
        {
            get => _canShareToiletWithOthers;
            set => SetProperty(ref _canShareToiletWithOthers, value);
        }

        private bool _isToiletSharedbyOthers;
        public bool IsToiletSharedbyOthers
        {
            get => _isToiletSharedbyOthers;
            set => SetProperty(ref _isToiletSharedbyOthers, value);
        }

        private SystemCodeDetail _selectedHouseholdSharedToilet;
        public SystemCodeDetail SelectedHouseholdSharedToilet
        {
            get => _selectedHouseholdSharedToilet;
            set
            {
                if (this._selectedHouseholdSharedToilet == value) return;
                this._selectedHouseholdSharedToilet = value;
                if (_selectedHouseholdSharedToilet != null && _selectedHouseholdSharedToilet.Code == "Yes")
                {
                    IsToiletSharedbyOthers = _selectedHouseholdSharedToilet.Code == "Yes";
                }
                else
                {
                    IsToiletSharedbyOthers = false;
                }
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedRoofTypes
        {
            get => RoofTypes;
            set => SetProperty(ref RoofTypes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedEnergySource
        {
            get => EnergySource;
            set => SetProperty(ref EnergySource, value);
        }
        private bool _otherMainSourceOfElectricity;
        public bool OtherMainSourceOfElectricity
        {
            get => _otherMainSourceOfElectricity;
            set => SetProperty(ref _otherMainSourceOfElectricity, value);
        }
        private SystemCodeDetail _selectedElectricitySource;
        public SystemCodeDetail SelectedElectricitySource
        {
            get => _selectedElectricitySource;
            set
            {
                if (this._selectedElectricitySource == value) return;
                this._selectedElectricitySource = value;
                if (_selectedElectricitySource != null && _selectedElectricitySource.Code == "Other")
                {
                    OtherMainSourceOfElectricity = value != null && value.Code == "Other";
                }
                else
                {
                    OtherMainSourceOfElectricity = false;
                }
                this.OnPropertyChanged();
            }
        }
        private bool _otherTypeofToilet;
        public bool OtherTypeofToilet
        {
            get => _otherTypeofToilet;
            set => SetProperty(ref _otherTypeofToilet, value);
        }

        private SystemCodeDetail _selectedToiletType;
        public SystemCodeDetail SelectedToiletType
        {
            get => _selectedToiletType;
            set
            {
                if (this._selectedToiletType == value) return;
                this._selectedToiletType = value;
                if (_selectedToiletType != null && _selectedToiletType.Code == "Other")
                {
                    OtherTypeofToilet = value != null && value.Code == "Other";
                }
                else
                {
                    OtherTypeofToilet = false;
                }

                if (_selectedToiletType != null && _selectedToiletType.Code != "NoToilet")
                {
                    IsToiletFacility = value != null && value.Code != "NoToilet";
                }
                else
                {
                    IsToiletFacility = false;
                }


                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedToiletTypes
        {
            get => ToiletType;
            set => SetProperty(ref ToiletType, value);
        }

        public bool IsToiletFacility
        {
            get => isToiletFacility;
            set { SetProperty(ref isToiletFacility, value); }
        }



        private bool isToiletFacilityShared;
        public bool IsToiletFacilityShared
        {
            get => isToiletFacilityShared;
            set { SetProperty(ref isToiletFacilityShared, value); }
        }



        private bool isNotToiletFacility;
        public bool IsNotToiletFacility
        {
            get => isNotToiletFacility;
            set { SetProperty(ref isNotToiletFacility, value); }
        }

        private SystemCodeDetail _selectedHasToiletFacility;
        public SystemCodeDetail SelectedHasToiletFacility
        {
            get => _selectedHasToiletFacility;
            set
            {
                this._selectedHasToiletFacility = value;
                if (_selectedHasToiletFacility != null && _selectedHasToiletFacility.Code == "Yes")
                {
                    IsToiletFacilityShared = _selectedHasToiletFacility.Code == "Yes";
                }
                else
                {
                    IsToiletFacilityShared = false;
                }
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasToiletFacility
        {
            get => HasToiletFacility;
            set => SetProperty(ref HasToiletFacility, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedToiletFacility
        {
            get => HasToiletFacility;
            set => SetProperty(ref HasToiletFacility, value);
        }

        private bool _drySeasonWaterSourceNotSameAsRainySeason;
        public bool DrySeasonWaterSourceNotSameAsRainySeason
        {
            get => _drySeasonWaterSourceNotSameAsRainySeason;
            set => SetProperty(ref _drySeasonWaterSourceNotSameAsRainySeason, value);
        }


        private bool _otherTypeOfHouse;
        public bool OtherTypeOfHouse
        {
            get => _otherTypeOfHouse;
            set => SetProperty(ref _otherTypeOfHouse, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseOwnership
        {
            get => HouseOwnerShip;
            set => SetProperty(ref HouseOwnerShip, value);
        }

        private SystemCodeDetail _selectedHouseOwnership;
        public SystemCodeDetail SelectedHouseOwnership
        {
            get => _selectedHouseOwnership;
            set
            {
                if (this._selectedHouseOwnership == value) return;
                this._selectedHouseOwnership = value;
                if (_selectedHouseOwnership != null && _selectedHouseOwnership.Code == "Other")
                {
                    OtherHouseOwnership = value != null && value.Code == "Other";
                    OtherHouseOwnership = true;
                }
                else
                {
                    OtherHouseOwnership = false;
                }
                this.OnPropertyChanged();
            }
        }

        private bool _otherHouseOwnership;
        public bool OtherHouseOwnership
        {
            get => _otherHouseOwnership;
            set => SetProperty(ref _otherHouseOwnership, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWaterSource
        {
            get => WaterSource;
            set => SetProperty(ref WaterSource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDryWaterSource
        {
            get => DryWaterSource;
            set => SetProperty(ref DryWaterSource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDryWaterSourceSameAsRainySeason
        {
            get => DryWaterSourceSameAsRainySeason;
            set => SetProperty(ref DryWaterSourceSameAsRainySeason, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanAnswers
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWaterSourceTime
        {
            get => WaterSourceTime;
            set => SetProperty(ref WaterSourceTime, value);
        }

        private bool _otherMainSourceOfWater;
        public bool OtherMainSourceOfWater
        {
            get => _otherMainSourceOfWater;
            set => SetProperty(ref _otherMainSourceOfWater, value);
        }

        private bool _isWaterSourceTime;
        public bool IsWaterSourceTime
        {
            get => _isWaterSourceTime;
            set => SetProperty(ref _isWaterSourceTime, value);
        }

        private SystemCodeDetail _selectedWaterSource;
        public SystemCodeDetail SelectedWaterSource
        {
            get => _selectedWaterSource;
            set
            {
                if (this._selectedWaterSource == value) return;
                this._selectedWaterSource = value;
                if (_selectedWaterSource != null && _selectedWaterSource.Code == "Other")
                {
                    OtherMainSourceOfWater = value != null && value.Code == "Other";
                }
                else
                {
                    OtherMainSourceOfWater = false;
                }

                if (_selectedWaterSource != null)
                {

                    if (_selectedWaterSource.Code == "PipedWaterHome" || _selectedWaterSource.Code == "PipedWaterCompound")
                    {
                        IsWaterSourceTime = false;

                    }
                    else
                    {
                        IsWaterSourceTime = true;
                    }
                }
                this.OnPropertyChanged();
            }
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

                if (_selectedReturningCountry.Description == "Other")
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


        private readonly RegistrationValidator _validator;

        [RelayCommand]
        private async Task SaveHouseHoldHousing()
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

                //Household Characteristics
                if (SelectedHouseType != null)
                {
                    characteristics.HouseTypeId = SelectedHouseType.Id;


                    if (SelectedHouseType.Code != "Homeless" && SelectedHouseType.Code != "Tent")
                    {
                        if (SelectedHouseOwnership != null)
                        {
                            characteristics.HouseOwnershipId = SelectedHouseOwnership.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.HouseOwnershipId + "\n";
                        }
                        if (SelectedHouseholdFloorType != null)
                        {
                            characteristics.FloorMaterialId = SelectedHouseholdFloorType.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.TypeofFloorId + "\n";
                        }

                        if (SelectedHouseholdRoofType != null)
                        {
                            characteristics.RoofMaterialId = SelectedHouseholdRoofType.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.TypeofRoofId + "\n";
                        }

                        if (SelectedHouseholdWallType != null)
                        {
                            characteristics.WallTypeId = SelectedHouseholdWallType.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.TypeofWalls + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.Housetypeid + "\n";
                }

                if (SelectedWaterSource != null)
                {
                    characteristics.WaterSourceId = SelectedWaterSource.Id;

                    if (SelectedWaterSource.Code != "PipedWaterHome" && SelectedWaterSource.Code != "PipedWaterCompound")
                    {
                        if (SelectedWaterSourceTime != null)
                        {
                            characteristics.WaterSourceTimeId = SelectedWaterSourceTime.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.WaterSourceTimeId + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.WaterSourceId + "\n";
                }


                if (SelectedLightingSource != null)
                {
                    characteristics.LightingSourceId = SelectedLightingSource.Id;
                }
                else
                {
                    errorMessage += AppResources.LightingSource + "\n";
                }

                if (SelectedDryWaterSourceSameAsRainySeason != null)
                {
                    characteristics.DrySeasonSameAsRainySeasonWaterSourceId = SelectedDryWaterSourceSameAsRainySeason.Id;
                    if (SelectedDryWaterSourceSameAsRainySeason.Code == "No")
                    {
                        if (SelectedDryWaterSource != null)
                        {
                            characteristics.DrySeasonWaterSourceId = SelectedDryWaterSource.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.DrySeasonSourceofDrinkingWater + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.SameDrySeasonSourceofDrinkingWater + "\n";
                }


                if (SelectedElectricitySource != null)
                {
                    characteristics.ElectricitySourceId = SelectedElectricitySource.Id;
                }
                else
                {
                    errorMessage += AppResources.ElectricitySourceId + "\n";
                }

                if (SelectedEnergySource != null)
                {
                    characteristics.EnergySourceId = SelectedEnergySource.Id;
                }
                else
                {
                    errorMessage += AppResources.EnergySourceId + "\n";
                }

                if (SelectedDrySeasonWaterSourceTime != null)
                {
                    characteristics.DrySeasonWaterSourceTimeId = SelectedDrySeasonWaterSourceTime.Id;

                    if (SelectedDryWaterSource != null && SelectedDryWaterSource.Code != "PipedWaterHome" && SelectedDryWaterSource.Code != "PipedWaterCompound")
                    {
                        characteristics.DrySeasonWaterSourceId = SelectedDryWaterSource.Id;
                    }
                    else
                    {
                        errorMessage += AppResources.WaterSourceTimeDuringDrySeason + "\n";
                    }
                }

                if (SelectedIsNomadHouhold != null)
                {
                    characteristics.IsNomadHouseholdId = SelectedIsNomadHouhold.Id;
                }

                if (SelectedToiletType != null)
                {
                    characteristics.ToiletId = SelectedToiletType.Id;

                    if (SelectedToiletType.Code != "NoToilet")
                    {
                        if (SelectedHouseholdSharedToilet != null)
                        {
                            characteristics.IsToiletFacilitySharedOtherId = SelectedHouseholdSharedToilet.Id;
                        }
                        else
                        {
                            errorMessage += AppResources.ToiletSharedId + "\n";
                        }
                    }
                }
                else
                {
                    errorMessage += AppResources.HasToiletFacility + "\n";
                }


                if (characteristics != null && errorMessage == "")
                {

                    characteristics.HouseholdId = reg.Id;
                    characteristics.HouseholdHousingProvided = true;
                    await App.Database.AddOrUpdateAsync(characteristics);


                    //activate Income
                    reg.ActivateSourceOfIncome = true;
                    reg.ActivateHouseholdHousing = true;
                    await App.Database.UpdateAsync(reg);



                    IsBusy = false;

                    var toast = Toast.Make(AppResources.HouseholdDetailsUpdated, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);
                    await toast.Show();

                    await Shell.Current.GoToAsync($"../{nameof(HouseholdSourceOfIncomepage)}?{nameof(HouseholdSourceOfIncomepage.RegistrationId)}={Registration.Id}");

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
        private async Task BackToHouseHoldDisplacement()
        {
            var reg = this.Registration;

            await Shell.Current.GoToAsync($"{nameof(HouseholdRegistrationDisplacementPage)}?{nameof(HouseholdRegistrationDisplacementPage.RegistrationId)}={reg.Id}");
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

