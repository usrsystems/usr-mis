using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using USR.Mobile.Database;
using USR.Mobile.Interface;
using USR.Mobile.Models;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels
{


    public partial class EnumeratorSearchViewModel : LocalBaseViewModel
    {
        [ObservableProperty]
        private string? _enumeratorNumber;


        [ObservableProperty]
        public Enumerator? selectedEnumerator;


        private bool hasEnumerator = false;

        public bool HasEnumerator
        {
            get { return hasEnumerator; }
            set { SetProperty(ref hasEnumerator, value); }
        }



        private readonly IApi _api;
        public EnumeratorSearchViewModel(IApi api)
        {
            _api = api;

            
        }

        [RelayCommand]
        public async Task SearchEnumeratorAsync()
        {
            if (!string.IsNullOrEmpty(EnumeratorNumber))
            {
                EnumeratorNumber = EnumeratorNumber.ToUpper().Trim();
            }

            HasEnumerator = false;

            var model = new EnumeratorSearchVm()
            {
                Id = EnumeratorNumber,
                ReturnFps = false
            };

            if (Connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await App.Current.MainPage.DisplayAlert(
                    title: AppResources.SyncFailed,
                    message: AppResources.OfflineText,
                    AppResources.OK);
                return;
            }

            try
            {
                if (IsBusy)
                    return;

                IsBusy = true;
                var result = await _api.SearchEnumerator(model, Settings.AccessToken);

                if (result.Enumerator != null)
                {
                    HasEnumerator = true;
                    SelectedEnumerator = result.Enumerator;
                    IsBusy = false;
                }
                else
                {
                    IsBusy = false;
                    await App.Current.MainPage.DisplayAlert(title: AppResources.ErrorOccured, message: "Enumerator not found", AppResources.OK);
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.ErrorOccured, message: ex.Message, AppResources.OK);
            }

            return;
        }


        [RelayCommand]
        public async Task LoadEnumeratorAsync()
        {
            try
            {
               // var url = $"{nameof(EnumeratorFingerPrintCapturePage)}?{nameof(EnumeratorFingerPrintCapturePage.EnumeratorId)}={SelectedEnumerator?.UserName}";
                //await Shell.Current.GoToAsync(url);
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: AppResources.ErrorOccured, message: ex.Message, AppResources.OK);
            }


        }
    }
}
