public class VisitJoinViewModel
{
    // From Visits table
    public int VISIT_ID { get; set; }
    public int MRN { get; set; }
    public string? FIRST_NAME { get; set; }
    public string? SECOND_NAME { get; set; }
    public string? THIRD_NAME { get; set; }
    public string? DOCTOR_NAME { get; set; }
    public string? SPECIALITY { get; set; }
    public string? PATIENT_TYPE { get; set; }
    public DateOnly VISIT_DATE { get; set; }

    // From VTE table
    public string? VTE_STATUS { get; set; }

    // From MULTIDISCIPLINARY table
    public string? MULTI_STATUS { get; set; }

    // Computed Medical Record Status column
    public string? MDStatus { get; set; }
    public string? MDStatusBase { get; set; }
}