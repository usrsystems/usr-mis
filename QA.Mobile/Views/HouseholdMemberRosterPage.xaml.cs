using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Mopups.Animations;
using Mopups.Enums;
using Mopups.Services;
using System.Windows.Input;
using QA.Mobile.Database;
using QA.Mobile.Popups;
using QA.Mobile.Services;
using QA.Mobile.Translations;
using QA.Mobile.ViewModels;

namespace QA.Mobile.Views;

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