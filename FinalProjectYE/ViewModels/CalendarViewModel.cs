
namespace FinalProjectYE.ViewModels;

public class CalendarViewModel : BaseViewModel
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string SelectedPeriod { get; set; }

    public CalendarViewModel()
    {
        Title = "Your Calendar";

        Description =
            "View and organize your tasks by date";

        SelectedPeriod = "Weekly Overview";
    }
}
