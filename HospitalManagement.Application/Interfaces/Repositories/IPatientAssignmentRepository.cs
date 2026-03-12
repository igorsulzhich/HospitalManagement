namespace HospitalManagement.Application.Interfaces.Repositories;

/// <summary>Provides data access operations for patient assignments.</summary>
public interface IPatientAssignmentRepository
{
    /// <summary>
    /// Returns an assignment by its identifier, including related patient and department.
    /// </summary>
    /// <param name="id">The unique identifier of the assignment.</param>
    /// <returns>The assignment entity with related data, or <c>null</c> if not found.</returns>
    Task<PatientAssignment?> GetByIdAsync(int id);

    /// <summary>
    /// Returns assignments for a department that were active on a given date.
    /// </summary>
    /// <param name="departmentId">The unique identifier of the department.</param>
    /// <param name="date">The date to check assignment activity against.</param>
    /// <returns>A read-only list of assignments active on the specified date.</returns>
    Task<IReadOnlyList<Patient>> GetPatientsByDepartmentOnDateAsync(int departmentId, DateTime date);

    /// <summary>
    /// Assigns a patient to a department.
    /// </summary>
    /// <param name="assignment">The assignment entity to add.</param>
    void Assign(PatientAssignment assignment);

    /// <summary>
    /// Discharges a patient from a department.
    /// </summary>
    /// <param name="patientId">The unique identifier of the patient to discharge.</param>
    /// <param name="departmentId">The unique identifier of the department to discharge from.</param>
    /// <returns>The updated assignment entity with discharge time set, or <c>null</c> if no active assignment found.</returns>
    Task<PatientAssignment?> DischargeAsync(int patientId, int departmentId);
}
