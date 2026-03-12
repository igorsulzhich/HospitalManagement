using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Infrastructure.Persistence.Repositories;

public class PatientAssignmentRepository(HospitalDbContext context) : IPatientAssignmentRepository
{
    /// <inheritdoc />
    public async Task<PatientAssignment?> GetByIdAsync(int id)
        => await context.PatientAssignments
            .AsNoTracking()
            .Include(pa => pa.Patient)
            .Include(pa => pa.Department)
            .FirstOrDefaultAsync(pa => pa.Id == id);

    /// <inheritdoc />
    public async Task<IReadOnlyList<Patient>> GetPatientsByDepartmentOnDateAsync(int departmentId, DateTime date)
    => await context.PatientAssignments
        .AsNoTracking()
        .Where(pa => pa.DepartmentId == departmentId &&
                     pa.AssignedDate.Date <= date.Date &&
                     (pa.DischargedAt == null || pa.DischargedAt.Value.Date > date.Date))
        .Select(pa => pa.Patient)
        .Distinct()
        .ToListAsync();

    /// <inheritdoc />
    public void Assign(PatientAssignment assignment) => context.PatientAssignments.Add(assignment);

    /// <inheritdoc />
    public async Task<PatientAssignment?> DischargeAsync(int patientId, int departmentId)
    {
        var assignment = await context.PatientAssignments
            .Where(pa => pa.PatientId == patientId && pa.DepartmentId == departmentId && pa.DischargedAt == null)
            .FirstOrDefaultAsync();

        if (assignment is not null)
            assignment.DischargedAt = DateTime.UtcNow;

        return assignment;
    }
}
