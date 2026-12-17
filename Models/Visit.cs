using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Visit
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VISIT_ID { get; set; }
    public int MRN { get; set; }
    public string? FIRST_NAME { get; set; }
    public string? SECOND_NAME { get; set; }
    public string? THIRD_NAME { get; set; }
    public string? DOCTOR_NAME { get; set; }
    public string? SPECIALITY { get; set; }
    public string? PATIENT_TYPE { get; set; }
    public DateOnly VISIT_DATE { get; set; }
    // Relationship 1-N
    public virtual ICollection<VTE> VTE { get; set; } = new List<VTE>();
    public virtual ICollection<MULTIDISCIPLINARY> MULTIDISCIPLINARY { get; set; } = new List<MULTIDISCIPLINARY>();
}