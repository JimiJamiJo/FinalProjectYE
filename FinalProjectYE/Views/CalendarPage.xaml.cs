
using FinalProjectYE.ViewModels;

namespace FinalProjectYE.Views;

public partial class CalendarPage : ContentPage
{
    public CalendarPage()
    {
        InitializeComponent();

        BindingContext = new CalendarViewModel();
    }
}
