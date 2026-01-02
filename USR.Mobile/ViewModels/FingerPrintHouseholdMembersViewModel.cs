using CommunityToolkit.Mvvm.ComponentModel;
using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels;

//[QueryProperty(nameof(Id), nameof(Id))]
public partial class FingerPrintHouseholdMembersViewModel : LocalBaseViewModel
{
    private ObservableRangeCollection<RegistrationMember> _householdMembers = new ObservableRangeCollection<RegistrationMember>();

    [ObservableProperty]
    private string id;
    public ObservableRangeCollection<RegistrationMember> HouseholdMembers
    {
        get { return _householdMembers; }
        set { SetProperty(ref _householdMembers, value); }
    }

    public FingerPrintHouseholdMembersViewModel(int id = 0)
    {
        LoaHousehold(id);

        LoaHouseholdMembers(id);
    }

    public void LoaHousehold(int id)
    {
        var data = App.Database.GetTableRow("Registration", "Id", id.ToString());
        Household = (Registration)data;

    }

    public void LoaHouseholdMembers(int registrationId)
    {
        var items = App.Database.GetTableRows<RegistrationMember>("RegistrationMember").Where(x => x.HouseholdId == registrationId && x.AgeInYears >=12).ToList();
        HouseholdMembers.Clear();
        HouseholdMembers.AddRange(items);
    }


    private Registration household { get; set; }
    public Registration Household
    {
        get => household;
        set
        {
            household = value;
            this.OnPropertyChanged();
        }
    }


    [ObservableProperty]
    private bool canAddMember;




    private RegistrationMember selectedMember;

    public RegistrationMember SelectedMember
    {
        get { return selectedMember; }
        set
        {
            selectedMember = value;
            OnPropertyChanged();
            if (selectedMember == null)
                return;

            OnSelectedReg(value);


        }
    }
    private async void OnSelectedReg(RegistrationMember item)
    {
        try
        {
            if (item == null)
                return;
            var url = $"{nameof(FingerPrintHouseholdMemberCapturePage)}?{nameof(FingerPrintHouseholdMemberCapturePage.MemberId)}={item.MemberUniqueId}";
            await Shell.Current.GoToAsync(url);
        }
        catch (Exception e)
        {
            await App.Current.MainPage.DisplayAlert(
                title: AppResources.PleaseTryAgain,
                message: e.Message,
                AppResources.OK
            );
        }
    }


}