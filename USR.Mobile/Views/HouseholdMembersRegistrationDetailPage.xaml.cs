
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;


[QueryProperty(nameof(RegistrationId), nameof(RegistrationId))]
[QueryProperty(nameof(MemberId), nameof(MemberId))]
public partial class HouseholdMembersRegistrationDetailPage : ContentPage
{
    private HouseholdMemberRegistrationViewModel vm;
    public HouseholdMembersRegistrationDetailPage()
    {
        InitializeComponent();

        if (string.IsNullOrEmpty(memberId))
        {
            BindingContext = vm = new HouseholdMemberRegistrationViewModel(int.Parse(Uri.UnescapeDataString(RegistrationId)), Uri.UnescapeDataString(MemberId));
        }
    }
    private string registrationId { get; set; }

    public string RegistrationId
    {
        get => registrationId;
        set
        {
            registrationId = value;
            NavigateViewModel();
        }
    }

    private async void NavigateViewModel()
    {
        try
        {
            await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)), Uri.UnescapeDataString(MemberId));
        }
        catch (Exception e)
        {
            await App.Current.MainPage.DisplayAlert(
                title: "Please Try Again!!!!",
                message: e.Message,
                "OK"
            );
        }
    }
  
    private string memberId { get; set; }

    public string MemberId
    {
        get => memberId;
        set
        {
            memberId = value;

            NavigateViewModel();
        }
    }



    public static bool hasSpecialChar(string input)
    {
        string specialChar = @"\|!#$%&/()=?»«@£§€{}.-;'<>_,";
        foreach (var item in specialChar)
        {
            if (input.Contains(item)) return true;
        }

        return false;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is HouseholdMemberRegistrationViewModel bindingContext)
        {
            bindingContext.OnAppearing();
            await vm.InitializeAsync(int.Parse(Uri.UnescapeDataString(RegistrationId)), Uri.UnescapeDataString(MemberId));
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

    }
}
