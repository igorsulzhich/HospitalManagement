namespace HospitalManagement.Application.Entities;

public class Patient
{
    public int Id { get; set; }
    public string AdmissionNumber { get; set; } = null!;
    public string PatientName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public ICollection<PatientAssignment> Assignments { get; set; } = new List<PatientAssignment>();
}
