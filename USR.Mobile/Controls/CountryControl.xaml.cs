using USR.Mobile.Database;
using USR.Mobile.Models;

namespace USR.Mobile.Controls;

public partial class CountryControl : HorizontalStackLayout
{
        public static readonly BindableProperty NameProperty = BindableProperty.Create(
            nameof(Name),
            typeof(MasterName),
            typeof(CountryControl),
            default,
            BindingMode.TwoWay,
            propertyChanged: (bindable, value, newValue) => (bindable as CountryControl)?.UpdateName(newValue as MasterName));

    public MasterName Name
    {
        get => (MasterName)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public CountryControl()
    {
        InitializeComponent();
    }

    private void UpdateName(MasterName model)
    {
        CountryNameLabel.Text = model?.Name;
    }
}