
using Acr.UserDialogs;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Converters;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using USR.Mobile.Models;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;

namespace USR.Mobile.ViewModels
{
    public partial class SupervisorRegistrationDetailPageViewModel : LocalBaseViewModel
    {
        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> allDurableGoods = new();

        public ObservableRangeCollection<RandomSurveyResponse> SurveyRandomResponses = new();

        public ObservableRangeCollection<SystemCodeDetail> allLivestocks = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _sourcesofIncome = new();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> _allMonthsAway = new();
        public ObservableRangeCollection<SystemCodeDetail> Relationships = new();
        public ObservableRangeCollection<RegistrationMember> HouseholdMembers { get; } = new();
        public ObservableRangeCollection<SystemCodeDetail> DryWaterSource = new();
        public ObservableRangeCollection<Community> Communities = new();
        public ObservableRangeCollection<RegistrationCentres> RegistrationCentres = new();
        public ObservableRangeCollection<State> States = new();
        public ObservableRangeCollection<Village> Villages = new();
        public ObservableRangeCollection<Regions> Regions = new();
        public ObservableRangeCollection<SystemCodeDetail> IdentityType = new();
        public ObservableRangeCollection<RegistrationPeriod> RegistrationPeriods = new();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantHead = new();
        public ObservableRangeCollection<SystemCodeDetail> HouseOwnerShip = new();
        public ObservableRangeCollection<SystemCodeDetail> HouseType = new();
        public ObservableRangeCollection<SystemCodeDetail> IsIDHousehold = new();
        public ObservableRangeCollection<SystemCodeDetail> IsLivingInIDCamp = new();
        public ObservableRangeCollection<SystemCodeDetail> IsNonLivingInIDCamp = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMoved = new();
        public ObservableRangeCollection<SystemCodeDetail> IsToiletShared = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdReturnee = new();
        public ObservableRangeCollection<SystemCodeDetail> WaterSource = new();
        public ObservableRangeCollection<SystemCodeDetail> ElectricitySource = new();
        public ObservableRangeCollection<SystemCodeDetail> EnergySource = new();
        public ObservableRangeCollection<SystemCodeDetail> HasToiletFacility = new();
        public ObservableRangeCollection<SystemCodeDetail> ToiletId = new();
        public ObservableRangeCollection<SystemCodeDetail> HasLandAccess = new();
        public ObservableRangeCollection<SystemCodeDetail> LandOwnershipId = new();
        public ObservableRangeCollection<SystemCodeDetail> UnitOfMeasure = new();
        public ObservableRangeCollection<SystemCodeDetail> HasNonAgricultruralLand = new();
        public ObservableRangeCollection<SystemCodeDetail> HasRealEstate = new();
        public ObservableRangeCollection<SystemCodeDetail> PhoneNumberOwnership = new();
        public ObservableRangeCollection<SystemCodeDetail> FacilityTravelTime = new();
        public ObservableRangeCollection<SystemCodeDetail> PrimarySchoolNearby = new();
        public ObservableRangeCollection<SystemCodeDetail> RoofTypes = new();
        public ObservableRangeCollection<SystemCodeDetail> FloorTypes = new();
        public ObservableRangeCollection<SystemCodeDetail> HouseholdRaiseLivestock = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdMemberFishing = new();
        public ObservableRangeCollection<SystemCodeDetail> NonAgricultureUnitOfMeasure = new();
        public ObservableRangeCollection<SystemCodeDetail> IsNomadHousehold = new();
        public ObservableRangeCollection<SystemCodeDetail> QuranicPrimarySchoolNearby = new();
        public ObservableRangeCollection<SystemCodeDetail> ClinicFrequency = new();
        public ObservableRangeCollection<District> Districts = new();
        public ObservableRangeCollection<SystemCodeDetail> residentialPeriod = new();
        public ObservableRangeCollection<SystemCodeDetail> residesInCommmunity = new();
        public ObservableRangeCollection<SystemCodeDetail> IsApplicantMemberOptions = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpCamps = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpReturningAreas = new();
        public ObservableRangeCollection<SystemCodeDetail> allIdpReturningCountries = new();
        public ObservableRangeCollection<SystemCodeDetail> allRefugeeOriginCountries = new();
        public ObservableRangeCollection<SystemCodeDetail> IsHouseholdRefugee = new();
        public ObservableRangeCollection<SystemCodeDetail> WaterSourceTime = new();
        public ObservableRangeCollection<District> RelocationDistricts = new();
        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNoteReasons = new();
        public ObservableRangeCollection<SystemCodeDetail> MainApplicantConsentNote = new();
        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();
        public ObservableRangeCollection<SystemCodeDetail> LightingSource = new();
        public ObservableRangeCollection<SystemCodeDetail> WallTypes = new();
        public ObservableRangeCollection<SystemCodeDetail> MovedLivingArrangement = new();
        public ObservableRangeCollection<SystemCodeDetail> PrimarySchoolWalkingTime = new();
        public ObservableRangeCollection<SystemCodeDetail> DryWaterSourceSameAsRainySeason = new();
        public ObservableRangeCollection<SystemCodeDetail> MainIncome = new();
        public ObservableRangeCollection<SystemCodeDetail> PastoralLandAccess = new();
        public ObservableRangeCollection<SystemCodeDetail> ApplicantRelationshipOptions = new();

        public readonly FingerPrintService _fingerPrintService;
        public SupervisorRegistrationDetailPageViewModel()
        {

            _fingerPrintService = new FingerPrintService();

        }


        public async Task InitializeAsync(int registrationId = 0)
        {
            IsBusy = true; // show loader

            OnAppearing();


            try
            {

                Household = await App.Database.GetTableRowAsync<Registration>("Registration", "Id", registrationId.ToString());

                var approved = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "A");
                var awaitingReview = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "AR");
                var rejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "R");
                var pendingverifications = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "InVerification");

                if (Household.StatusId == approved.Id)
                    IsApproved = true;

                if (Household.StatusId == rejected.Id)
                    IsRejected = true;

                if (Household.StatusId == awaitingReview.Id || Household.StatusId == pendingverifications.Id)
                    IsPendingApproval = true;

                IsConsentPending = Household.SurveyConsentedId == 0;

                var possibleduplicate = await App.Database.SystemCodeDetailGetByCodeAsync("BA", "Yes");

                IsPossibleDuplicate = Household.PossibleDuplicateId == possibleduplicate.Id;

                var characteristics = await App.Database.GetTableRowAsync<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", Household.Id.ToString());
                if (characteristics != null)
                    Characteristics = characteristics;

                var service = await App.Database.GetTableRowAsync<HouseholdService>("HouseholdService", "HouseholdId", Household.Id.ToString());
                if (service != null)
                    HouseholdService = service;


                var householdassets = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", Household.Id.ToString());
                var livestocks = await App.Database.SystemCodeDetailsGetByCodeAsync("Livestock");
                var livestockslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                if (householdassets.Count > 0)
                {
                    foreach (var asset in householdassets)
                    {
                        foreach (var item in livestocks)
                        {
                            item.Description = Translate(item.Code);

                            if (item.Id == asset.AssetId)
                            {
                                item.amount = asset.AssetNumber;
                                LoadedLivestocks.Add((SystemCodeDetail)item);
                            }
                        }
                    }
                }

                //LoadDurableGoods
                var durablegoods = await App.Database.GetTableRowsAsync<HouseholdAsset>("HouseholdAsset", "HouseholdId", Household.Id.ToString());
                var allldurablegoods = await App.Database.SystemCodeDetailsGetByCodeAsync("Durable");
                var allldurablegoodslist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                if (durablegoods != null && durablegoods.Count > 0 && allldurablegoods != null)
                {
                    foreach (var item in allldurablegoods)
                    {
                        item.Description = Translate(item.Code);
                        var asset = durablegoods.Where(s => s.AssetId == item.Id).Distinct().FirstOrDefault();
                        if (asset != null)
                        {
                            if (asset != null && !string.IsNullOrWhiteSpace(asset.AssetPhoto))
                            {
                                HasAssetPhoto = true;
                                AssetImagePath = asset.AssetPhoto;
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
                    var allgoods = new List<SelectableItemWrapper<SystemCodeDetail>>();
                    foreach (var item in allldurablegoods)
                    {
                        item.Description = Translate(item.Code);
                        allldurablegoodslist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
                    }

                    LoadedAllDurableGoods.AddRange(allldurablegoodslist);
                }

                //HouseholdIncome
                var householdincome = await App.Database.GetTableRowsAsync<HouseholdIncome>("HouseholdIncome", "HouseholdId", Household.Id.ToString());
                var sourcesofIncomelist = new List<SelectableItemWrapper<SystemCodeDetail>>();
                var sourcesofIncomesetups = await App.Database.SystemCodeDetailsGetByCodeAsync("Sources of income");
                if (householdincome.Count > 0)
                {
                    foreach (var income in householdincome)
                    {
                        foreach (var item in sourcesofIncomesetups)
                        {
                            item.Description = Translate(item.Code);
                            if (item.Id == income.IncomeTypeId)
                            {
                                sourcesofIncomelist.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = true });

                            }
                        }
                    }
                }

                LoadedSourceOfIncome.AddRange(sourcesofIncomelist);

                HasOtherSourcesOfIncome = LoadedSourceOfIncome.Any(x => x.Item.Code.Equals("Other", StringComparison.OrdinalIgnoreCase));

                 HasHumaniterianAid = LoadedSourceOfIncome.Any(x => x.Item.Code.Equals("HumanitarianAid", StringComparison.OrdinalIgnoreCase) || x.Item.Code.Equals("PublicSafety", StringComparison.OrdinalIgnoreCase));
                if (HasHumaniterianAid)
                {
                    DoesDaytoDayPurchases = false;
                }
                else
                {
                    DoesDaytoDayPurchases = true;
                }

                var randomsurveyResponses = await App.Database.GetTableRowsAsync<RandomSurveyResponse>("RandomSurveyResponse", "HouseholdId", Household.Id.ToString());
                LoadedRandomQuestionsResponses.Clear();

                if (randomsurveyResponses != null && randomsurveyResponses.Any())
                {
                    var regType = Household.GetType();

                    int index = 0;
                    foreach (var item in randomsurveyResponses)
                    {
                        item.Question = App.Database.GetTableRow<CRFQuestion>("CRFQuestion", "Id", item.QuestionId.ToString());
                        item.Question.QuestionName = $"({index + 1}) {item.Question.QuestionName}";
                        index++;

                        if (!string.IsNullOrEmpty(item.Question.DatabaseColumn))
                        {
                            var prop = regType.GetProperty(item.Question.DatabaseColumn);
                            if (prop != null)
                            {
                                var regValue = prop.GetValue(Household)?.ToString()?.Trim().ToUpper();
                                var responseValue = item.ResponseValue?.Trim().ToUpper();
                                if (int.TryParse(responseValue, out int parsedValue))
                                {
                                    if (int.TryParse(regValue, out int regParsedValue))
                                    {
                                        item.IsAccurate = regParsedValue == parsedValue;
                                        var responseText = App.Database.SystemCodeDetailGetById(regParsedValue);
                                        if (responseText != null)
                                        {
                                            item.ResponseValue = responseText.Description;
                                        }
                                    }
                                    else
                                    {
                                        item.IsAccurate = false;
                                    }
                                }
                                else
                                {

                                    item.IsAccurate = Normalize(regValue) == Normalize(responseValue);
                                }
                            }
                            else
                            {
                                item.IsAccurate = false;
                            }
                        }
                        else
                        {
                            item.IsAccurate = false;
                        }

                        LoadedRandomQuestionsResponses.Add(item);
                    }

                    // Check if all responses are wrong
                    HasFailedAllRandomQuestions = LoadedRandomQuestionsResponses.All(r => r.IsAccurate == false);

                }

                var allstates = await App.Database.GetTableRowsAsync<State>("State");
                foreach (var state in allstates)
                {
                    LoadedStates.Add((State)state);
                    if (SelectedRegistrationCentre != null)
                    {
                        SelectedState = LoadedStates.FirstOrDefault(x => x.Id == SelectedRegistrationCentre.StateId) ?? null;
                    }
                }

                var alldistricts = await App.Database.GetTableRowsAsync<District>("District");
                foreach (var district in alldistricts)
                {
                    LoadedDistricts.Add((District)district);
                    if (Household.DistrictId > 0)
                    {
                        SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) ?? null;
                    }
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
                        if (Household.DistrictId > 0)
                        {
                            SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) ?? null;
                        }
                    }
                }


                var allcommunities = await App.Database.GetTableRowsAsync<Community>("Community");
                foreach (var communitydet in allcommunities)
                {
                    LoadedCommunities.Add(communitydet);
                }

                //LoadIdentityOptions
                var IdenityOptions = await App.Database.SystemCodeDetailsGetByCodeAsync("IDType");
                foreach (var item in IdenityOptions)
                {
                    item.Description = Translate(item.Code);
                    LoadedIdentityOptions.Add(item);
                }


                //LoadRelationship
                var relationship = await App.Database.SystemCodeDetailsGetByCodeAsync("Relationship");
                foreach (var item in relationship)
                {
                    item.Description = Translate(item.Code);
                    LoadedRelationship.Add((SystemCodeDetail)item);
                }

                var houseOwnership = await App.Database.SystemCodeDetailsGetByCodeAsync("HouseOwnership");
                foreach (var item in houseOwnership)
                {
                    item.Description = Translate(item.Code);
                    LoadedHouseOwnership.Add((SystemCodeDetail)item);
                }

                var houseTypes = await App.Database.SystemCodeDetailsGetByCodeAsync("HouseTypes");
                foreach (var item in houseTypes)
                {
                    item.Description = Translate(item.Code);
                    LoadedHouseType.Add((SystemCodeDetail)item);
                }


                var boolanswers = await App.Database.SystemCodeDetailsGetByCodeAsync("BA");
                foreach (var item in boolanswers)
                {
                    item.Description = Translate(item.Code);
                    LoadedIsApplicantHead.Add((SystemCodeDetail)item);
                    LoadedIsIdpHousehold.Add((SystemCodeDetail)item);
                    LoadedIsLivingInIdpCamp.Add((SystemCodeDetail)item);
                    LoadedBooleanAnswers.Add((SystemCodeDetail)item);
                    LoadedDryWaterSourceSameAsRainySeason.Add((SystemCodeDetail)item);
                    LoadedIsNonLivingInIdpCamp.Add((SystemCodeDetail)item);
                    LoadedHouseholdMoved.Add((SystemCodeDetail)item);
                    LoadedHouseholdToiletShared.Add((SystemCodeDetail)item);
                    LoadedIsHouseHoldReturnee.Add((SystemCodeDetail)item);
                    LoadedHasToiletFacility.Add((SystemCodeDetail)item);
                    LoadedHasLandAccess.Add((SystemCodeDetail)item);
                    LoadedHasNonAgriculturalLand.Add((SystemCodeDetail)item);
                    LoadedAccessPostoralLand.Add((SystemCodeDetail)item);
                    LoadedHasRealEstate.Add((SystemCodeDetail)item);
                    LoadedHouseholdResideInCommunity.Add((SystemCodeDetail)item);
                    LoadedIsApplicantMemeberOptions.Add((SystemCodeDetail)item);
                    LoadedIsRefugeeOptions.Add((SystemCodeDetail)item);
                    LoadedPrimarySchoolNearby.Add((SystemCodeDetail)item);
                    LoadedHouseholdRaiseLivestock.Add((SystemCodeDetail)item);
                    LoadedHouseholdFishingMembers.Add((SystemCodeDetail)item);
                    LoadedIsNomadHousehold.Add((SystemCodeDetail)item);
                    LoadedQuranicPrimarySchoolNearby.Add((SystemCodeDetail)item);
                    LoadedMainAplicantConseNote.Add((SystemCodeDetail)item);
                    LoadedBooleanAnswers.Add((SystemCodeDetail)item);
                    LoadedMovedLivingArrangement.Add((SystemCodeDetail)item);
                }

                var watersource = await App.Database.SystemCodeDetailsGetByCodeAsync("WaterSource");
                foreach (var item in watersource)
                {
                    item.Description = Translate(item.Code);
                    LoadedWaterSource.Add((SystemCodeDetail)item);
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

                var cookingenergysource = await App.Database.SystemCodeDetailsGetByCodeAsync("CES");
                foreach (var item in cookingenergysource)
                {
                    item.Description = Translate(item.Code);
                    LoadedEnergySource.Add((SystemCodeDetail)item);
                }


                var toiletids = await App.Database.SystemCodeDetailsGetByCodeAsync("Toilet Type");
                foreach (var item in toiletids)
                {
                    item.Description = Translate(item.Code);
                    LoadedToiletId.Add((SystemCodeDetail)item);
                }


                var landownership = await App.Database.SystemCodeDetailsGetByCodeAsync("Land tenure status");
                foreach (var item in landownership)
                {
                    item.Description = Translate(item.Code);
                    LoadedLandOwnership.Add((SystemCodeDetail)item);
                }
                //LoadUnitOfMeasure
                var unitofmeasure = await App.Database.SystemCodeDetailsGetByCodeAsync("UnitOfMeasure");
                foreach (var item in unitofmeasure)
                {
                    item.Description = Translate(item.Code);
                    LoadLandUnitofMeasure.Add((SystemCodeDetail)item);
                }

                var walltypes = await App.Database.SystemCodeDetailsGetByCodeAsync("WallMaterials");
                foreach (var item in walltypes)
                {
                    LoadedWallTypes.Add((SystemCodeDetail)item);
                }


                var mainIncomes = await App.Database.SystemCodeDetailsGetByCodeAsync("Sources of income");
                foreach (var item in mainIncomes)
                {
                    item.Description = Translate(item.Code);
                    LoadMainIncomes.Add((SystemCodeDetail)item);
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
                    LoadedAllStates.Add((State)state);
                }

                var relationships = await App.Database.SystemCodeDetailsGetByCodeAsync("APPLICANTRELATIONSHIP");
                foreach (var item in relationships)
                {
                    item.Description = Translate(item.Code);
                    LoadedApplicantRelationshipOptions.Add((SystemCodeDetail)item);
                }

                foreach (var state in allstates)
                {
                    LoadedRelocationStates.Add((State)state);
                }

                var relocationDistricts = await App.Database.GetTableRowsAsync<District>("District");
                foreach (var district in relocationDistricts)
                {
                    LoadedRelocationDistricts.Add((District)district);
                }

                //HealthFacilityTravelTime
                var HealthFacilityTime = await App.Database.SystemCodeDetailsGetByCodeAsync("Health Facility Travel Time");
                foreach (var item in HealthFacilityTime)
                {
                    item.Description = Translate(item.Code);
                    LoadedHealthFacilityTravelTime.Add((SystemCodeDetail)item);
                }

                var clinicvisits = await App.Database.SystemCodeDetailsGetByCodeAsync("Village Clinic Visit Frequency");
                foreach (var item in clinicvisits)
                {
                    item.Description = Translate(item.Code);
                    LoadedClinicFrequency.Add((SystemCodeDetail)item);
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

                //LoadUnitOfNonAgricultureMeasure
                var nonagricultureunitofmeasure = await App.Database.SystemCodeDetailsGetByCodeAsync("UnitOfMeasure");
                foreach (var item in nonagricultureunitofmeasure)
                {
                    item.Description = Translate(item.Code);
                    LoadNonAgricultureLandUnitofMeasure.Add((SystemCodeDetail)item);
                }


                var consentReasons = await App.Database.SystemCodeDetailsGetByCodeAsync("ConsentReasons");
                foreach (var item in consentReasons)
                {
                    item.Description = Translate(item.Code);
                    LoadedMainApplciantConsentReasons.Add((SystemCodeDetail)item);
                }

                var drywatersource = await App.Database.SystemCodeDetailsGetByCodeAsync("WaterSource");
                foreach (var item in drywatersource)
                {
                    item.Description = Translate(item.Code);
                    LoadedDryWaterSource.Add((SystemCodeDetail)item);
                }

                var lightingSource = await App.Database.SystemCodeDetailsGetByCodeAsync("LightingSource");
                foreach (var item in lightingSource)
                {
                    item.Description = Translate(item.Code);
                    LoadedLightingSource.Add((SystemCodeDetail)item);
                }

                var primaryschoolwalking = await App.Database.SystemCodeDetailsGetByCodeAsync("Health Facility Travel Time");
                foreach (var item in primaryschoolwalking)
                {
                    item.Description = Translate(item.Code);
                    LoadedPrimarySchoolWalkingTime.Add((SystemCodeDetail)item);

                }


                if (Household != null)
                {

                    SelectedCommunity = LoadedCommunities.FirstOrDefault(x => x.Id == Household.CommunityId) ?? null;
                    SelectedIdenityType = LoadedIdentityOptions.FirstOrDefault(x => x.Id == Household.IdentityTypeId) ?? null;
                    SelectedIsApplicantHead = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.IsApplicantHeadId) ?? null;
                    SelectedPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Household.PhoneOwnershipId) ?? null;
                    SelectedDistrict = LoadedDistricts.FirstOrDefault(x => x.Id == Household.DistrictId) ?? null;
                    SelectedEnumeratorRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedDistrict.RegionId) ?? null;
                    SelectedEnumeratorState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.StateId) ?? null;
                    SelectedState = LoadedStates.FirstOrDefault(x => x.Id == SelectedEnumeratorState.Id) ?? null;
                    SelectedRegion = LoadRegions.FirstOrDefault(x => x.Id == SelectedEnumeratorRegion.Id) ?? null;
                    SelectedMainApplicantConsentNote = LoadedMainAplicantConseNote.FirstOrDefault(x => x.Id == Household.RespondentFingerPrintConsentId) ?? null;
                    SelectedMainApplicantReasons = LoadedMainApplciantConsentReasons.FirstOrDefault(x => x.Id == Household.RespondentConsentReasonId) ?? null;
                    SelectedLossWomenDuringBirth = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.WomanDiedDuringBirthId) ?? null;
                    SelectedLossOfChildUnder5Years = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.LostChildrenUnder5YearsId) ?? null;
                    SelectedAlternativePhoneOption = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.HasAlternatePhoneId) ?? null;
                    SelectedApplicantmember = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.IsApplicantHHMemberId) ?? null;
                    SelectedResidesInCommunity = LoadedHouseholdResideInCommunity.FirstOrDefault(x => x.Id == Household.ResideInCommunityId) ?? null;
                    SelectedResidentialPeriod = LoadedResidentialPeriod.FirstOrDefault(x => x.Id == Household.CommunityResidenceDurationId) ?? null;
                    SelectedOtherPhoneOwnership = LoadedPhoneOwnership.FirstOrDefault(x => x.Id == Household.AlternatePhoneOwnershipId) ?? null;
                    SelectedApplicantRelationship = LoadedApplicantRelationshipOptions.FirstOrDefault(x => x.Id == Household.ApplicantRelationshipId) ?? null;
                    SelectedIsNomadicHousehold = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.IsNomadicHouseholdId) ?? null;
                    SelectedAdultsLocatedTogether = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Household.AllAdultsLocatedTogetherId) ?? null;

                    if (Characteristics != null)
                    {
                        SelectedIdpCamp = LoadedIdpCamps.FirstOrDefault(x => x.Id == Characteristics.IdpCampId) ?? null;
                        SelectedIdpReturningArea = LoadedIdpReturningAreas.FirstOrDefault(x => x.Id == Characteristics.ReturneeFromId) ?? null;
                        SelectedReturningCountry = LoadedIdpReturningCountries.FirstOrDefault(x => x.Id == Characteristics.ReturneeCountryId) ?? null;
                        SelectedRefugeeCountry = LoadedRefugeeOriginCountries.FirstOrDefault(x => x.Id == Characteristics.RefugeeCountryId) ?? null;
                        SelectedIsRefugee = LoadedIsRefugeeOptions.FirstOrDefault(x => x.Id == Characteristics.IsRefugeeId) ?? null;
                        SelectedHouseholdRoofType = LoadedRoofTypes.FirstOrDefault(x => x.Id == Characteristics.RoofMaterialId) ?? null;
                        SelectedHouseholdFloorType = LoadedFloorTypes.FirstOrDefault(x => x.Id == Characteristics.FloorMaterialId) ?? null;
                        SelectedRaiseLivestock = LoadedHouseholdRaiseLivestock.FirstOrDefault(x => x.Id == Characteristics.HouseHoldRaiseLivestockId) ?? null;
                        SelectedMemberFishing = LoadedHouseholdFishingMembers.FirstOrDefault(x => x.Id == Characteristics.AnyMemberFishId) ?? null;
                        SelectedNonAgricultureUnitOfMeasure = LoadNonAgricultureLandUnitofMeasure.FirstOrDefault(x => x.Id == Characteristics.NonAgriculturalLandUnitOfMeasureId) ?? null;
                        SelectedIsNomadHouhold = LoadedIsNomadHousehold.FirstOrDefault(x => x.Id == Characteristics.IsNomadHouseholdId) ?? null;
                        SelectedHouseOwnership = LoadedHouseOwnership.FirstOrDefault(x => x.Id == Characteristics.HouseOwnershipId) ?? null;
                        SelectedHouseType = LoadedHouseType.FirstOrDefault(x => x.Id == Characteristics.HouseTypeId) ?? null;
                        SelectedIsIdpHousehold = LoadedIsIdpHousehold.FirstOrDefault(x => x.Id == Characteristics.IsIdpHouseholdId) ?? null;
                        SelectedIsLivingInIdpCamp = LoadedIsLivingInIdpCamp.FirstOrDefault(x => x.Id == Characteristics.IsLivingInIdpCampId) ?? null;
                        SelectedIsNonLivingInIdpCamp = LoadedIsNonLivingInIdpCamp.FirstOrDefault(x => x.Id == Characteristics.IsNonIdpLivingAroundCampId) ?? null;
                        SelectedHouseholdMovedCamp = LoadedHouseholdMoved.FirstOrDefault(x => x.Id == Characteristics.ChangeLivingArrangementId) ?? null;
                        SelectedHouseholdSharedToilet = LoadedHouseholdToiletShared.FirstOrDefault(x => x.Id == Characteristics.IsToiletFacilitySharedOtherId) ?? null;
                        SelectedIsHouseHoldReturnee = LoadedIsHouseHoldReturnee.FirstOrDefault(x => x.Id == Characteristics.IsHouseholdReturneeId) ?? null;
                        SelectedWaterSource = LoadedWaterSource.FirstOrDefault(x => x.Id == Characteristics.WaterSourceId) ?? null;
                        SelectedElectricitySource = LoadedElectricitySource.FirstOrDefault(x => x.Id == Characteristics.ElectricitySourceId) ?? null;
                        SelectedEnergySource = LoadedEnergySource.FirstOrDefault(x => x.Id == Characteristics.EnergySourceId) ?? null;
                        SelectedToiletType = LoadedToiletId.FirstOrDefault(x => x.Id == Characteristics.ToiletId) ?? null;
                        SelectedHasLandAccess = LoadedHasLandAccess.FirstOrDefault(x => x.Id == Characteristics.HasLandAccessId) ?? null;
                        SelectedLandOwnership = LoadedLandOwnership.FirstOrDefault(x => x.Id == Characteristics.LandOwnershipId) ?? null;
                        SelectedUnitOfMeasure = LoadLandUnitofMeasure.FirstOrDefault(x => x.Id == Characteristics.UnitOfMeasureId) ?? null;
                        SelectedHasNonAgriculturalLand = LoadedHasNonAgriculturalLand.FirstOrDefault(x => x.Id == Characteristics.HasNonAgriculturalLandId) ?? null;
                        SelectedHasRealEstate = LoadedHasRealEstate.FirstOrDefault(x => x.Id == Characteristics.HasRealEstateId) ?? null;
                        SelectedReturneeStateId = LoadedAllStates.FirstOrDefault(x => x.Id == Characteristics.ReturneeStateId) ?? null;
                        SelectedReturneeDistrictId = LoadedRelocationDistricts.FirstOrDefault(x => x.Id == Characteristics.ReturneeDistrictId) ?? null;
                        SelectedRelocationState = LoadedRelocationStates.FirstOrDefault(x => x.Id == Characteristics.OriginStateId) ?? null;
                        SelectedRelocationDistrict = LoadedRelocationDistricts.FirstOrDefault(x => x.Id == Characteristics.OriginDistrictId) ?? null;
                        SelectedWaterSourceTime = LoadedWaterSourceTime.FirstOrDefault(x => x.Id == Characteristics.WaterSourceTimeId) ?? null;
                        SelectedDryWaterSource = LoadedDryWaterSource.FirstOrDefault(x => x.Id == Characteristics.DrySeasonWaterSourceId) ?? null;
                        SelectedDrySeasonWaterSourceTime = LoadedWaterSourceTime.FirstOrDefault(x => x.Id == Characteristics.DrySeasonWaterSourceTimeId) ?? null;
                        SelectedLightingSource = LoadedLightingSource.FirstOrDefault(x => x.Id == Characteristics.LightingSourceId) ?? null;
                        SelectedHouseholdWallType = LoadedWallTypes.FirstOrDefault(x => x.Id == Characteristics.WallTypeId) ?? null;
                        SelectedMainIncome = LoadMainIncomes.FirstOrDefault(x => x.Id == Characteristics.MainIncomeSourceId) ?? null;
                        SelectedMovedLivingArrangement = LoadedMovedLivingArrangement.FirstOrDefault(x => x.Id == Characteristics.ChangeLivingArrangementId) ?? null;
                        SelectedDryWaterSourceSameAsRainySeason = LoadedDryWaterSourceSameAsRainySeason.FirstOrDefault(x => x.Id == Characteristics.DrySeasonSameAsRainySeasonWaterSourceId) ?? null;
                        SelectedAccessPastoralLand = LoadedAccessPostoralLand.FirstOrDefault(x => x.Id == Characteristics.LandOwnershipId) ?? null;
                        SelectedUsesPhoneNumberForPurchases = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Characteristics.PurchasesUsingMobilePhoneNumberId);
                        SelectedReceiveHumanitarianAid = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == Characteristics.ReceivesHumanitarianAidId);
                    }

                    if (HouseholdService != null)
                    {
                        SelectedClinicFrequency = LoadedClinicFrequency.FirstOrDefault(x => x.Id == HouseholdService.ClinicFrequencyId) ?? null;
                        SelectedQuranicPrimarySchoolNearby = LoadedQuranicPrimarySchoolNearby.FirstOrDefault(x => x.Id == HouseholdService.PrimarySchoolNearbyId) ?? null;
                        SelectedPrimarySchoolNearby = LoadedPrimarySchoolNearby.FirstOrDefault(x => x.Id == HouseholdService.PrimarySchoolNearbyId) ?? null;
                        SelectedTimeWalkedNearestPrimarySchool = LoadedPrimarySchoolWalkingTime.FirstOrDefault(x => x.Id == HouseholdService.PrimarySchoolWalkingTimeId) ?? null;
                        SelectedHealthFacilityTime = LoadedHealthFacilityTravelTime.FirstOrDefault(x => x.Id == HouseholdService.HealthFacilityTravelTimeId) ?? null;
                        if (HouseholdService.HealthFacilityDistance > 5)
                        {
                            HasPublicHealthMoreThan5KM = true;
                        }
                        else
                        {
                            HasPublicHealthMoreThan5KM = false;
                        }
                    }
                }

                var headrelationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");
                var householdhead = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString()).Where(c => c.RelationshipId == headrelationship.Id).FirstOrDefault();
                if (householdhead != null)
                {
                    IdentificationImagePath = householdhead.IdentificationPhoto;
                }

                MembersCount = $"{HouseholdMembers.Count}/{Household.NumberOfHouseholdMembers} Household Members";
                CanAddMember = HouseholdMembers.Count < Household.NumberOfHouseholdMembers;
                HouseholdStructureImagePath = Household.HouseholdStructurePhoto;

                HouseholdNumberImagePath = Household.TrackingSlipPhoto;

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Occoured " + ex.Message);
                IsBusy = false;

            }
            finally
            {
                IsBusy = false;
            }
        }

        public ObservableRangeCollection<RandomSurveyResponse> LoadedRandomQuestionsResponses
        {
            get => SurveyRandomResponses;
            set => SetProperty(ref SurveyRandomResponses, value);
        }

        private bool isICCDocumentType = false;

        private bool hasIdentityType;

        private bool isToiletFacility;

        private bool hasAgricultruralLand;

        private bool hasNonAgriculturalUnitsLand;


        private string assetImagePath;
        public string AssetImagePath
        {
            get => assetImagePath;
            set
            {
                SetProperty(ref assetImagePath, value);
            }
        }

        private bool _doesDaytoDayPurchases;
        public bool DoesDaytoDayPurchases
        {
            get => _doesDaytoDayPurchases;
            set => SetProperty(ref _doesDaytoDayPurchases, value);
        }

        private bool _hasHumaniterianAid;
        public bool HasHumaniterianAid
        {
            get => _hasHumaniterianAid;
            set => SetProperty(ref _hasHumaniterianAid, value);
        }

        private bool _hasFailedAllRandomQuestions;
        public bool HasFailedAllRandomQuestions
        {
            get => _hasFailedAllRandomQuestions;
            set => SetProperty(ref _hasFailedAllRandomQuestions, value);
        }

        private bool _hasPublicHealthMoreThan5KM;

        public bool HasPublicHealthMoreThan5KM
        {
            get => _hasPublicHealthMoreThan5KM;
            set => SetProperty(ref _hasPublicHealthMoreThan5KM, value);
        }

        private bool _hasOtherSourcesOfIncome;

        public bool HasOtherSourcesOfIncome
        {
            get => _hasOtherSourcesOfIncome;
            set => SetProperty(ref _hasOtherSourcesOfIncome, value);
        }

        private bool _hasAssetPhoto;
        public bool HasAssetPhoto
        {
            get => _hasAssetPhoto;
            set => SetProperty(ref _hasAssetPhoto, value);
        }

        private SystemCodeDetail _selectedReceiveHumanitarianAid;
        public SystemCodeDetail SelectedReceiveHumanitarianAid
        {
            get => _selectedReceiveHumanitarianAid;
            set
            {
                if (this._selectedReceiveHumanitarianAid == value) return;
                this._selectedReceiveHumanitarianAid = value;
                if (_selectedReceiveHumanitarianAid != null && _selectedReceiveHumanitarianAid.Code == "Yes")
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
        public SystemCodeDetail SelectedUsesPhoneNumberForPurchases
        {
            get => _selectedUsesPhoneNumberForPurchases;
            set
            {
                if (this._selectedUsesPhoneNumberForPurchases == value) return;
                this._selectedUsesPhoneNumberForPurchases = value;
                if (_selectedUsesPhoneNumberForPurchases != null && _selectedUsesPhoneNumberForPurchases.Code == "Yes")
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedPrimarySchoolWalkingTime
        {
            get => PrimarySchoolWalkingTime;
            set => SetProperty(ref PrimarySchoolWalkingTime, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationship
        {
            get => Relationships;
            set => SetProperty(ref Relationships, value);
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

        public bool _disableBiometricQuestions;
        public bool DisableBiometricQuestions
        {
            get => _disableBiometricQuestions;
            set { SetProperty(ref _disableBiometricQuestions, value); }
        }

        private SystemCodeDetail _selectedAdultsLocatedTogether;
        public SystemCodeDetail SelectedAdultsLocatedTogether
        {
            get => _selectedAdultsLocatedTogether;
            set
            {
                if (this._selectedAdultsLocatedTogether == value) return;
                this._selectedAdultsLocatedTogether = value;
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
        public bool isApplicantRelationshipOther;
        public bool IsApplicantRelationshipOther
        {
            get => isApplicantRelationshipOther;
            set { SetProperty(ref isApplicantRelationshipOther, value); }
        }

        private SystemCodeDetail _selectedTimeWalkedNearestPrimarySchool;

        public SystemCodeDetail SelectedTimeWalkedNearestPrimarySchool
        {
            get => _selectedTimeWalkedNearestPrimarySchool;
            set
            {
                if (this._selectedTimeWalkedNearestPrimarySchool == value) return;
                this._selectedTimeWalkedNearestPrimarySchool = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedPrimarySchoolNearby;

        public SystemCodeDetail SelectedPrimarySchoolNearby
        {
            get => _selectedPrimarySchoolNearby;
            set
            {
                if (this._selectedPrimarySchoolNearby == value) return;
                this._selectedPrimarySchoolNearby = value;
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedMovedLivingArrangement
        {
            get { return MovedLivingArrangement; }
            set => SetProperty(ref MovedLivingArrangement, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDryWaterSourceSameAsRainySeason
        {
            get => DryWaterSourceSameAsRainySeason;
            set => SetProperty(ref DryWaterSourceSameAsRainySeason, value);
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

        private bool _isWalkingtoWaterSource;
        public bool IsWalkingtoWaterSource
        {
            get => _isWalkingtoWaterSource;
            set => SetProperty(ref _isWalkingtoWaterSource, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedAccessPostoralLand
        {
            get => PastoralLandAccess;
            set => SetProperty(ref PastoralLandAccess, value);
        }


        private bool _drySeasonWaterSourceNotSameAsRainySeason;
        public bool DrySeasonWaterSourceNotSameAsRainySeason
        {
            get => _drySeasonWaterSourceNotSameAsRainySeason;
            set => SetProperty(ref _drySeasonWaterSourceNotSameAsRainySeason, value);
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

                if (_selectedMainIncome.Description.Contains("Other"))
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedWallTypes
        {
            get => WallTypes;
            set => SetProperty(ref WallTypes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLightingSource
        {
            get => LightingSource;
            set => SetProperty(ref LightingSource, value);

        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedDryWaterSource
        {
            get => DryWaterSource;
            set => SetProperty(ref DryWaterSource, value);
        }


        private bool _otherWall;
        public bool OtherWall
        {
            get => _otherWall;
            set => SetProperty(ref _otherWall, value);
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
        private bool _otherSourceOfLightingSource;
        public bool OtherSourceOfLightingSource
        {
            get => _otherSourceOfLightingSource;
            set => SetProperty(ref _otherSourceOfLightingSource, value);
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


        private bool _otherDryWaterSource;
        public bool OtherDryWaterSource
        {
            get => _otherDryWaterSource;
            set => SetProperty(ref _otherDryWaterSource, value);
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



        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanAnswers
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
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


        public bool isLostChildrenUnder5Years;
        public bool IsLostChildrenUnder5Years
        {
            get => isLostChildrenUnder5Years;
            set { SetProperty(ref isLostChildrenUnder5Years, value); }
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


        public bool isWomanDiedDuringBirth;
        public bool IsWomanDiedDuringBirth
        {
            get => isWomanDiedDuringBirth;
            set { SetProperty(ref isWomanDiedDuringBirth, value); }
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsHouseHoldReturnee
        {
            get => IsHouseholdReturnee;
            set => SetProperty(ref IsHouseholdReturnee, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedWaterSourceTime
        {
            get => WaterSourceTime;
            set => SetProperty(ref WaterSourceTime, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdToiletShared
        {
            get => IsToiletShared;
            set => SetProperty(ref IsToiletShared, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedWaterSource
        {
            get => WaterSource;
            set => SetProperty(ref WaterSource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedElectricitySource
        {
            get => ElectricitySource;
            set => SetProperty(ref ElectricitySource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedEnergySource
        {
            get => EnergySource;
            set => SetProperty(ref EnergySource, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasToiletFacility
        {
            get => HasToiletFacility;
            set => SetProperty(ref HasToiletFacility, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedToiletId
        {
            get => ToiletId;
            set => SetProperty(ref ToiletId, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedHasLandAccess
        {
            get => HasLandAccess;
            set => SetProperty(ref HasLandAccess, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLandOwnership
        {
            get => LandOwnershipId;
            set => SetProperty(ref LandOwnershipId, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadLandUnitofMeasure
        {
            get => UnitOfMeasure;
            set => SetProperty(ref UnitOfMeasure, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasNonAgriculturalLand
        {
            get => HasNonAgricultruralLand;
            set => SetProperty(ref HasNonAgricultruralLand, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHasRealEstate
        {
            get => HasRealEstate;
            set => SetProperty(ref HasRealEstate, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedPhoneOwnership
        {
            get => PhoneNumberOwnership;
            set => SetProperty(ref PhoneNumberOwnership, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdMoved
        {
            get => IsHouseholdMoved;
            set => SetProperty(ref IsHouseholdMoved, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpCamps
        {
            get => allIdpCamps;
            set => SetProperty(ref allIdpCamps, value);

        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpReturningAreas
        {
            get => allIdpReturningAreas;
            set => SetProperty(ref allIdpReturningAreas, value);

        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIdpReturningCountries
        {
            get => allIdpReturningCountries;
            set => SetProperty(ref allIdpReturningCountries, value);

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

        public ObservableRangeCollection<State> LoadedAllStates
        {
            get { return States; }
            set => SetProperty(ref States, value);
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

        public ObservableRangeCollection<District> LoadedRelocationDistricts
        {
            get => RelocationDistricts;
            set => SetProperty(ref RelocationDistricts, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedRoofTypes
        {
            get => RoofTypes;
            set => SetProperty(ref RoofTypes, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedPrimarySchoolNearby
        {
            get => PrimarySchoolNearby;
            set => SetProperty(ref PrimarySchoolNearby, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedHealthFacilityTravelTime
        {
            get => FacilityTravelTime;
            set => SetProperty(ref FacilityTravelTime, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedClinicFrequency
        {
            get => ClinicFrequency;
            set => SetProperty(ref ClinicFrequency, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedFloorTypes
        {
            get => FloorTypes;
            set => SetProperty(ref FloorTypes, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedApplicantRelationshipOptions
        {
            get => ApplicantRelationshipOptions;
            set => SetProperty(ref ApplicantRelationshipOptions, value);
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


        public ObservableRangeCollection<Village> LoadedVillages
        {
            get => Villages;
            set => SetProperty(ref Villages, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadNonAgricultureLandUnitofMeasure
        {
            get => NonAgricultureUnitOfMeasure;
            set => SetProperty(ref NonAgricultureUnitOfMeasure, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdRaiseLivestock
        {
            get => HouseholdRaiseLivestock;
            set => SetProperty(ref HouseholdRaiseLivestock, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsNomadHousehold
        {
            get => IsNomadHousehold;
            set => SetProperty(ref IsNomadHousehold, value);
        }



        public ObservableRangeCollection<SystemCodeDetail> LoadedQuranicPrimarySchoolNearby
        {
            get => QuranicPrimarySchoolNearby;
            set => SetProperty(ref QuranicPrimarySchoolNearby, value);
        }
        private bool isMainApplicantReasonsOther = false;
        public bool IsMainApplicantReasonsOther
        {
            get => isMainApplicantReasonsOther;
            set { SetProperty(ref isMainApplicantReasonsOther, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseholdFishingMembers
        {
            get => IsHouseholdMemberFishing;
            set => SetProperty(ref IsHouseholdMemberFishing, value);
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

        private SystemCodeDetail _selectedQuranicPrimarySchoolNearby;

        public SystemCodeDetail SelectedQuranicPrimarySchoolNearby
        {
            get => _selectedQuranicPrimarySchoolNearby;
            set
            {
                if (this._selectedQuranicPrimarySchoolNearby == value) return;
                this._selectedQuranicPrimarySchoolNearby = value;
                this.OnPropertyChanged();
            }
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

        private bool hasLivestock;
        public bool HasLivestock
        {
            get => hasLivestock;
            set { SetProperty(ref hasLivestock, value); }
        }


        private bool disablebiometricquestion;
        public bool Disablebiometricquestion
        {
            get => disablebiometricquestion;
            set { SetProperty(ref disablebiometricquestion, value); }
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


        private bool _otherFloor;
        public bool OtherFloorBool
        {
            get => _otherFloor;
            set => SetProperty(ref _otherFloor, value);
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

        public bool isCommunityResident;
        public bool IsCommunityResident
        {
            get => isCommunityResident;
            set { SetProperty(ref isCommunityResident, value); }
        }

        public bool isNotCommunityResident;
        public bool IsNotCommunityResident
        {
            get => isNotCommunityResident;
            set { SetProperty(ref isNotCommunityResident, value); }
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

        private SystemCodeDetail _selectedClinicFrequency;
        public SystemCodeDetail SelectedClinicFrequency
        {
            get => _selectedClinicFrequency;
            set
            {
                if (this._selectedClinicFrequency == value) return;
                this._selectedClinicFrequency = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedHealthFacilityTime;
        public SystemCodeDetail SelectedHealthFacilityTime
        {
            get => _selectedHealthFacilityTime;
            set
            {
                if (this._selectedHealthFacilityTime == value) return;
                this._selectedHealthFacilityTime = value;
                this.OnPropertyChanged();
            }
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

        public bool HasNonAgriculturalUnitsLand
        {
            get => hasNonAgriculturalUnitsLand;
            set { SetProperty(ref hasNonAgriculturalUnitsLand, value); }
        }


        private SystemCodeDetail _selectedLandOwnership;
        public SystemCodeDetail SelectedLandOwnership
        {
            get => _selectedLandOwnership;
            set
            {
                if (this._selectedLandOwnership == value) return;
                this._selectedLandOwnership = value;
                if (_selectedLandOwnership != null && _selectedLandOwnership.Code == "Other")
                {
                    OtherLandTenure = value != null && value.Code == "Other";
                }
                else
                {
                    OtherLandTenure = false;
                }
                this.OnPropertyChanged();
            }
        }

        private bool _otherLandTenure;
        public bool OtherLandTenure
        {
            get => _otherLandTenure;
            set => SetProperty(ref _otherLandTenure, value);
        }


        private bool _canShareToiletWithOthers;
        public bool CanShareToiletWithOthers
        {
            get => _canShareToiletWithOthers;
            set => SetProperty(ref _canShareToiletWithOthers, value);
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
                if (_selectedToiletType != null && (_selectedToiletType.Code == "NeighbourToilet" || _selectedToiletType.Code == "NoToilet"))
                {
                    CanShareToiletWithOthers = false;
                }
                else
                {
                    CanShareToiletWithOthers = true;
                }

                this.OnPropertyChanged();
            }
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


        public bool HasAgricultruralLand
        {
            get => hasAgricultruralLand;
            set { SetProperty(ref hasAgricultruralLand, value); }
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
                    IsToiletFacility = _selectedHasToiletFacility.Code == "Yes";
                }
                else
                {
                    IsToiletFacility = false;
                }
                this.OnPropertyChanged();
            }
        }

        public bool IsToiletFacility
        {
            get => isToiletFacility;
            set { SetProperty(ref isToiletFacility, value); }
        }

        private bool _otherMainSourceOfCookingEnergy;
        public bool OtherMainSourceOfCookingEnergy
        {
            get => _otherMainSourceOfCookingEnergy;
            set => SetProperty(ref _otherMainSourceOfCookingEnergy, value);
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

        private bool _otherMainSourceOfWater;
        public bool OtherMainSourceOfWater
        {
            get => _otherMainSourceOfWater;
            set => SetProperty(ref _otherMainSourceOfWater, value);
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

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsNonLivingInIdpCamp
        {
            get => IsNonLivingInIDCamp;
            set => SetProperty(ref IsNonLivingInIDCamp, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedIsLivingInIdpCamp
        {
            get => IsLivingInIDCamp;
            set => SetProperty(ref IsLivingInIDCamp, value);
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


        private State _selectedReturneeStateId;
        public State SelectedReturneeStateId
        {
            get => _selectedReturneeStateId;
            set
            {
                if (this._selectedReturneeStateId == value) return;
                this._selectedReturneeStateId = value;
                this.OnPropertyChanged();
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

        //
        private State _selectedRelocationState;
        public State SelectedRelocationState
        {
            get => _selectedRelocationState;
            set
            {
                if (this._selectedRelocationState == value) return;
                this._selectedRelocationState = value;
                this.OnPropertyChanged();
            }
        }

        private Regions _selectedRelocationRegion;
        public Regions SelectedRelocationRegion
        {
            get => _selectedRelocationRegion;
            set
            {
                if (this._selectedRelocationRegion == value) return;
                this._selectedRelocationRegion = value;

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

        private bool isOtherReturneeCountry;
        public bool IsOtherReturneeCountry
        {
            get => isOtherReturneeCountry;
            set
            {
                SetProperty(ref isOtherReturneeCountry, value);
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

        private bool isReturnee;
        public bool IsReturnee
        {
            get => isReturnee;
            set
            {
                SetProperty(ref isReturnee, value);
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
                    IsNotSomaliaReturnee = false;
                    IsSomaliaReturnee = false;
                    IsNotReturnee = true;
                }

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
        private bool _householdMovedMonths;
        public bool HouseholdMovedMonths
        {
            get => _householdMovedMonths;
            set => SetProperty(ref _householdMovedMonths, value);
        }

        private bool _otherTypeOfHouse;
        public bool OtherTypeOfHouse
        {
            get => _otherTypeOfHouse;
            set => SetProperty(ref _otherTypeOfHouse, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseType
        {
            get => HouseType;
            set => SetProperty(ref HouseType, value);
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedHouseOwnership
        {
            get => HouseOwnerShip;
            set => SetProperty(ref HouseOwnerShip, value);
        }
        public ObservableRangeCollection<SystemCodeDetail> LoadedIsIdpHousehold
        {
            get => IsIDHousehold;
            set => SetProperty(ref IsIDHousehold, value);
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

        private bool _isNotHomeless;
        public bool IsNotHomeless
        {
            get => _isNotHomeless;
            set => SetProperty(ref _isNotHomeless, value);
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

        public bool OtherHouseOwnership { get; set; }

        public ObservableRangeCollection<SystemCodeDetail> LoadedIsApplicantHead
        {
            get => IsApplicantHead;
            set => SetProperty(ref IsApplicantHead, value);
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


        public ObservableRangeCollection<RegistrationPeriod> LoadedRegistrationPeriods
        {
            get => RegistrationPeriods;
            set => SetProperty(ref RegistrationPeriods, value);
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
        public ObservableRangeCollection<SystemCodeDetail> LoadedIdentityOptions
        {
            get => IdentityType;
            set => SetProperty(ref IdentityType, value);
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
        private bool allowIdentityPhotoCapture;

        public bool AllowIdentityPhotoCapture
        {
            get => allowIdentityPhotoCapture;
            set { SetProperty(ref allowIdentityPhotoCapture, value); }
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

        private bool isNationalIdType = false;
        public bool IsNationalIdType
        {
            get => isNationalIdType;
            set { SetProperty(ref isNationalIdType, value); }
        }
        public ObservableRangeCollection<Community> LoadedCommunities
        {
            get => Communities;
            set => SetProperty(ref Communities, value);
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
        public ObservableRangeCollection<RegistrationCentres> LoadedRegistrationCentres
        {
            get => RegistrationCentres;
            set => SetProperty(ref RegistrationCentres, value);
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
        private string identificationImagePath;

        public string IdentificationImagePath
        {
            get => identificationImagePath;

            set
            {
                SetProperty(ref identificationImagePath, value);
            }
        }

        private string householdNumberImagePath;

        public string HouseholdNumberImagePath
        {
            get => householdNumberImagePath;

            set
            {
                SetProperty(ref householdNumberImagePath, value);
            }
        }



        private string householdStructureImagePath;

        public string HouseholdStructureImagePath
        {
            get => householdStructureImagePath;

            set
            {
                SetProperty(ref householdStructureImagePath, value);
            }
        }


        private bool _canAddMember;

        public bool CanAddMember
        {
            set => SetProperty(ref _canAddMember, value);
            get => _canAddMember;
        }

        public VerificationVisitHousehold HouseholdVerification { get; set; }



        private HouseholdService _householdServices;
        public HouseholdService HouseholdService
        {
            get => _householdServices;
            set
            {
                if (_householdServices != value)
                {
                    _householdServices = value;
                    OnPropertyChanged(nameof(HouseholdService));
                }
            }
        }




        private string membersCount;

        public string MembersCount
        {
            get => membersCount;
            set => SetProperty(ref membersCount, value);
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

        private string fillFormLabel;

        public string FillFormLabel
        {
            get => fillFormLabel;
            set => SetProperty(ref fillFormLabel, value);
        }
        private async void OnSelectedRegMember(RegistrationMember item)
        {
            try
            {
                if (item == null)
                    return;
                await Shell.Current.GoToAsync($"{nameof(SupervisorHouseholdMembersRegistrationPage)}?{nameof(SupervisorHouseholdMembersRegistrationPage.RegistrationId)}={item.HouseholdId}&{nameof(SupervisorHouseholdMembersRegistrationPage.MemberId)}={item.MemberUniqueId}");
            }
            catch (Exception e)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.ErrorOccured,
                    message: e.Message,
                    AppResources.OK
                );

            }

        }

        private bool _isConsentPending;

        public bool IsConsentPending
        {
            get => _isConsentPending;
            set
            {
                SetProperty(ref _isConsentPending, value);
            }
        }


        private bool _isPossibleDuplicate;

        public bool IsPossibleDuplicate
        {
            get => _isPossibleDuplicate;
            set
            {
                SetProperty(ref _isPossibleDuplicate, value);
            }
        }

        private bool isPendingApproval;

        public bool IsPendingApproval
        {
            get => isPendingApproval;
            set
            {
                SetProperty(ref isPendingApproval, value);
            }
        }

        private bool isApproved;

        public bool IsApproved
        {
            get => isApproved;
            set
            {
                SetProperty(ref isApproved, value);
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

        public ObservableCollection<RegistrationMember> GetHouseholdMembers(int id)
        {
            var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");
            var items = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", id.ToString());
            var hh = new ObservableCollection<RegistrationMember>();
            foreach (var item in items)
            {
                item.Sex = App.Database.SystemCodeDetailGetById(Convert.ToInt32(item.SexId));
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

        private HouseholdCharacteristics _householdCharacteristics;
        public HouseholdCharacteristics Characteristics
        {
            get => _householdCharacteristics;
            set
            {
                if (_householdCharacteristics != value)
                {
                    _householdCharacteristics = value;
                    OnPropertyChanged(nameof(Characteristics));
                }
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedLivestocks
        {
            get { return allLivestocks; }
            set => SetProperty(ref allLivestocks, value);
        }


        private ObservableCollection<SelectableItemWrapper<SystemCodeDetail>> GetKeyedDurableGoodsAmount()
        {
            var selected = LoadedAllDurableGoods
                .Where(p => p.IsSelected == true)
                .ToList();
            return new ObservableCollection<SelectableItemWrapper<SystemCodeDetail>>(selected);
        }

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllDurableGoods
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

        private List<HouseholdIncome> _householdIncome { get; set; }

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

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedAllMonthsAway
        {
            get { return _allMonthsAway; }
            set => SetProperty(ref _allMonthsAway, value);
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

        private ICommand _returntoListommand;

        public ICommand ReturntoListCommand => _returntoListommand ?? (_returntoListommand = new Command(async () => await ExecuteReturntoListCommand()));

        private async Task ExecuteReturntoListCommand()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(HouseholdsRegistrationsInProgressPage)}");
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


        private ICommand _deleteHouseholdCommand;

        public ICommand DeleteHouseholdCommand => _deleteHouseholdCommand ?? (_deleteHouseholdCommand = new Command(async () => await ExecuteDeleteHousehold()));

        private async Task ExecuteDeleteHousehold()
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

                    await App.Current.MainPage.DisplayAlert( title: "Operation Successful!",  message: "Household details have been successfully deleted.", "OK");
                    IsBusy = false;
                    await Shell.Current.GoToAsync($"//{nameof(HouseholdsRegistrationsInProgressPage)}");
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
        private ICommand _newHouseholdMemberCommand;

        public ICommand NewHouseholdMemberCommand => _newHouseholdMemberCommand ??  (_newHouseholdMemberCommand = new Command(async () => await ExecuteNewHouseholdMember()));

        private async Task ExecuteNewHouseholdMember()
        {
            try
            {
                //await Shell.Current.GoToAsync($"{nameof(HouseholdMembersRegistrationPage)}?{nameof(HouseholdMembersRegistrationPage.RegistrationId)}={Household.Id}");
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
        private ICommand _completedFormCommand;

        public ICommand CompleteHouseholdCommand => _completedFormCommand ?? (_completedFormCommand = new Command(async () => await ExecuteCompleteForm()));

        private async Task ExecuteCompleteForm()
        {
            try
            {
                var members = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", Household.Id.ToString());
                var membersCount = members.Count();

                if (membersCount != Household.NumberOfHouseholdMembers)
                {
                    await App.Current.MainPage.DisplayAlert(
                        title: "Operation Declined!",
                        message: $" The {membersCount} Filled Household Members  are not equal to {Household.NumberOfHouseholdMembers} members indicated on the Household Registration.",
                        "OK"
                    );
                    return;
                }
                await Shell.Current.GoToAsync($"{nameof(RegistrationConfirmationPage)}?{nameof(RegistrationConfirmationPage.RegistrationId)}={Household.Id}");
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
        [RelayCommand]
        private async Task ApproveHousehold()
        {
            try
            {
                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.MarkedReadyToSync, AppResources.Proceed, AppResources.Cancel);
                if (confirm)
                {
                    // UserDialogs.Instance.ShowLoading("Please Wait, Approving Household Details.........", MaskType.Gradient);
                    IsBusy = true;
                    //var initResult = await _fingerPrintService.LaunchAsync();
                    //if (initResult.Success)
                    //{
                    //    UserDialogs.Instance.HideLoading();
                    //    UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                    //    var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
                    //    UserDialogs.Instance.HideLoading();
                    //    if (captureResult.Success == true)
                    //    {
                    //        UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

                    //        if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                    //        {
                    //            await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //            UserDialogs.Instance.HideLoading();
                    //            IsBusy = false;
                    //        }

                    //        if (captureResult.Area < 60 || captureResult.Area is null)
                    //        {
                    //            await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                    //            UserDialogs.Instance.HideLoading();
                    //            IsBusy = false;
                    //        }

                    //        if (captureResult.Quality < 60 || captureResult.Quality is null)
                    //        {
                    //            await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //            UserDialogs.Instance.HideLoading();
                    //            IsBusy = false;
                    //        }
                    //        UserDialogs.Instance.HideLoading();
                            //var fpBmp = _fingerPrintService.GenerateBmp(captureResult.FpImage);

                            var reg = this.Household;

                            //var householdcharacteristics = App.Database.GetTableRow<HouseholdCharacteristics>("HouseholdCharacteristics", "HouseholdId", reg.Id.ToString());
                           
                            //var householdservices = App.Database.GetTableRow<HouseholdService>("HouseholdService", "HouseholdId", reg.Id.ToString());

                            //if(householdservices== null)
                            //{
                            //    await App.Current.MainPage.DisplayAlert(
                            //    title:"Incomplete Household Details",
                            //    message: "The Household Details is Incomplete and missing Access to Servcies Details. Please rejected the record for correction. The household cannot be approved.",
                            //    AppResources.OK);
                            //    return;
                            //}

                            //if (householdcharacteristics == null)
                            //{
                            //    await App.Current.MainPage.DisplayAlert(
                            //    title: "Incomplete Household Details",
                            //    message: "The Household Details is Incomplete and missing Household Characteristics Details. Please rejected the record for correction.The household cannot be approved.",
                            //    AppResources.OK);
                            //    return;
                            //}

                            var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.Current.UserName.ToString());
                            
                             reg.SupervisedOn = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
                            
                             reg.SupervisorId = enumerator.Id;

                            var IsRegistration = 1;

                            var IsRegistrationUpdates = 3;

                            var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");

                            if (reg.TypeId == IsRegistration)
                            {
                                IsBusy = false;
                                reg.StatusId = approved.Id;
                                await App.Database.UpdateAsync(reg);
                                await App.Current.MainPage.DisplayAlert(
                                title: AppResources.Success,
                                message: "The Household Registration has been Marked as Complete. This is Now Ready to Sync",
                                AppResources.OK);
                                await Shell.Current.GoToAsync($"../{nameof(SupervisorRegisteredHouseholdsPage)}?{nameof(SupervisorRegisteredHouseholdsPage.EnumeratoId)}={reg.EnumeratorId}",true);
                        
                           }
                            if (reg.TypeId == IsRegistrationUpdates)
                            {
                                IsBusy = false;
                                reg.StatusId = approved.Id;
                                await App.Database.UpdateAsync(reg);
                                await App.Current.MainPage.DisplayAlert(
                                title: AppResources.Success,
                                message: "The Household Registration has been Marked as Complete. This is Now Ready to Sync",
                                AppResources.OK);
                                await Shell.Current.GoToAsync($"../{nameof(SupervisorHouseholdRegistrationUpdatesListPage)}", true);
                            
                            }
                          }
                        else
                        {
                            IsBusy = false;
                           // await UserDialogs.Instance.AlertAsync(title: "Capturing FingerPrint", message: $"There was an error capturing the Fingerprint\n {captureResult.Message}", okText: "OK");
                           // UserDialogs.Instance.HideLoading();
                             return;
                            //await _fingerPrintService.ReleaseAsync();
                        }
                        //}
                        //else
                        //{
                        //    IsBusy = false;
                        //    await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                        //    UserDialogs.Instance.HideLoading();
                        //    await _fingerPrintService.ReleaseAsync();
                        //}
                        //}
                return;
            }
            catch (Exception e)
            {
                IsBusy = false;
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.OK,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }



        [RelayCommand]
        private async Task RejectHousehold()
        {
            try
            {
                var reg = this.Household;
                await App.Database.UpdateAsync(reg);
                await Shell.Current.GoToAsync($"../{nameof(SupervisorRegistrationsApprovalsPage)}?{nameof(SupervisorRegistrationsApprovalsPage.RegistrationId)}={Household.Id}&{nameof(SupervisorRegistrationsApprovalsPage.ApprovalType)}={false}");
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

        [RelayCommand]
        private async Task HouseholdMemberList()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorRegistrationMembersListPage)}?{nameof(SupervisorRegistrationMembersListPage.RegistrationId)}={Household.Id}");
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
        private async Task RandomSurveyResponses()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorRandomSurveyResponsePage)}?{nameof(SupervisorRandomSurveyResponsePage.RegistrationId)}={Household.Id}");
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
        private async Task HouseholdFamilyTree()
        {
            try
            {
                await Shell.Current.GoToAsync($"{nameof(SupervisorHouseholdFamilyTreePage)}?{nameof(SupervisorHouseholdFamilyTreePage.RegistrationId)}={Household.Id}");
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