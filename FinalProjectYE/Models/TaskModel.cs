using SQLite;

namespace FinalProjectYE.Models;

[Table("Tasks")]
public class TaskModel
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int UserId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [NotNull]
    public DateTime DueDate { get; set; }

    public string Category { get; set; } = string.Empty;

    public string RepeatType { get; set; } = "None";

    public bool IsCompleted { get; set; }

    public int Priority { get; set; }
}
