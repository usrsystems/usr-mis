
using Acr.UserDialogs;
using CommunityToolkit.Mvvm.Input;
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using QA.Mobile.Converters;
using QA.Mobile.Database;
using QA.Mobile.Helpers;
using QA.Mobile.Interface;
using QA.Mobile.Models;
using QA.Mobile.Services;
using QA.Mobile.Translations;
using QA.Mobile.Views;
using QA.Mobile.Views.Supervisor;

namespace QA.Mobile.ViewModels
{
	public partial class RegistrationApprovalsViewModel : LocalBaseViewModel
	{

		public ObservableRangeCollection<SystemCodeDetail> YesNo = new ObservableRangeCollection<SystemCodeDetail>();

        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> RejectionReasonsOptions = new();

        private readonly FingerPrintService _fingerPrintService;

        public RegistrationApprovalsViewModel(int registrationId, IFingerPrintService fingerPrintService)
		{
            _fingerPrintService = new FingerPrintService();

            var rejectionreasons = App.Database.SystemCodeDetailsGetByCode("RR");

			int index = 0;
			foreach (var item in rejectionreasons)
			{
				item.Description = $"({index + 1}) {item.Description}";
				index++;
               LoadedRejectionReasonsOptions.Add(new SelectableItemWrapper<SystemCodeDetail> { Item = item, IsSelected = false });
			}

            Registration = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());
			

			var booleanOptions = App.Database.SystemCodeDetailsGetByCode("BA");
            LoadedYesNoOptions.AddRange(booleanOptions);


            var visits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", registrationId.ToString());

			VerificationVisitHousehold = (VerificationVisitHousehold)visits;


		}
		public Registration Registration { get; set; }

		public bool IsApprove { get; set; }

		public bool IsReject { get; set; }

		public VerificationVisitHousehold VerificationVisitHousehold { get; set; }

		private SystemCodeDetail _selectedconfirm;

		public SystemCodeDetail SelectedConfirm
		{
			get => _selectedconfirm;
			set
			{
				if (this._selectedconfirm == value) return;
				this._selectedconfirm = value;
				this.OnPropertyChanged();
			}
		}



        private SystemCodeDetail _selectedRejectionReason;
        public SystemCodeDetail SelectedRejectionReason
        {
            get => _selectedRejectionReason;
            set
            {
                if (this._selectedRejectionReason == value) return;
                this._selectedRejectionReason = value;
                this.OnPropertyChanged();
            }
        }

        private bool _supervisorapproved;

		public bool SupervisorApproved
		{
			get => _supervisorapproved;
			set
			{
				if (_supervisorapproved == value) return;
				_supervisorapproved = value;
				this.OnPropertyChanged();
			}
		}

		private bool _supervisorrejected;

		public bool SupervisorRejected
		{
			get => _supervisorrejected;
			set
			{
				if (_supervisorrejected == value) return;
				_supervisorrejected = value;
				this.OnPropertyChanged();
			}
		}


		public ObservableRangeCollection<SystemCodeDetail> LoadedYesNoOptions
		{
			get => YesNo;
			set => SetProperty(ref YesNo, value);
		}


        private ObservableCollection<SystemCodeDetail> GetSelectedRejectionReasons()
        {
            var selected = LoadedRejectionReasonsOptions
                .Where(p => p.IsSelected)
                .Select(p => p.Item)
                .ToList();
            return new ObservableCollection<SystemCodeDetail>(selected);
        }


        public ObservableRangeCollection<SelectableItemWrapper<SystemCodeDetail>> LoadedRejectionReasonsOptions
		{
			get => RejectionReasonsOptions;
			set => SetProperty(ref RejectionReasonsOptions, value);
		}

		[RelayCommand]
		private async Task ApproveHousehold()
		{
			try
			{

				var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.MarkedReadyToSync, AppResources.Proceed, AppResources.Cancel);
				if (confirm)
				{
					UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
					IsBusy = true;
					var initResult = await _fingerPrintService.LaunchAsync();
					if (initResult.Success)
					{
						UserDialogs.Instance.HideLoading();
						UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
						var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
						UserDialogs.Instance.HideLoading();
						if (captureResult.Success == true)
						{
							UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

							if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
							{
								await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
								UserDialogs.Instance.HideLoading();
								IsBusy = false;
							}

							if (captureResult.Area < 60 || captureResult.Area is null)
							{
								await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
								UserDialogs.Instance.HideLoading();
								IsBusy = false;
							}

							if (captureResult.Quality < 60 || captureResult.Quality is null)
							{
								await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
								UserDialogs.Instance.HideLoading();
								IsBusy = false;
							}

							var reg = this.Registration;

							var verifications = this.VerificationVisitHousehold;

							var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());
							reg.SupervisedOn = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);
							reg.SupervisorId = enumerator.Id;

							var IsRegistration = 1;
							var IsVerificationVisit = 2;
							var IsRegistrationUpdates = 3;

							var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
							if (verifications != null && verifications.verified == true && reg.TypeId == IsVerificationVisit)
							{
								reg.StatusId = approved.Id;
								await App.Database.UpdateAsync(reg);

								verifications.StatusId = approved.Id;
								await App.Database.UpdateAsync(verifications);
								await App.Current.MainPage.DisplayAlert(
								title: AppResources.Success,
								message: "The Household Verification Visit has been Marked as Complete. This is Now Ready to Sync",
								AppResources.OK);
								await Shell.Current.GoToAsync($"../{nameof(SupervisorVerificationsVisitsListPage)}", true);

							}
							if (reg.TypeId == IsRegistration)
							{
								reg.StatusId = approved.Id;
								await App.Database.UpdateAsync(reg);

								await App.Current.MainPage.DisplayAlert(
								title: AppResources.Success,
								message: "The Household Registration has been Marked as Complete. This is Now Ready to Sync",
								AppResources.OK);
								await Shell.Current.GoToAsync($"../{nameof(SupervisorRegisteredHouseholdsPage)}", true);
							}
							if (reg.TypeId == IsRegistrationUpdates)
							{
								reg.StatusId = approved.Id;
								await App.Database.UpdateAsync(reg);

								await App.Current.MainPage.DisplayAlert(
								title: AppResources.Success,
								message: "The Household Registration has been Marked as Complete. This is Now Ready to Sync",
								AppResources.OK);
								await Shell.Current.GoToAsync($"../{nameof(SupervisorHouseholdRegistrationUpdatesListPage)}", true);
							}
                        }
                    }
                    else
                    {
                        await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                        UserDialogs.Instance.HideLoading();
                        await _fingerPrintService.ReleaseAsync();
                        IsBusy = false;
                     }
			     }
                return;
            }
			catch (Exception e)
			{
                UserDialogs.Instance.HideLoading();
                await _fingerPrintService.ReleaseAsync();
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

                var validaterejectionreasons = GetSelectedRejectionReasons();

                if (validaterejectionreasons == null || validaterejectionreasons.Count() < 1)
                {
                    await App.Current.MainPage.DisplayAlert(title: "Missing Rejection Reasons", message: "Please provide household rejection reason",
                     AppResources.OK);
                    return;
                }

                var enumerator = (Enumerator)App.Database.GetTableRow("Enumerator", "UserName", Settings.UserName.ToString());

                var reg = this.Registration;

                reg.SupervisedOn = DateFormatter.ToSQLiteDateTimeString(DateTime.Now);

                reg.SupervisorId = enumerator.Id;

                var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, "The Household will be Marked as Rejected. This will not be Sync untill Approved", AppResources.Proceed, AppResources.Cancel);
                if (confirm)
                {
                    //UserDialogs.Instance.ShowLoading("Please Wait, Fingerprint Initialization Loading.........", MaskType.Gradient);
                    IsBusy = true;
                    //var initResult = await _fingerPrintService.LaunchAsync();
                    //if (initResult.Success)
                    //{
                    //	UserDialogs.Instance.HideLoading();
                    //	UserDialogs.Instance.ShowLoading("Press Finger on the  Capture Area", MaskType.Gradient);
                    //	var captureResult = await Task.Run(() => _fingerPrintService.Capture($"{"User"}", 1, 3, 3, false));
                    //	UserDialogs.Instance.HideLoading();
                    //	if (captureResult.Success == true)
                    //	{
                    //		UserDialogs.Instance.ShowLoading($"Processing Captured User Fingerprint, Please Wait.........", MaskType.Gradient);

                    //		if (captureResult.NfiqScore > captureResult.NfiqThreshold || captureResult.NfiqScore < 1)
                    //		{
                    //			await UserDialogs.Instance.AlertAsync(title: "Invalid FingerPrint Image", message: $"The fingerprint does not meet the required standards. Please rescan the fingerprint for improved quality and compliance. The Image NFIQ quality  is : {captureResult.NfiqScore} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //			UserDialogs.Instance.HideLoading();
                    //			IsBusy = false;
                    //		}

                    //		if (captureResult.Area < 60 || captureResult.Area is null)
                    //		{
                    //			await UserDialogs.Instance.AlertAsync(title: "FingerPrint Area Error", message: $"The User Finger is placed wrongly, please place the finger correctly, the fingerprint coverage area is : {captureResult.Area} %", okText: "OK");
                    //			UserDialogs.Instance.HideLoading();
                    //			IsBusy = false;
                    //		}

                    //		if (captureResult.Quality < 60 || captureResult.Quality is null)
                    //		{
                    //			await UserDialogs.Instance.AlertAsync(title: "Image Quality Error", message: $"The fingerprint does not meet the necessary standards. Please rescan the fingerprint for improved quality. The Image Quality is: {captureResult.Quality} %", okText: "OK"); UserDialogs.Instance.HideLoading();
                    //			UserDialogs.Instance.HideLoading();
                    //			IsBusy = false;
                    //		}


                    //approval entries
                    foreach (var item in validaterejectionreasons)
                    {
                        var approvalentry = new HouseholdApprovalEntry
                        {
                            HouseholdId = reg.Id,
                            EnumeratorId = reg.EnumeratorId,
                            SupervisorId = Settings.Current.EnumeratorId,
                            Comments = reg.SupervisorComments,
                            ApprovalDate = DateTime.Now,
                            RejectionReasonId = item.Id
                        };
                        await App.Database.CreateAsync(approvalentry);
                    }

                    var verifications = this.VerificationVisitHousehold;

                    var IsRegistration = 1;

                    var IsRegistrationUpdates = 3;

                    var incorrect = validaterejectionreasons.Where(x => x.Code == "TDI").FirstOrDefault();

                    var incomplete = validaterejectionreasons.Where(x => x.Code == "TDC").FirstOrDefault();

                    var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "INCP");
                    if (incorrect != null)
                    {
                        rejected = App.Database.SystemCodeDetailGetByCode("HRS", "INCH");
                    }
                    else if (incomplete != null)
                    {
                        rejected = App.Database.SystemCodeDetailGetByCode("HRS", "INCP");
                    }
                    
                    if (reg.TypeId == IsRegistration)
                    {
                        UserDialogs.Instance.HideLoading();
                        reg.StatusId = rejected.Id;
                        await App.Database.UpdateAsync(reg);
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.Success,
                        message: "The Household Registration has been Marked as Rejected. This is not ready to be Synced untill this is Corrected by the Enumerator ",
                        AppResources.OK);
                        await Shell.Current.GoToAsync($"../{nameof(SupervisorRegisteredHouseholdsPage)}?{nameof(SupervisorRegisteredHouseholdsPage.EnumeratoId)}={reg.EnumeratorId}", true);

                    }

                    if (reg.TypeId == IsRegistrationUpdates)
                    {
                        UserDialogs.Instance.HideLoading();
                        reg.StatusId = rejected.Id;
                        await App.Database.UpdateAsync(reg);
                        await App.Current.MainPage.DisplayAlert(
                        title: AppResources.Success,
                        message: "The Household Registration has been Marked as Rejected.This is not Ready to Sync untill this is Corrected by the Enumerator",
                        AppResources.OK);
                        await Shell.Current.GoToAsync($"../{nameof(SupervisorHouseholdRegistrationUpdatesListPage)}", true);
                    }
                }
                else
                {
                    //await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                    //UserDialogs.Instance.HideLoading();
                    //await _fingerPrintService.ReleaseAsync();
                    IsBusy = false;
                    return;
                }
                //}
                //else
                //{
                //	await UserDialogs.Instance.AlertAsync(title: "Initialization Error", message: $"There was an error initializing Fingerprint reader\n {initResult.Message}", okText: "OK");
                //	UserDialogs.Instance.HideLoading();
                //	await _fingerPrintService.ReleaseAsync();
                //	IsBusy = false;
                //return;
                //}
                //}
            }
            catch (Exception e)
            {
                UserDialogs.Instance.HideLoading();
                await _fingerPrintService.ReleaseAsync();
                await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK);
                return;
            }
        }
    }
}

