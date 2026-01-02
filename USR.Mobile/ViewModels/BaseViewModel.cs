using CommunityToolkit.Mvvm.ComponentModel;

namespace USR.Mobile.ViewModels
{

    [ObservableObject]
    public partial class BaseViewModel
    {

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool _isBusy = false;

        private bool IsNotBusy => !IsBusy;

        [ObservableProperty]
        private bool _canNavigateBack;


        public Action BackPressedAction;

        [ObservableProperty]

        private string _title = string.Empty;
    }
}