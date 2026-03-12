namespace HospitalManagement.Application.Interfaces.Repositories;

/// <summary>Provides data access operations for departments.</summary>
public interface IDepartmentRepository
{
    /// <summary>
    /// Returns all departments ordered by identifier.
    /// </summary>
    /// <returns>A read-only list of all department entities.</returns>
    Task<IReadOnlyList<Department>> GetAllAsync();

    /// <summary>
    /// Returns a department by identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the department.</param>
    /// <returns>The department entity, or <c>null</c> if not found.</returns>
    Task<Department?> GetByIdAsync(int id);

    /// <summary>
    /// Adds a new department to the store.
    /// </summary>
    /// <param name="department">The department entity to add.</param>
    void Add(Department department);

    /// <summary>
    /// Removes a department from the store.
    /// </summary>
    /// <param name="department">The department entity to remove.</param>
    void Remove(Department department);

    /// <summary>
    /// Returns a department by its short name.
    /// </summary>
    /// <param name="shortName">The short name of the department.</param>
    /// <returns>The department entity, or <c>null</c> if not found.</returns>
    Task<Department?> GetByShortNameAsync(string shortName);
}
