using Acr.UserDialogs;
using CommunityToolkit.Maui.Views;
using Mopups.Pages;
using Mopups.Services;
using MvvmHelpers;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using USR.Mobile.Controls;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
namespace USR.Mobile.Popups;


public partial class ChooseRespondentFourthNamePopup : Popup
{

    public ObservableRangeCollection<MasterName> VisibleMasterName { get; set; } = new();
    private ObservableRangeCollection<MasterName> _suggestednames { get; set; } = new();

    private CancellationTokenSource _cts;
    private CancellationTokenSource _typingCts;

    private MasterName _selectedName;

    public ChooseRespondentFourthNamePopup(MasterName selectedName = null)
    {
        InitializeComponent();
        SelectedName = selectedName;
        BindingContext = this;

        CurrentNameControl.SetBinding(NamesControl.NameProperty, new Binding(nameof(SelectedName), source: this));

    }
    public async Task InitializeAsync()
    {
        try
        {
            IsBusy = true;
            var allNames = await App.Database.GetTableRowsAsync<MasterName>("MasterName");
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

    public ICommand RespondentFourthNameSelectedCommand { get; set; }

    public MasterName SelectedName
    {
        get => _selectedName;
        set
        {
            _selectedName = value;
            OnPropertyChanged(nameof(SelectedName));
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
    public ICommand ConfirmCommand => new Command(() => Close(SelectedName));
    public ICommand AddButtonCommand => new Command(async () => await AddButtonClickedAsync());

    private async Task LoadNamesAsync()
    {
        try
        {
            IsBusy = true;
            var allNames = await App.Database.GetTableRowsAsync<MasterName>("MasterName");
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

            var results = await App.Database.GetMasterNamesMatchingAsync<MasterName>("MasterName", SearchText);

            var exactMatches = results.Where(n => string.Equals(n.Name, SearchText, StringComparison.InvariantCultureIgnoreCase))
                .ToList();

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


    private async Task AddButtonClickedAsync()
    {
        var newName = SearchText?.Trim();
        if (string.IsNullOrWhiteSpace(newName))
        {
            await Shell.Current.DisplayAlert("Empty Names Error", "Name cannot be empty.", "OK");

            return;
        }

        if (HasSpecialChar(newName))
        {
            await Shell.Current.DisplayAlert("Names Spacing Error", "Name can have at most two spaces. You have more than two.", "OK");
            return;
        }

        var genders = await App.Database.SystemCodeDetailsGetByCodeAsync("MasterNamesSex");
        var both = genders.FirstOrDefault(x => x.Code == "BothGender");

        var nameEntity = new MasterName
        {
            Id = 0,
            Name = newName.ToUpper(),
            IsActive = true,
            GenderId = both?.Id ?? 0
        };

        await App.Database.CreateAsync(nameEntity);

        // Add to proposed names
        var proposedName = new ProposedMasterName
        {
            Id = 0,
            Name = newName.ToUpper(),
            CreatedOn = DateTime.Now,
            CreatedById = Settings.Current.EnumeratorId
        };
        await App.Database.CreateAsync(proposedName);

        SelectedName = nameEntity;
        SearchText = string.Empty;
        IsAddButtonVisible = false;

        await LoadNamesAsync();
        Close(SelectedName);
    }


    public static bool HasSpecialChar(string input) => Regex.IsMatch(input, @"[^a-zA-Z ]");

    private void CommonNamesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MasterName selected)
        {
            SelectedName = selected;
            Close(SelectedName);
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
