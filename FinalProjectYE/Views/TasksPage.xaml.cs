
using FinalProjectYE.ViewModels;

namespace FinalProjectYE.Views;

public partial class TasksPage : ContentPage
{
    public TasksPage()
    {
        InitializeComponent();

        BindingContext = new TasksViewModel();
    }
}
