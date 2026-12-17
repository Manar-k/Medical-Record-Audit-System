using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class MULTIDISCIPLINARY
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }
    public int VISIT_ID { get; set; }
    public string? STATUS { get; set; }

    // Relationship each form belong to one Visit
    [ForeignKey("VISIT_ID")]
    public virtual Visit? Visit { get; set; }
}