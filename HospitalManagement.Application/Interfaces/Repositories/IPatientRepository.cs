namespace HospitalManagement.Application.Interfaces.Repositories;

/// <summary>Provides data access operations for patients.</summary>
public interface IPatientRepository
{
    /// <summary>
    /// Returns all patients ordered by identifier.
    /// </summary>
    /// <returns>A read-only list of all patient entities.</returns>
    Task<IReadOnlyList<Patient>> GetAllAsync();

    /// <summary>
    /// Returns a patient by identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the patient.</param>
    /// <returns>The patient entity, or <c>null</c> if not found.</returns>
    Task<Patient?> GetByIdAsync(int id);

    /// <summary>
    /// Returns a patient by admission number.
    /// </summary>
    /// <param name="admissionNumber">The unique admission number of the patient.</param>
    /// <returns>The patient entity, or <c>null</c> if not found.</returns>
    Task<Patient?> GetByAdmissionNumberAsync(string admissionNumber);

    /// <summary>
    /// Adds a new patient to the store.
    /// </summary>
    /// <param name="patient">The patient entity to add.</param>
    void Add(Patient patient);

    /// <summary>
    /// Removes a patient from the store.
    /// </summary>
    /// <param name="patient">The patient entity to remove.</param>
    void Remove(Patient patient);

    /// <summary>
    /// Returns the last admission number (by numeric prefix) or <c>null</c> if no patients exist.
    /// </summary>
    /// <returns>The last admission number string, or <c>null</c> if the store is empty.</returns>
    Task<string?> GetLastAdmissionNumberAsync();
}
