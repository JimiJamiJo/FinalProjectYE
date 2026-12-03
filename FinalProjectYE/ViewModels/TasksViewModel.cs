using System.Collections.ObjectModel;

namespace FinalProjectYE.ViewModels;

public class TasksViewModel : BaseViewModel
{
    public ObservableCollection<string> Tasks { get; set; }

    public TasksViewModel()
    {
        Tasks = new ObservableCollection<string>
        {
            "Task1 - Date",
            "Task2 - Date",
            "Task3 - Date",
            "Task4 - Date"
        };

        // זה לבינתיים כדי שיהיה ויזואליות
    }
}
