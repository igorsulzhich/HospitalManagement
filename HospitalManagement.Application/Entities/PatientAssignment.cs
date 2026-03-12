namespace HospitalManagement.Application.Entities;

public class PatientAssignment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DepartmentId { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime? DischargedAt { get; set; }
    
    public Patient Patient { get; set; } = null!;
    public Department Department { get; set; } = null!;
}
