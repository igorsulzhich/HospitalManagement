using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Interfaces.Services;

/// <summary>Defines the business logic operations for managing patients.</summary>
public interface IPatientService
{
    /// <summary>Returns a patient by identifier.</summary>
    /// <param name="id">The patient identifier.</param>
    /// <returns>The patient DTO, or <c>null</c> if not found.</returns>
    Task<PatientDto?> GetPatientByIdAsync(int id);

    /// <summary>Returns a patient by admission number.</summary>
    /// <param name="admissionNumber">The patient admission number.</param>
    /// <returns>The patient DTO, or <c>null</c> if not found.</returns>
    Task<PatientDto?> GetPatientByAdmissionNumberAsync(string admissionNumber);

    /// <summary>Returns a list of all patients.</summary>
    /// <returns>A collection of all patient DTOs.</returns>
    Task<IEnumerable<PatientDto>> GetAllPatientsAsync();

    /// <summary>Creates a new patient.</summary>
    /// <param name="dto">Data for creating the patient.</param>
    /// <returns>The DTO of the created patient.</returns>
    Task<PatientDto> CreatePatientAsync(CreatePatientDto dto);

    /// <summary>Updates an existing patient.</summary>
    /// <param name="id">The patient identifier.</param>
    /// <param name="dto">New patient data.</param>
    /// <returns>The updated patient DTO, or <c>null</c> if not found.</returns>
    Task<PatientDto?> UpdatePatientAsync(int id, UpdatePatientDto dto);

    /// <summary>Deletes a patient by identifier.</summary>
    /// <param name="id">The patient identifier.</param>
    /// <returns><c>true</c> if deleted; <c>false</c> if not found.</returns>
    Task<bool> DeletePatientAsync(int id);
}
