using USR.Mobile.Database;
using USR.Mobile.Models;

namespace USR.Mobile.Controls;
public partial class NamesControl : HorizontalStackLayout
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name),
        typeof(MasterName),
        typeof(NamesControl),
        default,
        BindingMode.TwoWay,
        propertyChanged: (bindable, value, newValue) => (bindable as NamesControl)?.UpdateName(newValue as MasterName));

    public MasterName Name
    {
        get => (MasterName)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public NamesControl()
    {
        InitializeComponent();
    }

    private void UpdateName(MasterName model)
    {
       NameLabel.Text = model?.Name;
    }
}