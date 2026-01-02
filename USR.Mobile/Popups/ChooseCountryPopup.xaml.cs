using Mopups.Interfaces;
using Mopups.Pages;
using Mopups.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using USR.Mobile.Controls;
using USR.Mobile.Models;
using USR.Mobile.Utils;
using PhoneNumbers;
using USR.Mobile.Database;
using USR.Mobile.Helpers;
using MvvmHelpers;

namespace USR.Mobile.Popups;

public partial class ChooseCountryPopup : PopupPage
{
    private static ObservableRangeCollection<MasterName> _suggestednames;

    private MasterName _selectedName;


    public ChooseCountryPopup(MasterName selectedname)
    {
        InitializeComponent();

        if (_suggestednames == null || !_suggestednames.Any())
        {
             LoadAllMasterNames();
        }

        VisibleMasterName = new ObservableRangeCollection<MasterName>(_suggestednames);

        SelectedName = _selectedName;
        CommonCountriesList.SetBinding(ListView.ItemsSourceProperty, new Binding(nameof(VisibleMasterName), source: this));
        CurrentCountryControl.SetBinding(CountryControl.NameProperty, new Binding(nameof(SelectedName), source: this));
    }


    public ICommand CountrySelectedCommand { get; set; }

    public ObservableCollection<MasterName> VisibleMasterName { get; }

    public MasterName SelectedName
    {
        get => _selectedName;
        set
        {
            _selectedName = value;
            OnPropertyChanged(nameof(SelectedName));
        }
    }

    private void CloseBtn_Clicked(object sender, EventArgs e)
    {
        MopupService.Instance.PopAsync();
    }

    private void ConfirmBtn_Clicked(object sender, EventArgs e)
    {
        CountrySelectedCommand?.Execute(SelectedName);
        MopupService.Instance.PopAsync();
    }

    private async void LoadAllMasterNames()
    {
        var allmasternames = await App.Database.GetAllMasterNames();
        _suggestednames = new ObservableRangeCollection<MasterName>();
        _suggestednames.AddRange(allmasternames);
    }

    private void SearchBar_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        VisibleMasterName.Clear();

        var searchText = SearchBar.Text?.Trim();
        if (string.IsNullOrWhiteSpace(searchText))
        {
            foreach (var name in _suggestednames)
            {
                VisibleMasterName.Add(name);
            }
            AddButton.IsVisible = false;
            return;
        }

        // Filter names based on the search text
        var filteredMasterNames = _suggestednames
            .Where(name => name.Name.Contains(searchText, StringComparison.InvariantCultureIgnoreCase))
            .ToList();

        if (filteredMasterNames.Any())
        {
            // Populate the VisibleCountries with the filtered results
            foreach (var name in filteredMasterNames)
            {
                VisibleMasterName.Add(name);
            }
            AddButton.IsVisible = false; // Hide the Add button
        }
        else
        {
            // No matches found, show the Add button
            AddButton.IsVisible = true;
        }
    }
    private async void AddButton_Clicked(object sender, EventArgs e)
    {
        var newsuggestedName = SearchBar.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(newsuggestedName))
        {
            var newname = new MasterName
            {
                Name = newsuggestedName,
                IsActive = true
            };

             await App.Database.CreateAsync(newname);

            var proposedname = new ProposedMasterName
            {
                Name = newsuggestedName,
                CreatedOn = DateTime.Now,
                CreatedById = Settings.Current.EnumeratorId
            };
             await  App.Database.CreateAsync(proposedname);

            // Hide the Add button and clear the search bar
            AddButton.IsVisible = false;

            SearchBar.Text = string.Empty;

            //Reload the names
            LoadAllMasterNames();

            SelectedName = newname as MasterName;
        }
    }



    private void CommonCountriesList_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        SelectedName = e.SelectedItem as MasterName;
    }
}