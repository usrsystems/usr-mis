
using MvvmHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Views;
using USR.Mobile.Views.Supervisor;
using USR.Mobile.Translations;

namespace USR.Mobile.ViewModels
{
    public class VerificationVisitsApprovalsViewModel : LocalBaseViewModel
	{

		public ObservableRangeCollection<SystemCodeDetail> YesNo = new ObservableRangeCollection<SystemCodeDetail>();
		public ObservableRangeCollection<SystemCodeDetail> ApprovalOptions = new ObservableRangeCollection<SystemCodeDetail>();

		public VerificationVisitsApprovalsViewModel(int registrationId, bool approvaltype)
		{

			

			if (approvaltype)
			{
				IsApprove = true;
				IsReject = false;
				var aprovalOptions = App.Database.SystemCodeDetailGetByCode("HRS", "A");
				LoadedApprovalOptions.Add(aprovalOptions);
			}
			else
			{
				IsApprove = false;
				IsReject = true;
				var approvalOptions = App.Database.SystemCodeDetailGetByCode("HRS", "R");
				LoadedApprovalOptions.Add(approvalOptions);
			}

			var data = App.Database.GetTableRow<Registration>("Registration", "Id", registrationId.ToString());
			Registration = (Registration)data;

			var visits = App.Database.GetTableRow<VerificationVisitHousehold>("VerificationVisitHousehold", "VerifiedHouseholdId", registrationId.ToString());
			VerificationVisitHousehold = (VerificationVisitHousehold)visits;

			var booleanOptions = App.Database.SystemCodeDetailsGetByCode("BA");
			LoadedYesNoOptions.AddRange(booleanOptions);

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
		public ObservableRangeCollection<SystemCodeDetail> LoadedYesNoOptions
		{
			get => YesNo;
			set => SetProperty(ref YesNo, value);
		}
		public ObservableRangeCollection<SystemCodeDetail> LoadedApprovalOptions
		{
			get => ApprovalOptions;
			set => SetProperty(ref ApprovalOptions, value);
		}
		private ICommand _approveHouseholdCommand;

		public ICommand ApproveHouseholdCommand => _approveHouseholdCommand ?? (_approveHouseholdCommand = new Command(async () => await ExecuteApproveHousehold()));

		private async Task ExecuteApproveHousehold()
		{
			try
			{
				var errorMessage = string.Empty;

				if (SelectedConfirm == null)
				{
					errorMessage += AppResources.SupervisorConfirmed;
				}

				if (SelectedConfirm != null && SelectedConfirm.Description != "Approved")
				{
					errorMessage += AppResources.MustApproveRecords;
				}

				if (errorMessage != "")
				{
					await App.Current.MainPage.DisplayAlert(
						title: AppResources.ErrorOccured,
						message: errorMessage,
						AppResources.OK
					);
					return;
				}

				var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, "The Household will be Marked as Complete and Ready for Sync.", "Proceed", "Cancel");

				if (confirm)
				{
					var reg = this.Registration;
					var verifications = this.VerificationVisitHousehold;
					var approved = App.Database.SystemCodeDetailGetByCode("HRS", "A");
					if (verifications != null)
					{
						verifications.StatusId = approved.Id;
						await App.Database.UpdateAsync(verifications);


						reg.StatusId = approved.Id;
						await App.Database.UpdateAsync(reg);
					}
					await App.Current.MainPage.DisplayAlert(
						title: AppResources.Success,
						message: AppResources.VerificationVisitsComplete,
						AppResources.OK);
					await Shell.Current.GoToAsync($"//{nameof(SupervisorVerificationsVisitsListPage)}");
				}
				return;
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
		private ICommand _rejectHouseholdCommand;

		public ICommand RejectHouseholdCommand => _rejectHouseholdCommand ?? (_rejectHouseholdCommand = new Command(async () => await ExecuteRejectHousehold()));

		private async Task ExecuteRejectHousehold()
		{
			try
			{
				var errorMessage = "";

				if (SelectedConfirm == null)
				{
					errorMessage += AppResources.SupervisorConfirmed;
				}

				if (SelectedConfirm != null && SelectedConfirm.Description != "Rejected")
				{
					errorMessage += AppResources.MustRejectRecords;
				}

				if (errorMessage != "")
				{
					await App.Current.MainPage.DisplayAlert(
						title: AppResources.ErrorOccured,
					    message: errorMessage,
						AppResources.OK
					);
					return;
				}

				var confirm = await App.Current.MainPage.DisplayAlert(AppResources.PleaseConfirm, AppResources.VerifcationVisitsWillBeRejected, AppResources.Proceed, AppResources.Cancel);

				if (confirm)
				{
					var reg = this.Registration;
					var verifications = this.VerificationVisitHousehold;

					var rejected = App.Database.SystemCodeDetailGetByCode("HRS", "R");
					if (verifications != null)
					{
						verifications.StatusId = rejected.Id;
						await App.Database.UpdateAsync(verifications);
					}

					await App.Current.MainPage.DisplayAlert(
						title: AppResources.Success,
						message: AppResources.VerifcationVisitsRejected,
						AppResources.OK
					);
					await Shell.Current.GoToAsync($"//{nameof(SupervisorVerificationsVisitsListPage)}");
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

