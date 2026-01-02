
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using QA.Mobile.Database;
using QA.Mobile.Views;
using QA.Mobile.Translations;
using Microsoft.Maui.Devices.Sensors;
using CommunityToolkit.Mvvm.Input;

namespace QA.Mobile.ViewModels
{
    public partial class RegistrationConfirmationViewModel : LocalBaseViewModel
    {
        public RegistrationConfirmationViewModel(int registrationId)
        {
            Registration = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());

            var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "R");

            IsRejected = Registration.StatusId == rejected.Id;

            VerificationVisitHousehold = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", registrationId.ToString());
            if (VerificationVisitHousehold != null && VerificationVisitHousehold.verified == true)
            {
                IsVerificationVisit = Registration.Id == VerificationVisitHousehold.VerifiedHouseholdId;

            }

            if(!string.IsNullOrEmpty(Registration.TrackingNo))
            {
                HasNoTrackingNumber = false;
            }
            else
            {
                HasNoTrackingNumber = true;
            }

            var booleanOptions = App.Database.SystemCodeDetailsGetByCode("BA");
            LoadedYesNoOptions.AddRange(booleanOptions);

            SlipPhotoImagePath = Registration.TrackingSlipPhoto;

           CaptureSlipPhotoCommand = new Command(DoCaptureTrackingSlipPhoto, () => MediaPicker.IsCaptureSupported);
        }

        public ICommand CaptureSlipPhotoCommand { get; }
        private async void DoCaptureTrackingSlipPhoto()
        {
            try
            {
                var sliphoto = await MediaPicker.CapturePhotoAsync();

                SlipPhotoImagePath = await LoadPhotoAsync(sliphoto);

                Console.WriteLine($"CapturePhotoAsync COMPLETED: {SlipPhotoImagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CapturePhotoAsync THREW: {ex.Message}");
            }
        }

        private string slipPhotoImagePath;

        public string SlipPhotoImagePath
        {
            get => slipPhotoImagePath;

            set
            {
                SetProperty(ref slipPhotoImagePath, value);
                SlipHasPhoto = !string.IsNullOrEmpty(value);
            }
        }

        private bool _slipHasPhoto;
        public bool SlipHasPhoto
        {
            get => _slipHasPhoto;
            set => SetProperty(ref _slipHasPhoto, value);
        }

        public Registration Registration { get; set; }
        public VerificationVisitHousehold VerificationVisitHousehold { get; set; }

        private SystemCodeDetail _selectedConsent;
        public SystemCodeDetail SelectedConsent
        {
            get => _selectedConsent;
            set
            {
                if (this._selectedConsent == value) return;
                this._selectedConsent = value;
                this.OnPropertyChanged();
            }
        }


        private bool _selectedConfirm;
        public bool SelectedConfirm
        {
            get => _selectedConfirm;
            set
            {
                if (_selectedConfirm == value) return;
                _selectedConfirm = value;
                this.OnPropertyChanged();
            }
        }

        private bool hasNoTrackingNumber;
        public bool HasNoTrackingNumber
        {
            get => hasNoTrackingNumber;
            set
            {
                SetProperty(ref hasNoTrackingNumber, value);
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
        public bool IsVerificationVisit { get; set; }
        public bool IsReassignedVerificationVisit { get; set; }

        public ObservableRangeCollection<SystemCodeDetail> YesNo = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SystemCodeDetail> LoadedYesNoOptions
        {
            get => YesNo;
            set => SetProperty(ref YesNo, value);
        }


        [RelayCommand]
        private async Task CompleteHousehold()
        {
            try
            {
                var errorMessage = "";

                var reg = this.Registration;
                //if (string.IsNullOrEmpty(reg.TrackingNo))
                //{

                //    errorMessage = "The Household Tracking No is missing. Please Scan the Tracking Slip";
                //}
                //if (string.IsNullOrEmpty(SlipPhotoImagePath))
                //{
                //    errorMessage = "Please take a photo of the Household Tracking Slip";
                //}

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    await App.Current.MainPage.DisplayAlert(title: AppResources.Error,message: errorMessage,AppResources.OK);
                    return;
                }

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.ConfirmHouseholdDetails, AppResources.HouseholdMarkedComplete, AppResources.Proceed, AppResources.Cancel);
                if (confirm)
                {
                     reg.TrackingSlipPhoto = SlipPhotoImagePath;
                    var consented = App.Database.SystemCodeDetailGetByCode("BA", "Yes");
                    var IsRegistration = 1;
                    var IsRegistrationUpdates = 3;

                    var completedtime = DateTime.UtcNow;
                    TimeSpan duration = DateTime.Parse(completedtime.ToString()).Subtract(DateTime.Parse(reg.RegistrationStartTime.ToString()));

                    var awaitingreview = App.Database.SystemCodeDetailGetByCode("HRS", "AR");
                    var incorrectrejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCH");
                    var incompleterejected = await App.Database.SystemCodeDetailGetByCodeAsync("HRS", "INCP");

                    reg.RegistrationEndTime = DateTime.UtcNow;

                    SystemCodeDetail householdStatus = null;

                    if (reg.StatusId.HasValue) 
                    {
                        householdStatus = App.Database.SystemCodeDetailGetById((int)reg.StatusId);
                    }

                    reg.StatusId = awaitingreview.Id;

                    reg.SurveyConsentedId = consented.Id;

                    reg.RegistrationTimeSpan = duration;

                    await App.Database.UpdateAsync(reg);


                    await App.Current.MainPage.DisplayAlert(title: AppResources.Success, message: AppResources.HouseholdMarkedComplete,AppResources.OK);

                    if (reg.TypeId == IsRegistration && householdStatus != null && householdStatus.Id == incorrectrejected.Id)
                    {
                        await Shell.Current.GoToAsync($"../../{nameof(RejectedIncorrectHouseholdsListPage)}", true);
                        return;
                    }
                    if (reg.TypeId == IsRegistration && householdStatus != null && householdStatus.Id == incompleterejected.Id)
                    {
                        await Shell.Current.GoToAsync($"../../{nameof(RejectedIncompleteHouseholdsListPage)}", true);
                        return;
                    }
                    if (!IsVerificationVisit && reg.TypeId == IsRegistration)
                    {
                        await Shell.Current.GoToAsync($"../../{nameof(HouseholdRegistrationsCompletedPage)}",true);
                        return;
                    }
                    if (!IsVerificationVisit && reg.TypeId == IsRegistrationUpdates)
                    {
                        await Shell.Current.GoToAsync($"///{nameof(HouseholdUpdatesListPage)}", true);
                        return;
                    }
                   
                }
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
    }
}
