using USR.Mobile.Database;

namespace USR.Mobile.Controls;

public partial class IDPCampNames : HorizontalStackLayout
{
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name),
        typeof(SystemCodeDetail),
        typeof(IDPCampNames),
        default,
        BindingMode.TwoWay,
        propertyChanged: (bindable, value, newValue) => (bindable as IDPCampNames)?.UpdateName(newValue as SystemCodeDetail));

    public SystemCodeDetail Name
    {
        get => (SystemCodeDetail)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    public IDPCampNames()
    {
        InitializeComponent();
    }

    private void UpdateName(SystemCodeDetail model)
    {
        NameLabel.Text = model?.Description;
    }
}