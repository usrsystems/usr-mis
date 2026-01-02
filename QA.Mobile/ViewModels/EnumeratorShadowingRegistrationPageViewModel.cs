using Acr.UserDialogs;
using CommunityToolkit.Mvvm.Input;
using Java.Time;
using MvvmHelpers;
using QA.Mobile.Database;
using QA.Mobile.Translations;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Android.Graphics.ColorSpace;

namespace QA.Mobile.ViewModels
{

    public partial class EnumeratorShadowingRegistrationPageViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();

        public ObservableRangeCollection<SystemCodeDetail> AssementAnswers = new();

        public EnumeratorShadowingRegistrationPageViewModel(string? id, int EnumeratorId)
        {
            EnumeratorInfor = App.Database.GetTableRow<Enumerator>("Enumerator", "Id", EnumeratorId.ToString());

            //boolanswers
            var boolanswers = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in boolanswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanAnswers.Add((SystemCodeDetail)item);
            }

            var shadowingAssessment = App.Database.SystemCodeDetailsGetByCode("ShadowingAssessment");
            foreach (var item in shadowingAssessment)
            {
                item.Description = Translate(item.Code);
                LoadedShadowingAssements.Add((SystemCodeDetail)item);
            }


            if (!string.IsNullOrEmpty(id))
            {
                ShadowingCheckList = App.Database.GetTableRow<EnumeratorShadowingCheckList>("EnumeratorShadowingCheckList", "Id", id.ToString());

                if (ShadowingCheckList != null)
                {
                    SelectedEnumeratorAssesment = LoadedShadowingAssements.FirstOrDefault(x => x.Id == ShadowingCheckList.EnumeratorAssessmentRatingId) ?? null;
                    SelectedEnumeratorProvidedReceipt = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.ProvidedReceiptId) ?? null;
                    SelectedSatisfiedWithDataCollection = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.SatisfiedWithDataQualityId) ?? null;
                    SelectedEnumeratorReadBiometricInformedConsent = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.ReadBiometricConsentScriptId) ?? null;
                    SelectedRespondentNotComfortable = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.RespondentUncomfortableId) ?? null;
                    SelectedAgreedProvideInformation = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AgreedToProvideInfoId) ?? null;
                    SelectedEnumeratorIntroduced = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.EnumeratorIntroducedId) ?? null;
                    SelectedEnumeratorExplainedVisit = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.ExplainedAnotherEnuemratorVisitId) ?? null;
                    SelectedExplainedObjective = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.ExplainedObjectiveId) ?? null;
                    SelectedRepresentattiveAskedQuestions = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AllowedQuestionsId) ?? null;
                    SelectedEnumeratorAnsweredQuestionsWell = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AnsweredQuestionsWellId) ?? null;
                    SelectedAppliedDefinationofHousehold = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AppliedHouseholdDefinitionId) ?? null;
                    SelectedRespondentWasAdult = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.RespondentIsAdultId) ?? null;
                    SelectedRespondentWasPartOfHousehold = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.RespondentIsHouseholdMemberId) ?? null;
                    SelectedAskedForIdentificationDocuments = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AskedForIDDocumentsId) ?? null;
                    SelectedEnumeratorUsedProvidedIDCards = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.UsedIDCardsForDataId) ?? null;
                    SelectedEnumeratorAskedAllQuestions = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AskedAllQuestionsId) ?? null;
                    SelectedEnumeratorAskedLeadingQuestions = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.AskedLeadingQuestionsId) ?? null;
                    SelectedEnumeratorVerifiedAssets = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.VerifiedAssetsId) ?? null;
                    SelectedEnumeratorRemainPleasant = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.PleasantThroughoutId) ?? null;
                    SelectedEnumeratorPhontNumberEffort = LoadedBooleanAnswers.FirstOrDefault(x => x.Id == ShadowingCheckList.EffortToGetPhoneNumberId) ?? null;
                }
            }
            else
            {
                ShadowingCheckList = new EnumeratorShadowingCheckList();
                ShadowingCheckList.EnumeratorId = EnumeratorId;
            }


        }


        private bool isNotComfortableDuringInterview = false;
        public bool IsNotComfortableDuringInterview
        {
            get => isNotComfortableDuringInterview;
            set { SetProperty(ref isNotComfortableDuringInterview, value); }
        }

        private bool isRepresentativeNotAgreedToProvideInformation = false;
        public bool IsRepresentativeNotAgreedToProvideInformation
        {
            get => isRepresentativeNotAgreedToProvideInformation;
            set { SetProperty(ref isRepresentativeNotAgreedToProvideInformation, value); }
        }

        private bool isEnumeratorDidntAllowQuestioning = false;
        public bool IsEnumeratorDidntAllowQuestioning
        {
            get => isEnumeratorDidntAllowQuestioning;
            set { SetProperty(ref isEnumeratorDidntAllowQuestioning, value); }
        }

        private bool isDocumentsAskedAndProvided = false;
        public bool IsDocumentsAskedAndProvided
        {
            get => isDocumentsAskedAndProvided;
            set { SetProperty(ref isDocumentsAskedAndProvided, value); }
        }


        public EnumeratorShadowingCheckList ShadowingCheckList { get; set; }

        public Enumerator EnumeratorInfor { get; set; }

        private SystemCodeDetail _selectedEnumeratorAssesment;
        public SystemCodeDetail SelectedEnumeratorAssesment
        {
            get => _selectedEnumeratorAssesment;
            set
            {
                if (this._selectedEnumeratorAssesment == value) return;
                this._selectedEnumeratorAssesment = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedSatisfiedWithDataCollection;
        public SystemCodeDetail SelectedSatisfiedWithDataCollection
        {
            get => _selectedSatisfiedWithDataCollection;
            set
            {
                if (this._selectedSatisfiedWithDataCollection == value) return;
                this._selectedSatisfiedWithDataCollection = value;

                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorProvidedReceipt;
        public SystemCodeDetail SelectedEnumeratorProvidedReceipt
        {
            get => _selectedEnumeratorProvidedReceipt;
            set
            {
                if (this._selectedEnumeratorProvidedReceipt == value) return;
                this._selectedEnumeratorProvidedReceipt = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorGetThumbPrint;
        public SystemCodeDetail SelectedEnumeratorGetThumbPrint
        {
            get => _selectedEnumeratorGetThumbPrint;
            set
            {
                if (this._selectedEnumeratorGetThumbPrint == value) return;
                this._selectedEnumeratorGetThumbPrint = value;
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedEnumeratorReadBiometricInformedConsent;
        public SystemCodeDetail SelectedEnumeratorReadBiometricInformedConsent
        {
            get => _selectedEnumeratorReadBiometricInformedConsent;
            set
            {
                if (this._selectedEnumeratorReadBiometricInformedConsent == value) return;
                this._selectedEnumeratorReadBiometricInformedConsent = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedRespondentNotComfortable;
        public SystemCodeDetail SelectedRespondentNotComfortable
        {
            get => _selectedRespondentNotComfortable;
            set
            {
                if (this._selectedRespondentNotComfortable == value) return;
                this._selectedRespondentNotComfortable = value;
                if (_selectedRespondentNotComfortable != null && _selectedRespondentNotComfortable.Code == "Yes")
                {
                    IsNotComfortableDuringInterview = true;
                }
                else
                {
                    IsNotComfortableDuringInterview = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorRemainPleasant;
        public SystemCodeDetail SelectedEnumeratorRemainPleasant
        {
            get => _selectedEnumeratorRemainPleasant;
            set
            {
                if (this._selectedEnumeratorRemainPleasant == value) return;
                this._selectedEnumeratorRemainPleasant = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorVerifiedAssets;
        public SystemCodeDetail SelectedEnumeratorVerifiedAssets
        {
            get => _selectedEnumeratorVerifiedAssets;
            set
            {
                if (this._selectedEnumeratorVerifiedAssets == value) return;
                this._selectedEnumeratorVerifiedAssets = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedEnumeratorAskedLeadingQuestions;
        public SystemCodeDetail SelectedEnumeratorAskedLeadingQuestions
        {
            get => _selectedEnumeratorAskedLeadingQuestions;
            set
            {
                if (this._selectedEnumeratorAskedLeadingQuestions == value) return;
                this._selectedEnumeratorAskedLeadingQuestions = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedEnumeratorPhontNumberEffort;
        public SystemCodeDetail SelectedEnumeratorPhontNumberEffort
        {
            get => _selectedEnumeratorPhontNumberEffort;
            set
            {
                if (this._selectedEnumeratorPhontNumberEffort == value) return;
                this._selectedEnumeratorPhontNumberEffort = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedPutEffortToGetPhonNumbers;
        public SystemCodeDetail SelectedPutEffortToGetPhonNumbers
        {
            get => _selectedPutEffortToGetPhonNumbers;
            set
            {
                if (this._selectedPutEffortToGetPhonNumbers == value) return;
                this._selectedPutEffortToGetPhonNumbers = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedEnumeratorAskedAllQuestions;
        public SystemCodeDetail SelectedEnumeratorAskedAllQuestions
        {
            get => _selectedEnumeratorAskedAllQuestions;
            set
            {
                if (this._selectedEnumeratorAskedAllQuestions == value) return;
                this._selectedEnumeratorAskedAllQuestions = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorUsedProvidedIDCards;
        public SystemCodeDetail SelectedEnumeratorUsedProvidedIDCards
        {
            get => _selectedEnumeratorUsedProvidedIDCards;
            set
            {
                if (this._selectedEnumeratorUsedProvidedIDCards == value) return;
                this._selectedEnumeratorUsedProvidedIDCards = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedProvidedIDCards;
        public SystemCodeDetail SelectedProvidedIDCards
        {
            get => _selectedProvidedIDCards;
            set
            {
                if (this._selectedProvidedIDCards == value) return;
                this._selectedProvidedIDCards = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedAskedForIdentificationDocuments;
        public SystemCodeDetail SelectedAskedForIdentificationDocuments
        {
            get => _selectedAskedForIdentificationDocuments;
            set
            {
                if (this._selectedAskedForIdentificationDocuments == value) return;
                this._selectedAskedForIdentificationDocuments = value;
                if( _selectedAskedForIdentificationDocuments != null && _selectedAskedForIdentificationDocuments.Code == "Yes")
                {
                    IsDocumentsAskedAndProvided = true;
                }
                else
                {
                    IsDocumentsAskedAndProvided = false;
                }
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedRespondentWasPartOfHousehold;
        public SystemCodeDetail SelectedRespondentWasPartOfHousehold
        {
            get => _selectedRespondentWasPartOfHousehold;
            set
            {
                if (this._selectedRespondentWasPartOfHousehold == value) return;
                this._selectedRespondentWasPartOfHousehold = value;
                this.OnPropertyChanged();
            }
        }



        private SystemCodeDetail _selectedRespondentWasAdult;
        public SystemCodeDetail SelectedRespondentWasAdult
        {
            get => _selectedRespondentWasAdult;
            set
            {
                if (this._selectedRespondentWasAdult == value) return;
                this._selectedRespondentWasAdult = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedAppliedDefinationofHousehold;
        public SystemCodeDetail SelectedAppliedDefinationofHousehold
        {
            get => _selectedAppliedDefinationofHousehold;
            set
            {
                if (this._selectedAppliedDefinationofHousehold == value) return;
                this._selectedAppliedDefinationofHousehold = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorAnsweredQuestionsWell;
        public SystemCodeDetail SelectedEnumeratorAnsweredQuestionsWell
        {
            get => _selectedEnumeratorAnsweredQuestionsWell;
            set
            {
                if (this._selectedEnumeratorAnsweredQuestionsWell == value) return;
                this._selectedEnumeratorAnsweredQuestionsWell = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedRepresentattiveAskedQuestions;
        public SystemCodeDetail SelectedRepresentattiveAskedQuestions
        {
            get => _selectedRepresentattiveAskedQuestions;
            set
            {
                if (this._selectedRepresentattiveAskedQuestions == value) return;
                this._selectedRepresentattiveAskedQuestions = value;
                if (_selectedRepresentattiveAskedQuestions != null && _selectedRepresentattiveAskedQuestions.Code == "Yes")
                {
                    IsEnumeratorDidntAllowQuestioning = true;
                }
                else
                {
                    IsEnumeratorDidntAllowQuestioning = false;
                }
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedExplainedObjective;
        public SystemCodeDetail SelectedExplainedObjective
        {
            get => _selectedExplainedObjective;
            set
            {
                if (this._selectedExplainedObjective == value) return;
                this._selectedExplainedObjective = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedEnumeratorIntroduced;

        public SystemCodeDetail SelectedEnumeratorIntroduced
        {
            get => _selectedEnumeratorIntroduced;
            set
            {
                if (this._selectedEnumeratorIntroduced == value) return;
                this._selectedEnumeratorIntroduced = value;
                this.OnPropertyChanged();
            }
        }

        private SystemCodeDetail _selectedEnumeratorExplainedVisit;
        public SystemCodeDetail SelectedEnumeratorExplainedVisit
        {
            get => _selectedEnumeratorExplainedVisit;
            set
            {
                if (this._selectedEnumeratorExplainedVisit == value) return;
                this._selectedEnumeratorExplainedVisit = value;
                this.OnPropertyChanged();
            }
        }


        private SystemCodeDetail _selectedAgreedProvideInformation;
        public SystemCodeDetail SelectedAgreedProvideInformation
        {
            get => _selectedAgreedProvideInformation;
            set
            {
                if (this._selectedAgreedProvideInformation == value) return;
                this._selectedAgreedProvideInformation = value;
                if (_selectedAgreedProvideInformation != null && _selectedAgreedProvideInformation.Code == "Yes")
                {
                    IsRepresentativeNotAgreedToProvideInformation = false;
                }
                else
                {
                    IsRepresentativeNotAgreedToProvideInformation = true;
                }
                this.OnPropertyChanged();
            }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedShadowingAssements
        {
            get => AssementAnswers;
            set => SetProperty(ref AssementAnswers, value);
        }


        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanAnswers
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }


        [RelayCommand]
        private async Task SaveShadowing()
        {
            try
            {
                var reg = this.ShadowingCheckList;
                if (reg == null)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Please fill in the required fields.", "OK");
                    return;
                }
                if (reg.EnumeratorId < 1)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Enumerator Details is Missing. Please Scan the Correct QR Code.", "OK");
                    return;
                }

                if (SelectedAgreedProvideInformation != null)
                {
                    reg.AgreedToProvideInfoId = SelectedAgreedProvideInformation.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "The household representative agreed to provide information.", "OK");
                    return;
                }


                if (string.IsNullOrEmpty(reg.InterviewLocation))
                {
                    await App.Current.MainPage.DisplayAlert("Error", "The interview is being conducted at the doorstep of house, inside the house or at a public place away from the house?", "OK");
                    return;
                }

                if (SelectedEnumeratorIntroduced != null)
                {
                    reg.EnumeratorIntroducedId = SelectedEnumeratorIntroduced.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator introduce him/herself?", "OK");
                    return;
                }

                if (SelectedExplainedObjective != null)
                {
                    reg.ExplainedObjectiveId = SelectedExplainedObjective.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did the enumerator adequately explain the objective of the visit?", "OK");
                    return;
                }

                if (SelectedRepresentattiveAskedQuestions != null)
                {
                    reg.AllowedQuestionsId = SelectedRepresentattiveAskedQuestions.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did the enumerator allow the household representative to ask questions?", "OK");
                    return;
                }

                if (SelectedRepresentattiveAskedQuestions != null && SelectedRepresentattiveAskedQuestions.Code == "Yes")
                {
                    if (SelectedEnumeratorAnsweredQuestionsWell != null)
                    {
                        reg.AnsweredQuestionsWellId = SelectedEnumeratorAnsweredQuestionsWell?.Id ?? null;
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert("Error", "Did the enumerator answer any such questions well?", "OK");
                        return;
                    }
                }

                if (SelectedAppliedDefinationofHousehold != null)
                {
                    reg.AppliedHouseholdDefinitionId = SelectedAppliedDefinationofHousehold.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator apply the definition of household before starting the survey?", "OK");
                    return;
                }

                if (SelectedRespondentWasAdult != null)
                {
                    reg.RespondentIsAdultId = SelectedRespondentWasAdult.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", " Was the respondent an adult?", "OK");
                    return;
                }

                if (SelectedRespondentWasPartOfHousehold != null)
                {
                    reg.RespondentIsHouseholdMemberId = SelectedRespondentWasPartOfHousehold.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Was the respondent part of the household ?", "OK");
                    return;
                }



                if (SelectedAskedForIdentificationDocuments != null)
                {
                    reg.AskedForIDDocumentsId = SelectedAskedForIdentificationDocuments.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did the enumerator ask the household representative and members to provide any identification documents?", "OK");
                    return;
                }

                if (SelectedAskedForIdentificationDocuments != null && SelectedAskedForIdentificationDocuments.Code == "Yes")
                {
                    if (SelectedEnumeratorUsedProvidedIDCards != null)
                    {
                        reg.UsedIDCardsForDataId = SelectedEnumeratorUsedProvidedIDCards.Id;
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert("Error", "Did enumerator use ID cards to collect the information?", "OK");
                        return;
                    }
                }


                if (SelectedEnumeratorAskedAllQuestions != null)
                {
                    reg.AskedAllQuestionsId = SelectedEnumeratorAskedAllQuestions.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator ask all the questions?", "OK");
                    return;
                }


                if (SelectedEnumeratorPhontNumberEffort != null)
                {
                    reg.EffortToGetPhoneNumberId = SelectedEnumeratorPhontNumberEffort.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator make an effort to get mobile phone number of the household member(s)?", "OK");
                    return;

                }

                if (SelectedEnumeratorAskedLeadingQuestions != null)
                {
                    reg.AskedLeadingQuestionsId = SelectedEnumeratorAskedLeadingQuestions.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator ask leading questions?", "OK");
                    return;
                }

                if (SelectedEnumeratorVerifiedAssets != null)
                {
                    reg.VerifiedAssetsId = SelectedEnumeratorVerifiedAssets.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", " Did enumerator verify household assets? ", "OK");
                    return;
                }


                if (SelectedEnumeratorRemainPleasant != null)
                {
                    reg.PleasantThroughoutId = SelectedEnumeratorRemainPleasant.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator remain pleasant throughout the interview?  ", "OK");
                    return;
                }

                if (SelectedRespondentNotComfortable != null)
                {
                    reg.RespondentUncomfortableId = SelectedRespondentNotComfortable.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Was there a time when respondent did not appear comfortable during the interview?  ", "OK");
                    return;
                }
                if (SelectedRespondentNotComfortable != null && SelectedRespondentNotComfortable.Code == "Yes")
                {
                    if (string.IsNullOrEmpty(reg.ReasonUncomfortable))
                    {
                        await App.Current.MainPage.DisplayAlert("Error", "If yes, what do you think the reason was?  ", "OK");
                        return;
                    }
                }

                if (SelectedEnumeratorReadBiometricInformedConsent != null)
                {
                    reg.ReadBiometricConsentScriptId = SelectedEnumeratorReadBiometricInformedConsent.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did the Enumerator read the biometrics informed consent script for every household member for which biometrics were obtained?  ", "OK");
                    return;
                }

                if (SelectedEnumeratorProvidedReceipt != null)
                {
                    reg.ProvidedReceiptId = SelectedEnumeratorProvidedReceipt.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did enumerator provide a receipt to the respondent?  ", "OK");
                    return;
                }

                if (SelectedSatisfiedWithDataCollection != null)
                {
                    reg.SatisfiedWithDataQualityId = SelectedSatisfiedWithDataCollection.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Are you satisfied with the quality of data collection?  ", "OK");
                    return;
                }

                if (reg.InterviewDurationInMinutes < 1)
                {
                    await App.Current.MainPage.DisplayAlert("Error", "How much time was taken to conduct the interview??  ", "OK");
                    return;
                }

                if (SelectedEnumeratorAssesment != null)
                {
                    reg.EnumeratorAssessmentRatingId = SelectedEnumeratorAssesment.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "What was the assessment of enumerator for this interview?  ", "OK");
                    return;
                }


                if (SelectedEnumeratorExplainedVisit != null)
                {
                    reg.ExplainedAnotherEnuemratorVisitId = SelectedEnumeratorExplainedVisit.Id;
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Did the Enumerator explain that the household might receive a visit from another Enumerator who will carry out the same process in order to ensure the quality of the data?  ", "OK");
                    return;
                }


                // Show loading while GPS is being fetched
                UserDialogs.Instance.ShowLoading(AppResources.DetectingCoordinates, MaskType.Black);
                
                //setup the location accuracy
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(60));
                var location = await Geolocation.GetLocationAsync(request, new CancellationTokenSource(TimeSpan.FromSeconds(25)).Token);

                // Always hide loading when done
                UserDialogs.Instance.HideLoading();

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

               ;
                //GPS Coordinates can only be added during initial registration
                reg.GpsLatitude = Convert.ToString(location.Latitude);
                reg.GpsLongitude = Convert.ToString(location.Longitude);
                reg.GpsAltitude = Convert.ToString(location.Altitude);
                reg.UniqueId = Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString();
                reg.ShadowingDate = DateTime.UtcNow;

                if (reg.Id > 0)
                {
                    // Save the registration data to the database
                    await App.Database.UpdateAsync(reg);
                }
                else
                {
                    // Save the registration data to the database
                    await App.Database.CreateAsync(reg);
                }

                //shadowing statistics
                var shadowingstatistics = App.Database.GetTableRow<EnumeratorShadowingStatistic>("EnumeratorShadowingStatistic", "UniqueId", reg.UniqueId.ToString());
                if (shadowingstatistics != null)
                {
                    shadowingstatistics.ShadowingDate = DateTime.UtcNow;
                    shadowingstatistics.UniqueId = reg.UniqueId;
                    shadowingstatistics.EnumeratorId = reg.EnumeratorId;
                    await App.Database.UpdateAsync(shadowingstatistics);
                }
                else
                {
                    shadowingstatistics = new EnumeratorShadowingStatistic
                    {
                        EnumeratorId = reg.EnumeratorId,
                        UniqueId = reg.UniqueId,
                        ShadowingDate = DateTime.UtcNow,
                    };
                    await App.Database.CreateAsync(shadowingstatistics);
                }


                // Navigate back to the previous page or show a success message
                await App.Current.MainPage.DisplayAlert("Success", "Enumerator shadowing registration saved successfully.", "OK");

                await Shell.Current.GoToAsync($"///{nameof(EnumeratorShadowingRegistrationListPage)}");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}