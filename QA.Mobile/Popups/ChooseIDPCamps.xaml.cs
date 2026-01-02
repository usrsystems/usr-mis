using CommunityToolkit.Maui.Views;
using MvvmHelpers;
using QA.Mobile.Controls;
using QA.Mobile.Database;
using System.Windows.Input;

namespace QA.Mobile.Popups;

public partial class ChooseIDPCamps : Popup
{
    public ObservableRangeCollection<SystemCodeDetail> VisibleMasterName { get; set; } = new();
    private ObservableRangeCollection<SystemCodeDetail> _suggestednames { get; set; } = new();

    private CancellationTokenSource _cts;
    private CancellationTokenSource _typingCts;

    private SystemCodeDetail _selectedIDPCamp;

    public ChooseIDPCamps(SystemCodeDetail selectedName = null)
    {
        InitializeComponent();
        SelectedIDPCamp = selectedName;
        BindingContext = this;

        CurrentNameControl.SetBinding(NamesControl.NameProperty, new Binding(nameof(SelectedIDPCamp), source: this));


    }
    public async Task InitializeAsync()
    {
        try
        {
            IsBusy = true;
            var allNames = await App.Database.SystemCodeDetailsGetByCodeAsync("IDPCamps");
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _suggestednames.ReplaceRange(allNames);
                VisibleMasterName.ReplaceRange(allNames);
            });
        }
        finally
        {
            IsBusy = false;
        }
    }

    public ICommand IDPCampNameSelectedCommand { get; set; }

    public SystemCodeDetail SelectedIDPCamp
    {
        get => _selectedIDPCamp;
        set
        {
            _selectedIDPCamp = value;
            OnPropertyChanged(nameof(SelectedIDPCamp));
        }
    }

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(nameof(IsBusy)); }
    }

    private string _searchText;
    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(nameof(SearchText)); FilterNames(); }
    }

    private bool _isAddButtonVisible;
    public bool IsAddButtonVisible
    {
        get => _isAddButtonVisible;
        set { _isAddButtonVisible = value; OnPropertyChanged(nameof(IsAddButtonVisible)); }
    }

    public ICommand CloseCommand => new Command(() => Close(null));
    public ICommand ConfirmCommand => new Command(() => Close(SelectedIDPCamp));

    private async Task LoadNamesAsync()
    {
        try
        {
            IsBusy = true;
            var allNames = await App.Database.SystemCodeDetailsGetByCodeAsync("IDPCamps");
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _suggestednames.ReplaceRange(allNames);
                VisibleMasterName.ReplaceRange(allNames);
            });
        }
        finally
        {
            IsBusy = false;
        }
    }
    public bool IsIDPListEmpty => VisibleMasterName == null || !VisibleMasterName.Any();

    private async void FilterNames()
    {
        // Cancel previous typing task if user keeps typing
        _typingCts?.Cancel();
        _typingCts = new CancellationTokenSource();
        var ct = _typingCts.Token;

        if (string.IsNullOrWhiteSpace(SearchText) || SearchText.Length < 3)
        {
            IsAddButtonVisible = false;
            return;
        }

        try
        {
            // Wait for user to pause typing (300ms debounce)
            await Task.Delay(300, ct);
            if (ct.IsCancellationRequested) return;

            IsBusy = true;

            var results = await App.Database.GetIDPCampsNamesMatchingAsync<SystemCodeDetail>("SystemCodeDetail", "IDPCamps", SearchText); ;

            var exactMatches = results.Where(n => string.Equals(n.Description, SearchText, StringComparison.InvariantCultureIgnoreCase)).ToList();

            if (exactMatches.Any())
                results = exactMatches;

            // Update UI on main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                VisibleMasterName.ReplaceRange(results);
                IsAddButtonVisible = true;
            });


        }
        catch (TaskCanceledException)
        {
            // Typing continued; ignore
        }
        finally
        {
            IsBusy = false;
        }
    }



    private void CommonNamesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is SystemCodeDetail selected)
        {
            SelectedIDPCamp = selected;
            Close(SelectedIDPCamp);
        }
    }

    private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(500, token);
                if (!token.IsCancellationRequested)
                {
                    await MainThread.InvokeOnMainThreadAsync(() => SearchText = e.NewTextValue?.Trim());
                }
            }
            catch (TaskCanceledException) { }
        }, token);
    }

}