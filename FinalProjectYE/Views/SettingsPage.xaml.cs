
using FinalProjectYE.ViewModels;

namespace FinalProjectYE.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        BindingContext = new SettingsViewModel();
    }
}
