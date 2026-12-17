using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class AssignedTasks
{
    [Key]
    public int TASK_ID { get; set; }
    public int USER_ID { get; set; }

    [Required]
    public string NOTE { get; set; } = "";
    public DateTime ASSIGNED_DATE { get; set; } = DateTime.Now;
    public bool IS_COMPLETED { get; set; }

    [ForeignKey("USER_ID")]
    public User? User { get; set; }
}