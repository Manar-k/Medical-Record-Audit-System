using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int USER_ID { get; set; }

    public string USERNAME { get; set; } = string.Empty;

    public string PASSWORD_HASH { get; set; } = string.Empty;

    public string? FULL_NAME { get; set; }

    public ICollection<AssignedTasks> AssignedTasks { get; set; } = new List<AssignedTasks>();
}