
namespace FinalProjectYE.Models;

public class TaskStatistics
{
    public int TotalTasks { get; set; }

    public int CompletedTasks { get; set; }

    public int PendingTasks { get; set; }

    public double CompletionPercentage =>
        TotalTasks > 0
        ? Math.Round((double)CompletedTasks / TotalTasks * 100, 1)
        : 0;
}
