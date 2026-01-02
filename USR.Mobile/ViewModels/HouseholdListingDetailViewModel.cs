using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Models;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{
    [QueryProperty(nameof(HouseholdId), nameof(HouseholdId))]
    public partial class HouseholdListingDetailViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SystemCodeDetail> allDurableGoods = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SystemCodeDetail> allLivestocks = new ObservableRangeCollection<SystemCodeDetail>();
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _sourcesofIncome =
          new ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>>();
        public HouseholdListingDetailViewModel(INavigation navigation, int id)
        {
            var data = App.Database.GetTableRow("Registration", "Id", id.ToString());
            Household = (Registration)data;

            var characteristics = App.Database.GetTableRow("HouseholdCharacteristics", "HouseholdId", id.ToString());

            Characteristics = (HouseholdCharacteristics)characteristics;

            var service = App.Database.GetTableRow("HouseholdService", "HouseholdId", id.ToString());

            HouseholdService = (HouseholdService)service;

            var registrationCentres = App.Database.GetTableRows<RegistrationCentres>("RegistrationCentres");

            var registrationPeriod = App.Database.GetTableRows<RegistrationPeriod>("RegistrationPeriod");

            var district = App.Database.GetTableRows<District>("District");

            var bololeanAnswers = App.Database.SystemCodeDetailsGetByCode("BA");

            var IdenityOptions = App.Database.SystemCodeDetailsGetByCode("IDType");

            var houseTypes = App.Database.SystemCodeDetailsGetByCode("HouseTypes");

            var houseOwnership = App.Database.SystemCodeDetailsGetByCode("HouseOwnership");

            var watersource = App.Database.SystemCodeDetailsGetByCode("WaterSource");

            var landownership = App.Database.SystemCodeDetailsGetByCode("Land tenure status ");

            var electricitySource = App.Database.SystemCodeDetailsGetByCode("Electricity source");

            var cookingenergysource = App.Database.SystemCodeDetailsGetByCode("CES");

            var toiletids = App.Database.SystemCodeDetailsGetByCode("Toilet Type");

            var clinicvisits = App.Database.SystemCodeDetailsGetByCode("Village Clinic Visit Frequency");

            var healthfacilityTime = App.Database.SystemCodeDetailsGetByCode("Health Facility Travel Time");

            //LoadLivestocsk
            var householdassets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", id.ToString());
            var livestocks = App.Database.SystemCodeDetailsGetByCode("Type of livestock").ToList();
            var livestockslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
            if (householdassets.Count > 0)
            {
                foreach (var asset in householdassets)
                {
                    foreach (var item in livestocks)
                    {
                        if (item.Id == asset.AssetId)
                        {
                            item.amount = asset.AssetNumber;
                            LoadedLivestocks.Add((SystemCodeDetail)item);
                        }
                    }
                }
            }

            //LoadDurableGoods
            var durablegoods = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", id.ToString());
            var allldurablegoods = App.Database.SystemCodeDetailsGetByCode("Durable goods type");
            var allldurablegoodslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
            if (durablegoods.Count > 0)
            {
                foreach (var assetitem in durablegoods)
                {
                    foreach (var item in allldurablegoods)
                    {
                        if (item.Id == assetitem.AssetId)
                        {
                            item.amount = assetitem.AssetNumber;
                            LoadedAllDurableGoods.Add((SystemCodeDetail)item);
                        }
                    }
                }
            }

            //HouseholdIncome
            var householdincome = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", id.ToString());
            var sourcesofIncomelist = new List<SelectableItemWrapper<SystemCodeDetail>>();
            var sourcesofIncomesetups = App.Database.SystemCodeDetailsGetByCode("Sources of income ");
            if (householdincome.Count > 0)
            {
                foreach (var income in householdincome)
                {
                    foreach (var item in sourcesofIncomesetups)
                    {
                        if (item.Id == income.IncomeTypeId)
                        {
                            sourcesofIncomelist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });
                            
                        }
                    }
                }
            }


            LoadedSourceOfIncome.AddRange(sourcesofIncomelist);

          
            if (Household.IdentityTypeId > 0)
            {

                Household.IdentityType = IdenityOptions.Find(x => x.Id == Household.IdentityTypeId);
            }
          
            if (Household.DistrictId > 0)
            {

                Household.District = district.Find(x => x.Id == Household.DistrictId);
            }
            if (Household.SurveyConsentedId > 0)
            {

                Household.SurveyConsented = bololeanAnswers.Find(x => x.Id == Household.SurveyConsentedId);
            }
            if (Household.IsApplicantHeadId > 0)
            {

                Household.IsApplicantHead = bololeanAnswers.Find(x => x.Id == Household.IsApplicantHeadId);
            }
            if (Characteristics.HouseOwnershipId > 0)
            {

                Characteristics.HouseOwnership = houseOwnership.Find(x => x.Id == Characteristics.HouseOwnershipId);
            }
            if (Characteristics.HouseTypeId > 0)
            {

                Characteristics.HouseType = houseTypes.Find(x => x.Id == Characteristics.HouseTypeId);
            }
            if (Characteristics.IsIdpHouseholdId > 0)
            {

                Characteristics.IsIdpHousehold = bololeanAnswers.Find(x => x.Id == Characteristics.IsIdpHouseholdId);
            }
            if (Characteristics.IsLivingInIdpCampId > 0)
            {

                Characteristics.IsLivingInIdpCamp = bololeanAnswers.Find(x => x.Id == Characteristics.IsLivingInIdpCampId);
            }
            if (Characteristics.ChangeLivingArrangementId > 0)
            {

                Characteristics.ChangeLivingArrangement = bololeanAnswers.Find(x => x.Id == Characteristics.ChangeLivingArrangementId);
            }
            
            if (Characteristics.IsNonIdpLivingAroundCampId > 0)
            {

                Characteristics.IsNonIdpLivingAroundCamp = bololeanAnswers.Find(x => x.Id == Characteristics.IsNonIdpLivingAroundCampId);
            }
            if (Characteristics.IsHouseholdReturneeId > 0)
            {

                Characteristics.IsHouseholdReturnee = bololeanAnswers.Find(x => x.Id == Characteristics.IsHouseholdReturneeId);
            }
            if (Characteristics.WaterSourceId > 0)
            {

                Characteristics.WaterSource = watersource.Find(x => x.Id == Characteristics.WaterSourceId);
            }
            if (Characteristics.ElectricitySourceId > 0)
            {

                Characteristics.ElectricitySource = electricitySource.Find(x => x.Id == Characteristics.ElectricitySourceId);
            }
            if (Characteristics.EnergySourceId > 0)
            {

                Characteristics.EnergySource = cookingenergysource.Find(x => x.Id == Characteristics.EnergySourceId);
            }
       
            if (Characteristics.HasLandAccessId > 0)
            {

                Characteristics.HasLandAccess = bololeanAnswers.Find(x => x.Id == Characteristics.HasLandAccessId);
            }
            if (Characteristics.LandOwnershipId > 0)
            {

                Characteristics.LandOwnership = landownership.Find(x => x.Id == Characteristics.LandOwnershipId);
            }
            if (Characteristics.HasNonAgriculturalLandId > 0)
            {

                Characteristics.HasNonAgriculturalLand = bololeanAnswers.Find(x => x.Id == Characteristics.HasNonAgriculturalLandId);
            }
            if (Characteristics.HasRealEstateId > 0)
            {

                Characteristics.HasRealEstate = bololeanAnswers.Find(x => x.Id == Characteristics.HasRealEstateId);
            }
            if (Characteristics.ToiletId > 0)
            {

                Characteristics.Toilet = toiletids.Find(x => x.Id == Characteristics.ToiletId);
            }
            if (Characteristics.ToiletId > 0)
            {

                Characteristics.Toilet = toiletids.Find(x => x.Id == Characteristics.ToiletId);
            }
            if (HouseholdService.PrimarySchoolNearbyId > 0)
            {

                HouseholdService.PrimarySchoolNearby = bololeanAnswers.Find(x => x.Id == HouseholdService.PrimarySchoolNearbyId);
            }
          
            if (HouseholdService.ClinicFrequencyId > 0)
            {

                HouseholdService.ClinicFrequency = clinicvisits.Find(x => x.Id == HouseholdService.ClinicFrequencyId);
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
        private HouseholdCharacteristics _householdCharacteristics { get; set; }
        public HouseholdCharacteristics Characteristics
        {
            get => _householdCharacteristics;
            set
            {
                _householdCharacteristics = value;
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedLivestocks
        {
            get { return allLivestocks; }
            set => SetProperty(ref allLivestocks, value);
        }
        private ObservableCollection<SystemCodeDetail> GetKeyedDurableGoodsAmount()
        {
            var selected = LoadedAllDurableGoods
                .Where(p => p.amount > 0)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedAllDurableGoods
        {
            get { return allDurableGoods; }
            set => SetProperty(ref allDurableGoods, value);
        }
        private ObservableCollection<SystemCodeDetail> GetKeyedLivestockAmount()
        {
            var selected = LoadedLivestocks
                .Where(p => p.amount > 0)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }
        private List<HouseholdIncome> _householdIncome{ get; set; }
        public List<HouseholdIncome> HouseholdIncome 
        { 
      
            get => _householdIncome;
            set
            {
                _householdIncome = value;
                this.OnPropertyChanged();
            }
        }
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedSourceOfIncome
        {
            get { return _sourcesofIncome; }
            set => SetProperty(ref _sourcesofIncome, value);
        }
        private Registration _household { get; set; }
        public Registration Household
        {
            get => _household;
            set
            {
                _household = value;
                this.OnPropertyChanged();
            }
        }
        public void SetDefaults(string householdId = "")
        {
            if (householdId == "") householdId = HouseholdId;

            if (householdId == null) return;

            Household = App.Database.GetTableRow<Registration>("Registration", "Id", householdId.ToString());

            this.OnPropertyChanged();
        }
        public bool IsShowBene { get; set; }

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

        [RelayCommand]
        private async Task DeleteHousehold()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var confirm = await App.Current.MainPage.DisplayAlert("Please Confirm!", "The Household details, including saved members and associated details will be deleted. This action CANNOT be reversed.", "Delete", "Cancel");

                if (confirm)
                {
                    var household = App.Database.GetTableRow<Registration>("Registration", "Id", Household.Id.ToString());
                      App.Database.Delete(household);


                    var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
                    var membersCount = members.Count();
                    if (membersCount > 0)
                    {
                        foreach (var member in members)
                        {
                            //delete member
                            App.Database.Delete(member);
                        }
                    }
                    var incomes = App.Database.GetTableRows<HouseholdIncome>("HouseholdIncome", "HouseholdId", Household.Id.ToString());
                    var incomesCount = incomes.Count();
                    if (incomesCount > 0)
                    {
                        foreach (var income in incomes)
                        {
                            //delete member
                            App.Database.Delete(income);
                        }
                    }
                    var assets = App.Database.GetTableRows<HouseholdAsset>("HouseholdAsset", "HouseholdId", Household.Id.ToString());
                    var assetsCount = assets.Count();
                    if (assetsCount > 0)
                    {
                        foreach (var asset in assets)
                        {
                            //delete member
                            App.Database.Delete(asset);
                        }
                    }
                    var characteristrics = App.Database.GetTableRows<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString());
                    var characteristricsCount = characteristrics.Count();
                    if (characteristricsCount > 0)
                    {
                        foreach (var characteristric in characteristrics)
                        {
                            //delete member
                            App.Database.Delete(characteristric);
                        }
                    }
                    var services = App.Database.GetTableRows<HouseholdService>("HouseholdService", "HouseholdId", Household.Id.ToString());
                    var servicesCount = services.Count();
                    if (servicesCount > 0)
                    {
                        foreach (var service in services)
                        {
                            //delete member
                            App.Database.Delete(service);
                        }
                    }

                    await App.Current.MainPage.DisplayAlert(
                    title: "Operation Successful!",
                    message: "Household details have been successfully deleted.",
                    "OK" );

                    IsBusy = false;
                    await Shell.Current.GoToAsync($"//{nameof(HouseholdsRegistrationsInProgressPage)}");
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
        private ICommand _editHouseholdCommand;

        public ICommand EditHouseholdCommand => _editHouseholdCommand ?? (_editHouseholdCommand = new Command(async () => await ExecuteEditHousehold()));

        private async Task ExecuteEditHousehold()
        {
            try
            {

                await Shell.Current.GoToAsync($"{nameof(HouseHoldRegistrationPage)}?{nameof(HouseHoldRegistrationPage.RegistrationId)}={Household.Id}");

            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                 title: "Please  Try Again!!",
                 message: e.Message,
                 "OK" );
                return;
            }
        }
    }
}