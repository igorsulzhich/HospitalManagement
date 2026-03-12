namespace HospitalManagement.Application.Entities;

public class Department
{
    public int Id { get; set; }
    public string ShortName { get; set; } = null!;
    public string LongName { get; set; } = null!;
    public ICollection<PatientAssignment> PatientAssignments { get; set; } = new List<PatientAssignment>();
}
