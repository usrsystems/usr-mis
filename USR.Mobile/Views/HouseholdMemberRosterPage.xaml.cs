using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Mopups.Animations;
using Mopups.Enums;
using Mopups.Services;
using System.Windows.Input;
using USR.Mobile.Database;
using USR.Mobile.Popups;
using USR.Mobile.Services;
using USR.Mobile.Translations;
using USR.Mobile.ViewModels;

namespace USR.Mobile.Views;

public partial class HouseholdMemberRosterPage : Popup
{
    public HouseholdMemberRosterViewModel vm;

    private TaskCompletionSource<HouseholdMemberRosterViewModel?> _tcs;

    public HouseholdMemberRosterPage()
    {
        InitializeComponent();
        BindingContext = vm = new HouseholdMemberRosterViewModel();
    }
    public Task<HouseholdMemberRosterViewModel?> ShowPopupAsync(Page parentPage)
    {
        _tcs = new TaskCompletionSource<HouseholdMemberRosterViewModel?>();

        // CommunityToolkit method to show the popup
        parentPage.ShowPopup(this);

        return _tcs.Task;
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is HouseholdMemberRosterViewModel vm)
            _tcs?.TrySetResult(vm);
        else
            _tcs?.TrySetResult(null);

        Close(BindingContext);

        WeakReferenceMessenger.Default.Send(new ScrollToNodeMessage((0, 0)));
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        _tcs?.TrySetResult(null);
        Close(null);
        WeakReferenceMessenger.Default.Send(new ScrollToNodeMessage((0, 0)));
    }
}