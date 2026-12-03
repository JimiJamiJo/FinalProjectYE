
using FinalProjectYE.ViewModels;

namespace FinalProjectYE.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();

        BindingContext = new HomeViewModel();
    }
}
