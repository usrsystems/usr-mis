using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mopups.Services;
using MvvmHelpers;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Popups;
using USR.Mobile.Translations;

namespace USR.Mobile.ViewModels
{
    public partial class HouseholdMemberRosterViewModel :LocalBaseViewModel
    {

        public ObservableRangeCollection<SystemCodeDetail> Relationships = new();

        public ObservableRangeCollection<SystemCodeDetail> BooleanAnswers = new();

        public HouseholdMemberRosterViewModel()
        {

            var relationship = App.Database.SystemCodeDetailsGetByCode("Relationship").ToList();
            foreach (var item in relationship)
            {
                item.Description = Translate(item.Code);
                LoadedRelationship.Add((SystemCodeDetail)item);
            }

            var boooleanAnswers = App.Database.SystemCodeDetailsGetByCode("BA");
            foreach (var item in boooleanAnswers)
            {
                item.Description = Translate(item.Code);
                LoadedBooleanOptions.Add((SystemCodeDetail)item);
            }


            //Member Names
            FirstNameSelectedCommand = new RelayCommand<MasterName>(ExecuteFirstNameSelectedCommand);

            MiddleNameSelectedCommand = new RelayCommand<MasterName>(ExecuteMiddleNameSelectedCommand);

            LastNameSelectedCommand = new RelayCommand<MasterName>(ExecuteLastNameSelectedCommand);

            FourthNameSelectedCommand = new RelayCommand<MasterName>(ExecuteFourthNameSelectedCommand);
        }

      

        public ObservableRangeCollection<SystemCodeDetail> LoadedBooleanOptions
        {
            get => BooleanAnswers;
            set => SetProperty(ref BooleanAnswers, value);
        }

        private SystemCodeDetail _selectedRelationShip;

        public SystemCodeDetail SelectedRelationship
        {
            get => _selectedRelationShip;
            set
            {
                if (this._selectedRelationShip == value) return;
                this._selectedRelationShip = value;
                if (_selectedRelationShip != null && _selectedRelationShip.Code.Trim() == "Other")
                {
                    HasOtherRelationship = true;
                }
                else
                {
                    HasOtherRelationship = false;
                }
                if (_selectedRelationShip != null && _selectedRelationShip.Code == "Self")
                {
                    IsHouseholdHead = true;
                    CanBeAlternateHouseholdHead = false;
                }
                else
                {
                    IsHouseholdHead = false;
                }
                this.OnPropertyChanged();
            }

        }

        private bool canBeAlternateHouseholdHead;

        public bool CanBeAlternateHouseholdHead
        {
            get => canBeAlternateHouseholdHead;
            set { SetProperty(ref canBeAlternateHouseholdHead, value); }
        }

        private bool isHouseholdHead = false;
        public bool IsHouseholdHead
        {
            get => isHouseholdHead;
            set { SetProperty(ref isHouseholdHead, value); }
        }


        private bool hasOtherRelationship;
        public bool HasOtherRelationship
        {
            get { return hasOtherRelationship; }
            set { SetProperty(ref hasOtherRelationship, value); }
        }

        public ObservableRangeCollection<SystemCodeDetail> LoadedRelationship
        {
            get => Relationships;
            set => SetProperty(ref Relationships, value);
        }


        [ObservableProperty] private string age;
        [ObservableProperty] private string relation;
        [ObservableProperty] public int householdId;

        private MasterName _selectedMasterFirstNamePopup;
        public MasterName SelectedMasterFirstNamePopup
        {
            get => _selectedMasterFirstNamePopup;
            set => SetProperty(ref _selectedMasterFirstNamePopup, value);
        }

        public ICommand FirstNameSelectedCommand { get; }

        private void ExecuteFirstNameSelectedCommand(MasterName selectedName)
        {
            if (selectedName != null)
                SelectedMasterFirstNamePopup = selectedName;
        }
        [RelayCommand]
        private async Task FirstNameShowPopup()
        {
            try
            {
              
                var popup = new ChooseFirstNamePopup(SelectedMasterFirstNamePopup)
                {
                    FirstNameSelectedCommand = FirstNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterFirstNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: "Error", message: $"Error closing popup: {ex.Message}",
                AppResources.OK);
            }
        }


        //Middle Name
        public ICommand MiddleNameSelectedCommand { get; }

        [RelayCommand]
        private async Task MiddleNameShowPopup()
        {
            try
            {
               

                var popup = new ChooseMiddleNamePopup(SelectedMasterMiddleNamePopup)
                {
                    MiddleNameSelectedCommand = MiddleNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterMiddleNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: "Error",message: $"Error closing popup: {ex.Message}",
                AppResources.OK);
            }
        }

        private void ExecuteMiddleNameSelectedCommand(MasterName middlename)
        {
            SelectedMasterMiddleNamePopup = middlename;
        }

        private MasterName _selectedMasterMiddleNamePopup;
        public MasterName SelectedMasterMiddleNamePopup
        {
            get => _selectedMasterMiddleNamePopup;
            set => SetProperty(ref _selectedMasterMiddleNamePopup, value);
        }


        //Last Name
        public ICommand LastNameSelectedCommand { get; }

        [RelayCommand]
        private async Task LastNameShowPopup()
        {
            try
            {
                var popup = new ChooseLastNamePopup(SelectedMasterLastNamePopup)
                {
                    LastNameSelectedCommand = LastNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterLastNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(title: "Error",  message: $"Error closing popup: {ex.Message}",AppResources.OK);
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteLastNameSelectedCommand(MasterName lastname)
        {
            SelectedMasterLastNamePopup = lastname;
        }

        private MasterName _selectedMasterLastNamePopup;
        public MasterName SelectedMasterLastNamePopup
        {
            get => _selectedMasterLastNamePopup;
            set => SetProperty(ref _selectedMasterLastNamePopup, value);
        }


        // Fourth Name
        public ICommand FourthNameSelectedCommand { get; }

        [RelayCommand]
        private async Task FourthNameShowPopup()
        {
            try
            {
                var popup = new ChooseFourthNamePopup(SelectedMasterFourthNamePopup)
                {
                    FourthNameSelectedCommand = FourthNameSelectedCommand
                };
                // Show the popup and await the result
                var result = await Application.Current.MainPage.ShowPopupAsync(popup);

                // If the user selected a name, update the ViewModel
                if (result is MasterName chosenName)
                {
                    SelectedMasterFourthNamePopup = chosenName;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error closing popup: {ex.Message}");
            }
        }

        private void ExecuteFourthNameSelectedCommand(MasterName fourthname)
        {
            SelectedMasterFourthNamePopup = fourthname;
        }

        private MasterName _selectedMasterFourthNamePopup;
        public MasterName SelectedMasterFourthNamePopup
        {
            get => _selectedMasterFourthNamePopup;
            set => SetProperty(ref _selectedMasterFourthNamePopup, value);
        }
    }
}
