
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Models;
using USR.Mobile.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Location = USR.Mobile.Database.Location;
using MvvmHelpers;
using USR.Mobile.Rules;

namespace USR.Mobile.ViewModels
{

    public class RegistrationEditViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _loadedProgrammes = new ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>>();

        public ObservableRangeCollection<SystemCodeDetail> BenefitTypes = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> CookingFuels = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> DwellingRisks = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> FloorConstructionMaterials = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> HouseholdConditions = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> InterviewStatus = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsReceivingSocials = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> LightingFuels = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> NsnpBenefits = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> OtherProgrammes = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> RoofConstructionMaterials = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> SkippedMeals = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> TenureStatuses = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> WallConstructionMaterials = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> WasteDisposals = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> WaterSources = new ObservableRangeCollection<SystemCodeDetail>();

        private readonly RegistrationValidator _validator;

        private ICommand _editHouseholdCommand;

        private ICommand _saveHouseHoldCommand;

        private SystemCodeDetail _selectedBenefitType;

        private SystemCodeDetail _selectedCookingFuel;

        private SystemCodeDetail _selectedDwellingRisk;

        private SystemCodeDetail _selectedFloorConstructionMaterial;

        private SystemCodeDetail _selectedHouseholdConditions;

        private SystemCodeDetail _selectedInterviewStatus;

        private SystemCodeDetail _selectedIsBicycle;

        private SystemCodeDetail _selectedIsCar;

        private SystemCodeDetail _selectedIsMobilePhone;

        private SystemCodeDetail _selectedIsMotorcycle;

        private SystemCodeDetail _selectedIsReceivingSocial;

        private SystemCodeDetail _selectedIsRefrigerator;

        private SystemCodeDetail _selectedIsTelevision;

        private SystemCodeDetail _selectedIsTukTuk;

        private SystemCodeDetail _selectedLightingFuel;

        private SystemCodeDetail _selectedNsnpBenefit;

        private ObservableCollection<SystemCodeDetail> _selectedNsnpProgrammes;

        private SystemCodeDetail _selectedOtherProgramme;

        private SystemCodeDetail _selectedOwnershipOption;

        private SystemCodeDetail _selectedRoofConstructionMaterial;

        private SystemCodeDetail _selectedSkippedMeal;

        private SystemCodeDetail _selectedTenureStatus;

        private SystemCodeDetail _selectedWallConstructionMaterial;

        private SystemCodeDetail _selectedWasteDisposal;

        private SystemCodeDetail _selectedWaterSource;

        private bool isInKind;

        private bool isNotInKind;

        private bool isNotRecievingSocial;

        private bool isOtherProgramme;

        private bool isRecievingSocialItem;

        private RegistrationMember selectedMember;

        public RegistrationEditViewModel(int id)
        {
            var data = App.Database.GetTableRow("Registration", "Id", id.ToString());
            Registration = (Registration)data;

            HouseholdMembers.AddRange(GetHouseholdMembers(id));

            Id = id;

            LoadedTenureStatuses.AddRange(App.Database.SystemCodeDetailsGetByCode("Tenure Status"));
            LoadedRoofConstructionMaterials.AddRange(App.Database.SystemCodeDetailsGetByCode("Roof Material"));
            LoadedWallConstructionMaterials.AddRange(App.Database.SystemCodeDetailsGetByCode("Wall Material"));
            LoadedFloorConstructionMaterials.AddRange(App.Database.SystemCodeDetailsGetByCode("Floor Material"));
            LoadedDwellingRisks.AddRange(App.Database.SystemCodeDetailsGetByCode("Dwelling Unit Risk"));
            LoadedWaterSources.AddRange(App.Database.SystemCodeDetailsGetByCode("Water Source"));
            LoadedWasteDisposals.AddRange(App.Database.SystemCodeDetailsGetByCode("Toilet Type"));
            LoadedCookingFuels.AddRange(App.Database.SystemCodeDetailsGetByCode("Cooking Fuel"));
            LoadedLightingFuels.AddRange(App.Database.SystemCodeDetailsGetByCode("Lighting Source"));
            LoadedHouseholdConditions.AddRange(App.Database.SystemCodeDetailsGetByCode("Household Conditions"));
            var otherP = App.Database.SystemCodeDetailsGetByCode("Other SP Programme").ToList();
            LoadedNsnpBenefits.AddRange(otherP.Take(6));
            LoadedBenefitTypes.AddRange(App.Database.SystemCodeDetailsGetByCode("SP Benefit Type").Where(i => i.Id > 100));
            LoadedInterviewStatus.AddRange(App.Database.SystemCodeDetailsGetByCode("Interview Result"));

            var booleanOptions = App.Database.SystemCodeDetailsGetByCode("Household Option").Where(X => X.Description != "Don't Know").ToList();

            LoadedOwnershipOptions.AddRange(booleanOptions);
            LoadedIsBicycles.AddRange(booleanOptions);
            LoadedIsCars.AddRange(booleanOptions);
            LoadedIsMobilePhones.AddRange(booleanOptions);
            LoadedIsMotorcycles.AddRange(booleanOptions);
            LoadedIsTukTuks.AddRange(booleanOptions);
            LoadedIsRefrigerators.AddRange(booleanOptions);
            LoadedIsTelevisions.AddRange(booleanOptions);
            LoadedSkippedMeals.AddRange(booleanOptions);
            LoadedOtherProgrammes.AddRange(booleanOptions);
            LoadedIsReceivingSocials.AddRange(booleanOptions);

            IsInKind = false;
            IsNotInKind = false;
            IsRecievingSocialItem = false;
            IsNotRecievingSocial = false;

            if (SelectedIsReceivingSocial != null)
            {
                if (SelectedIsReceivingSocial.Description == "Yes")
                {
                    IsRecievingSocialItem = true;
                    IsNotRecievingSocial = false;
                }
                else
                {
                    IsRecievingSocialItem = false;
                    IsNotRecievingSocial = false;
                    IsNotInKind = false;
                    IsInKind = false;
                    SelectedBenefitType = null;
                }
            }

            if (SelectedOtherProgramme != null)
            {
                IsOtherProgramme = SelectedOtherProgramme.Description == "Yes";
            }

            if (SelectedBenefitType != null)
            {
                if (SelectedBenefitType.Description == "Cash" || SelectedBenefitType.Description == "Monetary Benefit")
                {
                    IsNotInKind = true;
                    IsInKind = false;
                }
                else
                {
                    IsInKind = true;
                    IsNotInKind = false;
                }
            }

            _validator = new RegistrationValidator();
        }

        public ICommand EditHouseholdCommand => _editHouseholdCommand ?? (_editHouseholdCommand = new Command(async () => await ExecuteEditHousehold()));

        public ObservableRangeCollection<RegistrationMember> HouseholdMembers { get; } = new ObservableRangeCollection<RegistrationMember>();

        public int Id { get; set; }

        public bool IsInKind
        {
            get { return isInKind; }
            set { SetProperty(ref isInKind, value); }
        }

        public bool IsNotInKind
        {
            get => isNotInKind;
            set
            {
                if (SetProperty(ref isNotInKind, value))
                    IsInKind = !isNotInKind;
            }
        }

        public bool IsNotRecievingSocial
        {
            get => isNotRecievingSocial;
            set
            {
                if (SetProperty(ref isNotRecievingSocial, value))
                    IsRecievingSocialItem = !isNotRecievingSocial;
            }
        }

        public bool IsOtherProgramme
        {
            get => isOtherProgramme;
            set { SetProperty(ref isOtherProgramme, value); }
        }

        public bool IsRecievingSocialItem
        {
            get { return isRecievingSocialItem; }
            set { SetProperty(ref isRecievingSocialItem, value); }
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedProgrammes
        {
            get { return _loadedProgrammes; }
            set => SetProperty(ref _loadedProgrammes, value);
        }

        //public string Message
        //{
        //    get { return message; }
        //    set { SetProperty(ref message, value); }
        //}
        public Registration Registration { get; set; }

        public ICommand SaveHouseHoldCommand => _saveHouseHoldCommand ?? (_saveHouseHoldCommand = new Command(async () => await ExecuteSaveHouseHold()));

        public SystemCodeDetail SelectedBenefitType
        {
            get => _selectedBenefitType;
            set
            {
                if (this._selectedBenefitType == value) return;
                this._selectedBenefitType = value;
                if (_selectedBenefitType != null && (_selectedBenefitType.Description == "Cash" || _selectedBenefitType.Description == "Monetary Benefit"))
                {
                    IsInKind = false;
                    IsNotInKind = true;
                }
                else
                {
                    IsNotInKind = false;
                    IsInKind = true;
                }
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedCookingFuel
        {
            get => _selectedCookingFuel;
            set
            {
                if (this._selectedCookingFuel == value) return;
                this._selectedCookingFuel = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedDwellingRisk
        {
            get => _selectedDwellingRisk;
            set
            {
                if (this._selectedDwellingRisk == value) return;
                this._selectedDwellingRisk = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedFloorConstructionMaterial
        {
            get => _selectedFloorConstructionMaterial;
            set
            {
                if (this._selectedFloorConstructionMaterial == value) return;
                this._selectedFloorConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedHouseholdConditions
        {
            get => _selectedHouseholdConditions;
            set
            {
                if (this._selectedHouseholdConditions == value) return;
                this._selectedHouseholdConditions = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedInterviewStatus
        {
            get => _selectedInterviewStatus;
            set
            {
                if (this._selectedInterviewStatus == value) return;
                this._selectedInterviewStatus = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsBicycle
        {
            get => _selectedIsBicycle;
            set
            {
                if (this._selectedIsBicycle == value) return;
                this._selectedIsBicycle = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsCar
        {
            get => _selectedIsCar;
            set
            {
                if (this._selectedIsCar == value) return;
                this._selectedIsCar = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsMobilePhone
        {
            get => _selectedIsMobilePhone;
            set
            {
                if (this._selectedIsMobilePhone == value) return;
                this._selectedIsMobilePhone = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsMotorcycle
        {
            get => _selectedIsMotorcycle;
            set
            {
                if (this._selectedIsMotorcycle == value) return;
                this._selectedIsMotorcycle = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsReceivingSocial
        {
            get => _selectedIsReceivingSocial;
            set
            {
                if (this._selectedIsReceivingSocial == value) return;
                this._selectedIsReceivingSocial = value;
                if (_selectedIsReceivingSocial.Description == "Yes")
                {
                    IsRecievingSocialItem = true;
                    IsNotRecievingSocial = false;
                }
                else
                {
                    IsNotRecievingSocial = true;
                    IsRecievingSocialItem = false;
                    SelectedBenefitType = null;
                    IsNotInKind = false;
                    IsInKind = false;
                }
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsRefrigerator
        {
            get => _selectedIsRefrigerator;
            set
            {
                if (this._selectedIsRefrigerator == value) return;
                this._selectedIsRefrigerator = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsTelevision
        {
            get => _selectedIsTelevision;
            set
            {
                if (this._selectedIsTelevision == value) return;
                this._selectedIsTelevision = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedIsTukTuk
        {
            get => _selectedIsTukTuk;
            set
            {
                if (this._selectedIsTukTuk == value) return;
                this._selectedIsTukTuk = value;
                this.OnPropertyChanged();
            }
        }

        //public SystemCodeDetail SelectedHouseholdOptions
        //{
        //    get => _selectedHouseholdOptions;
        //    set
        //    {
        //        if (this._selectedHouseholdOptions == value) return;
        //        this._selectedHouseholdOptions = value;
        //        this.OnPropertyChanged();
        //    }
        //}
        public SystemCodeDetail SelectedLightingFuel
        {
            get => _selectedLightingFuel;
            set
            {
                if (this._selectedLightingFuel == value) return;
                this._selectedLightingFuel = value;
                this.OnPropertyChanged();
            }
        }

        public RegistrationMember SelectedMember
        {
            get { return selectedMember; }
            set
            {
                selectedMember = value;
                OnPropertyChanged();
                if (selectedMember == null)
                    return;
                OnSelectedMember(value);

                return;
                //selectedMember = null;
            }
        }

        private async void OnSelectedMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please Try Again!!",
                    message: e.Message,
                    "OK"
                );
            }
        }

        public SystemCodeDetail SelectedNsnpBenefit
        {
            get => _selectedNsnpBenefit;
            set
            {
                if (this._selectedNsnpBenefit == value) return;
                this._selectedNsnpBenefit = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableCollection<SystemCodeDetail> SelectedNsnpProgrammes
        {
            get { return _selectedNsnpProgrammes; }
            set => SetProperty(ref _selectedNsnpProgrammes, value);
        }

        public SystemCodeDetail SelectedOtherProgramme
        {
            get => _selectedOtherProgramme;
            set
            {
                if (this._selectedOtherProgramme == value) return;
                this._selectedOtherProgramme = value;
                IsOtherProgramme = _selectedOtherProgramme.Description == "Yes";

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedOwnershipOption
        {
            get => _selectedOwnershipOption;
            set
            {
                if (this._selectedOwnershipOption == value)
                    return;
                LoadedTenureStatuses.Clear();
                this._selectedOwnershipOption = value;
                LoadedTenureStatuses.AddRange(this._selectedOwnershipOption.Description == "Yes"
                    ? App.Database.SystemCodeDetailsGetByCode("Tenure Status").OrderBy(x => x.Id).Take(3)
                    : App.Database.SystemCodeDetailsGetByCode("Tenure Status").OrderBy(x => x.Id).Skip(3).Take(7));

                this.OnPropertyChanged();
            }
        }

        //    return list;
        //}
        public SystemCodeDetail SelectedRoofConstructionMaterial
        {
            get => _selectedRoofConstructionMaterial;
            set
            {
                if (this._selectedRoofConstructionMaterial == value) return;
                this._selectedRoofConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherTenureStatus;

        public string OtherTenureStatus
        {
            get => _otherTenureStatus;
            set
            {
                if (this._otherTenureStatus == value) return;
                this._otherTenureStatus = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherRoofConstructionMaterial;

        public string OtherRoofConstructionMaterial
        {
            get => _otherRoofConstructionMaterial;
            set
            {
                if (this._otherRoofConstructionMaterial == value) return;
                this._otherRoofConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherWallConstructionMaterial;

        public string OtherWallConstructionMaterial
        {
            get => _otherWallConstructionMaterial;
            set
            {
                if (this._otherWallConstructionMaterial == value) return;
                this._otherWallConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherFloorConstructionMaterial;

        public string OtherFloorConstructionMaterial
        {
            get => _otherFloorConstructionMaterial;
            set
            {
                if (this._otherFloorConstructionMaterial == value) return;
                this._otherFloorConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherWaterSource;

        public string OtherWaterSource
        {
            get => _otherWaterSource;
            set
            {
                if (this._otherWaterSource == value) return;
                this._otherWaterSource = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherWasteDisposal;

        public string OtherWasteDisposal
        {
            get => _otherWasteDisposal;
            set
            {
                if (this._otherWasteDisposal == value) return;
                this._otherWasteDisposal = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherCookingFuel;

        public string OtherCookingFuel
        {
            get => _otherCookingFuel;
            set
            {
                if (this._otherCookingFuel == value) return;
                this._otherCookingFuel = value;
                this.OnPropertyChanged();
            }
        }

        private string _otherLightingFuel;

        public string OtherLightingFuel
        {
            get => _otherLightingFuel;
            set
            {
                if (this._otherLightingFuel == value) return;
                this._otherLightingFuel = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedSkippedMeal
        {
            get => _selectedSkippedMeal;
            set
            {
                if (this._selectedSkippedMeal == value) return;
                this._selectedSkippedMeal = value;

                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedTenureStatus
        {
            get => _selectedTenureStatus;
            set
            {
                if (this._selectedTenureStatus == value) return;
                this._selectedTenureStatus = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedWallConstructionMaterial
        {
            get => _selectedWallConstructionMaterial;
            set
            {
                if (this._selectedWallConstructionMaterial == value) return;
                this._selectedWallConstructionMaterial = value;
                this.OnPropertyChanged();
            }
        }

        //public List<SelectableData<SystemCodeDetail>> NsnpProgrammesList { get; set; }
        public SystemCodeDetail SelectedWasteDisposal
        {
            get => _selectedWasteDisposal;
            set
            {
                if (this._selectedWasteDisposal == value) return;
                this._selectedWasteDisposal = value;
                this.OnPropertyChanged();
            }
        }

        public SystemCodeDetail SelectedWaterSource
        {
            get => _selectedWaterSource;
            set
            {
                if (this._selectedWaterSource == value) return;
                this._selectedWaterSource = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableCollection<RegistrationMember> GetHouseholdMembers(int id)
        {
            var items = App.Database.GetTableRows("RegistrationMember", "RegistrationId", id.ToString());
            var hh = new ObservableCollection<RegistrationMember>();
            foreach (var item in items)
            {
                hh.Add((RegistrationMember)item);
            }
            return hh;
        }

        private async Task ExecuteEditHousehold()
        {
            try
            {
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: "Please  Try Again!!",
                    message: e.Message,
                    "OK"
                );
                return;
            }
        }

        private async Task ExecuteSaveHouseHold()
        {
            //try
            //{
            //    IsBusy = true;
            //    Message = "Validating .. ";
            //    var registration = this.Registration;
            //    registration.EndTime = DateFormatter.ToSQLiteDateTimeString(DateTime.Now); ;

            //    var errorMessage = "";
            //    if (SelectedOwnershipOption == null)
            //        errorMessage += "Check (2.01)\n";
            //    else
            //        registration.IsOwnedId = SelectedOwnershipOption.Id;

            //    if (SelectedTenureStatus == null)
            //        errorMessage += "Check (2.02) \n";
            //    else
            //    {
            //        registration.TenureStatusId = SelectedTenureStatus.Id;
            //        if (SelectedTenureStatus.Description.Contains("Other") && registration.TenureStatusOther == null)
            //            errorMessage += "Check (2.02) \n";
            //    }

            //    if (SelectedRoofConstructionMaterial == null)
            //        errorMessage += "Check (2.03) \n";
            //    else
            //    {
            //        registration.RoofConstructionMaterialId = SelectedRoofConstructionMaterial.Id;
            //        if (SelectedRoofConstructionMaterial.Description.Contains("Other") && registration.RoofConstructionMaterialOther == null)
            //            errorMessage += "Check (2.03) \n";
            //    }

            //    if (SelectedWallConstructionMaterial == null)
            //        errorMessage += "Check (2.04)\n";
            //    else
            //    {
            //        registration.WallConstructionMaterialId = SelectedWallConstructionMaterial.Id;
            //        if (SelectedWallConstructionMaterial.Description.Contains("Other") && registration.WallConstructionMaterialOther == null)
            //            errorMessage += "Check (2.04) \n";
            //    }

            //    if (SelectedFloorConstructionMaterial == null)
            //        errorMessage += "Check (2.05) \n";
            //    else
            //    {
            //        registration.FloorConstructionMaterialId = SelectedFloorConstructionMaterial.Id;
            //        if (SelectedFloorConstructionMaterial.Description.Contains("Other") && registration.FloorConstructionMaterialOther == null)
            //            errorMessage += "Check (2.05) \n";
            //    }

            //    if (SelectedDwellingRisk == null)
            //        errorMessage += "Check (2.06) \n";
            //    else
            //    {
            //        registration.DwellingUnitRiskId = SelectedDwellingRisk.Id;
            //        if (SelectedDwellingRisk.Description.Contains("Other") && registration.DwellingRiskOther == null)
            //            errorMessage += "Check (2.06) \n";
            //    }

            //    if (SelectedWaterSource == null)
            //        errorMessage += "Check (2.07)\n";
            //    else
            //    {
            //        registration.WaterSourceId = SelectedWaterSource.Id;
            //        if (SelectedWaterSource.Description.Contains("Other") && registration.WaterSourceOther == null)
            //            errorMessage += "Check (2.07) \n";
            //    }

            //    if (SelectedWasteDisposal == null)
            //        errorMessage += "Check (2.08) \n";
            //    else
            //    {
            //        registration.WasteDisposalModeId = SelectedWasteDisposal.Id;
            //        if (SelectedWasteDisposal.Description.Contains("Other") && registration.WasteDisposalModeOther == null)
            //            errorMessage += "Check (2.08) \n";
            //    }

            //    if (SelectedCookingFuel == null)
            //        errorMessage += "Check (2.09) \n";
            //    else
            //    {
            //        registration.CookingFuelTypeId = SelectedCookingFuel.Id;
            //        if (SelectedCookingFuel.Description.Contains("Other") && registration.CookingFuelOther == null)
            //            errorMessage += "Check (2.09) \n";
            //    }

            //    if (SelectedLightingFuel == null)
            //        errorMessage += "Check (2.10) \n";
            //    else
            //    {
            //        registration.LightingFuelTypeId = SelectedLightingFuel.Id;
            //        if (SelectedLightingFuel.Description.Contains("Other") && registration.LightingFuelOther == null)
            //            errorMessage += "Check (2.10) \n";
            //    }

            //    if (SelectedIsTelevision == null)
            //        errorMessage += "Check (2.11) \n";
            //    else
            //        registration.IsTelevisionId = SelectedIsTelevision.Id;

            //    if (SelectedIsMotorcycle == null)
            //        errorMessage += "Check (2.12) \n";
            //    else
            //        registration.IsMotorcycleId = SelectedIsMotorcycle.Id;

            //    if (SelectedIsTukTuk == null)
            //        errorMessage += "Check (2.13) \n";
            //    else
            //        registration.IsTukTukId = SelectedIsTukTuk.Id;

            //    if (SelectedIsRefrigerator == null)
            //        errorMessage += "Check (2.14) \n";
            //    else
            //        registration.IsRefrigeratorId = SelectedIsRefrigerator.Id;

            //    if (SelectedIsCar == null)
            //        errorMessage += "Check (2.15) \n";
            //    else
            //        registration.IsCarId = SelectedIsCar.Id;

            //    if (SelectedIsMobilePhone == null)
            //        errorMessage += "Check (2.16) \n";
            //    else
            //        registration.IsMobilePhoneId = SelectedIsMobilePhone.Id;

            //    if (SelectedIsBicycle == null)
            //        errorMessage += "Check (2.17) \n";
            //    else
            //        registration.IsBicycleId = SelectedIsBicycle.Id;

            //    if (SelectedHouseholdConditions == null)
            //        errorMessage += "Check (2.28) \n";
            //    else
            //        registration.HouseHoldConditionId = SelectedHouseholdConditions.Id;

            //    if (SelectedSkippedMeal == null)
            //        errorMessage += "Check (2.29) \n";
            //    else
            //        registration.IsSkippedMealId = SelectedSkippedMeal.Id;

            //    if (SelectedOtherProgramme == null)
            //        errorMessage += "Check (2.30) \n";
            //    else
            //        registration.OtherProgrammesId = SelectedOtherProgramme.Id;
            //    if (GetSelectedNsnpProgrammes().Count > 3)
            //        errorMessage += "Check (2.30) - Select up to 3 programmes only \n";
            //    if (SelectedOtherProgramme.Description.Equals("Yes") && GetSelectedNsnpProgrammes().Count == 0)
            //        errorMessage += "Check (2.30) - Select at least one programme \n";
            //    if (SelectedIsReceivingSocial == null)
            //        errorMessage += "Check (2.31) \n";
            //    else
            //    {
            //        registration.IsReceivingSocialId = SelectedIsReceivingSocial.Id;
            //        if (SelectedIsReceivingSocial.Description.Equals("Yes") &&
            //            string.IsNullOrEmpty(Registration.OtherProgrammeNames))
            //        {
            //            errorMessage += "Check (2.32) \n";
            //        }
            //    }

            //    if (SelectedBenefitType != null)
            //    {
            //        registration.BenefitTypeId = SelectedBenefitType.Id;
            //        if ((SelectedBenefitType.Description.Equals("Other") || SelectedBenefitType.Description.Equals("In-kind")) && string.IsNullOrEmpty(Registration.InKindBenefit) && SelectedIsReceivingSocial.Description.Equals("Yes"))
            //            errorMessage += "Check (2.35) - Specify the benefit.\n";
            //        if (SelectedIsReceivingSocial.Description.Equals("Yes") && SelectedBenefitType.Description.Equals("Cash") && Registration.LastReceiptAmount < 1)
            //            errorMessage += "Check (2.34) - Amount should be greater than 0.\n";
            //    }

            //    if (string.IsNullOrEmpty(registration.Village))
            //        errorMessage += "Village is required \n";
            //    if (string.IsNullOrEmpty(registration.PhysicalAddress))
            //        errorMessage += "Physical Address is required \n";

            //    if (registration.HabitableRooms < 1)
            //        errorMessage += "The Habitable Rooms must be greater than 0 \n";

            //    if (registration.HouseholdMembers < 2)
            //        errorMessage += "The Household Members must be greater than 1 \n";

            //    var validationResult = _validator.Validate(registration);
            //    if (validationResult.IsValid && errorMessage == "")
            //    {
            //        // get location
            //        UserDialogs.Instance.ShowLoading("Detecting Geocordinates...");
            //        var request = new GeolocationRequest(GeolocationAccuracy.Medium);
            //        var location = await Geolocation.GetLocationAsync(request);

            //        if (location == null)
            //        {
            //            await App.Current.MainPage.DisplayAlert(Constants.LocationNullError, "Error",
            //                "OK");
            //           
            //            return;
            //        }

            //        if (location.IsFromMockProvider)
            //        {
            //            await App.Current.MainPage.DisplayAlert(Constants.LocationMockError, "Error", "OK");

            //           
            //            return;
            //        }

            //       

            //        //registration.EndTime = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
            //        //registration.RegistrationDate = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
            //        //registration.Latitude = location.Latitude;
            //        //registration.Longitude = location.Longitude;
            //        //registration.EnumeratorId = Settings.Current.EnumeratorId;

            //        int interviewStatusId = App.Database.SystemCodeDetailGetByCode("Interview Status", "01").Id;
            //        registration.InterviewStatusId = interviewStatusId;

            //        Message = "Updating Database .. ";
            //        App.Database.AddOrUpdate(registration);
            //        await Application.Current.MainPage.DisplayAlert("Info", "Save Successful!", "OK");

            //        var existingProgrammes = App.Database.GetTableRows<RegistrationProgramme>("RegistrationProgramme", "RegistrationId", Registration.Id.ToString());

            //        if (existingProgrammes.Any())
            //            foreach (var item in existingProgrammes)
            //                App.Database.Delete(item);

            //        var items = GetSelectedNsnpProgrammes();

            //        if (items.Any())
            //        {
            //            foreach (var item in items)
            //            {
            //                var rp = new RegistrationProgramme
            //                {
            //                    ProgrammeId = item.Id,
            //                   // RegistrationId = registration.Id
            //                };
            //                App.Database.Create(rp);
            //            }
            //        }
            //          }
            //    else
            //    {
            //        ValidateMessage = GetErrorListFromValidationResult(validationResult).Replace(" id'", "");

            //        if (errorMessage.Length > 0 || ValidateMessage.Length > 0)
            //        {
            //            ValidateMessage = $"{ValidateMessage}\n{errorMessage}";
            //            await App.Current.MainPage.DisplayAlert(
            //                title: "Please Check the Data and Try Again!!",
            //                message: ValidateMessage,
            //                "OK"
            //            );
            //            IsBusy = false;
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    await App.Current.MainPage.DisplayAlert(
            //        title: "Please Correct the Data and Try Again!!",
            //        message: e.Message,
            //        "OK"
            //    );
            //}
            //finally
            //{
            //    Message = string.Empty;
            //    IsBusy = false;
            //}
            return;
        }

        private ObservableCollection<SystemCodeDetail> GetSelectedNsnpProgrammes()
        {
            var selected = LoadedProgrammes
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }

        #region Options

        public ObservableRangeCollection<SystemCodeDetail> IsBicycles = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsCars = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsMobilePhones = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsMotorcycles = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsRefrigerators = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsTelevisions = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> IsTukTuks = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> OwnerOccupieds = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> OwnershipOptions = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> LoadedBenefitTypes
        {
            get => BenefitTypes;
            set => SetProperty(ref BenefitTypes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedCookingFuels
        {
            get => CookingFuels;
            set => SetProperty(ref CookingFuels, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDwellingRisks
        {
            get => DwellingRisks;
            set => SetProperty(ref DwellingRisks, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedFloorConstructionMaterials
        {
            get => FloorConstructionMaterials;
            set => SetProperty(ref FloorConstructionMaterials, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdConditions
        {
            get => HouseholdConditions;
            set => SetProperty(ref HouseholdConditions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedInterviewStatus
        {
            get => InterviewStatus;
            set => SetProperty(ref InterviewStatus, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsBicycles
        {
            get => IsBicycles;
            set => SetProperty(ref IsBicycles, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsCars
        {
            get => IsCars;
            set => SetProperty(ref IsCars, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsMobilePhones
        {
            get => IsMobilePhones;
            set => SetProperty(ref IsMobilePhones, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsMotorcycles
        {
            get => IsMotorcycles;
            set => SetProperty(ref IsMotorcycles, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsReceivingSocials
        {
            get => IsReceivingSocials;
            set => SetProperty(ref IsReceivingSocials, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsRefrigerators
        {
            get => IsRefrigerators;
            set => SetProperty(ref IsRefrigerators, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsTelevisions
        {
            get => IsTelevisions;
            set => SetProperty(ref IsTelevisions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsTukTuks
        {
            get => IsTukTuks;
            set => SetProperty(ref IsTukTuks, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLightingFuels
        {
            get => LightingFuels;
            set => SetProperty(ref LightingFuels, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedNsnpBenefits
        {
            get => NsnpBenefits;
            set => SetProperty(ref NsnpBenefits, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedOtherProgrammes
        {
            get => OtherProgrammes;
            set => SetProperty(ref OtherProgrammes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedOwnerOccupieds
        {
            get => OwnerOccupieds;
            set => SetProperty(ref OwnerOccupieds, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedOwnershipOptions
        {
            get => OwnershipOptions;
            set => SetProperty(ref OwnershipOptions, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedRoofConstructionMaterials
        {
            get => RoofConstructionMaterials;
            set => SetProperty(ref RoofConstructionMaterials, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedSkippedMeals
        {
            get => SkippedMeals;
            set => SetProperty(ref SkippedMeals, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedTenureStatuses
        {
            get => TenureStatuses;
            set => SetProperty(ref TenureStatuses, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWallConstructionMaterials
        {
            get => WallConstructionMaterials;
            set => SetProperty(ref WallConstructionMaterials, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWasteDisposals
        {
            get => WasteDisposals;
            set => SetProperty(ref WasteDisposals, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWaterSources
        {
            get => WaterSources;
            set => SetProperty(ref WaterSources, value);
        }

        //        //LoadedSkippedMeal

        #endregion Options
    }
}