
namespace FinalProjectYE.ViewModels;

public class HomeViewModel : BaseViewModel
{
    public string WelcomeMessage { get; set; }

    public string Description { get; set; }

    public string TasksSummary { get; set; }

    public string UpcomingTask { get; set; }

    public HomeViewModel()
    {
        WelcomeMessage = "Welcome Label";
        Description = "Organize your time, one task at a time";

        TasksSummary = "You have X tasks planned for today";

        UpcomingTask = "Complete your daily assignments";
    }
}
