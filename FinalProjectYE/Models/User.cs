using SQLite;

namespace FinalProjectYE.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    [NotNull]
    public string FirstName { get; set; } = string.Empty;

    [NotNull]
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string Role { get; set; } = "Guest";
}
