using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Interfaces.Services;

/// <summary>Defines the business logic operations for managing patient department assignments.</summary>
public interface IPatientAssignmentService
{
    /// <summary>Returns a patient assignment by its identifier.</summary>
    Task<PatientAssignmentDto> GetPatientAssignmentByIdAsync(int id);

    /// <summary>Assigns a patient to a department for the first time.</summary>
    /// <param name="dto">Data containing the patient and department identifiers.</param>
    /// <returns>The DTO of the created assignment.</returns>
    /// <exception cref="NotFoundException">Thrown if the patient or department is not found.</exception>
    Task<PatientAssignmentDto> AssignPatientAsync(AssignPatientDto dto);

    /// <summary>Transfers a patient from one department to another.</summary>
    /// <remarks>
    /// Closes the current active assignment (if any) and creates a new one.
    /// The operation is executed within a transaction.
    /// </remarks>
    /// <param name="dto">Transfer data: patient identifier and target department identifier.</param>
    /// <returns>The DTO of the newly created assignment.</returns>
    /// <exception cref="NotFoundException">Thrown if the patient or department is not found.</exception>
    Task<PatientAssignmentDto> TransferPatientAsync(TransferPatientDto dto);

    /// <summary>Returns patients assigned to a department on a given date.</summary>
    /// <param name="shortName">The department short name.</param>
    /// <param name="date">The date to check active assignments for.</param>
    /// <returns>A collection of assignment DTOs with patient and department data.</returns>
    Task<IEnumerable<PatientDto>> GetPatientsByDepartmentOnDateAsync(string shortName, DateTime date);
}
