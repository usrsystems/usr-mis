using MvvmHelpers;
using USR.Mobile.Database;
using USR.Mobile.Translations;
using USR.Mobile.Views;

namespace USR.Mobile.ViewModels;

public partial class FingerPrintHouseholdsViewModel : LocalBaseViewModel
{

    private ObservableRangeCollection<Registration> _ongoingRegistrations = new ObservableRangeCollection<Registration>();

    public ObservableRangeCollection<Registration> OngoingHouseholdRegistrations
    {
        get { return _ongoingRegistrations; }
        set { SetProperty(ref _ongoingRegistrations, value); }
    }

    public FingerPrintHouseholdsViewModel()
    {

        LoadOngoingHouseholds();
    }
    public void LoadOngoingHouseholds()
    {
        var items = App.Database.GetTableRows<Registration>("Registration").ToList();
        var relationship = App.Database.SystemCodeDetailGetByCode("Relationship", "Self");

        items = items.Where(x => x.TypeId == 1).ToList();
        foreach (var item in items)
        {
            var hhitem = (Registration)item;
            var householdhead = App.Database.GetTableRows<RegistrationMember>("RegistrationMember", "HouseholdId", item.Id.ToString()).Where(c => c.RelationshipId == relationship.Id).FirstOrDefault();
            if (householdhead != null)
            {
                item.HouseholdHead = householdhead;
            }
            hhitem.Community = App.Database.GetTableRows<Community>("Community", "Id", item.CommunityId.ToString()).FirstOrDefault();

        }

        OngoingHouseholdRegistrations.ReplaceRange(items);

    }

    private Registration selectedRegistration;

    public Registration SelectedRegistration
    {
        get { return selectedRegistration; }
        set
        {
            selectedRegistration = value;
            OnPropertyChanged();
            if (selectedRegistration == null)
                return;

            OnSelectedReg(value);

            SelectedRegistration = null;
        }
    }
    private async void OnSelectedReg(Registration item)
    {
        try
        {
            if (item == null)
                return;
            var url = $"{nameof(FingerPrintHouseholdMembersPage)}?{nameof(FingerPrintHouseholdMembersPage.RegistrationId)}={item.Id}";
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