using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Interfaces.Services;

/// <summary>Defines the business logic operations for managing departments.</summary>
public interface IDepartmentService
{
    /// <summary>Returns a department by identifier.</summary>
    /// <param name="id">The department identifier.</param>
    /// <returns>The department DTO, or <c>null</c> if not found.</returns>
    Task<DepartmentDto?> GetDepartmentByIdAsync(int id);

    /// <summary>Returns a department by short name.</summary>
    /// <param name="shortName">The department short name.</param>
    /// <returns>The department DTO, or <c>null</c> if not found.</returns>
    Task<DepartmentDto?> GetDepartmentByShortNameAsync(string shortName);

    /// <summary>Returns a list of all departments.</summary>
    /// <returns>A collection of all department DTOs.</returns>
    Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync();

    /// <summary>Creates a new department.</summary>
    /// <param name="dto">Data for creating the department.</param>
    /// <returns>The DTO of the created department.</returns>
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);

    /// <summary>Updates an existing department.</summary>
    /// <param name="id">The department identifier.</param>
    /// <param name="dto">New department data.</param>
    /// <returns>The updated department DTO, or <c>null</c> if not found.</returns>
    Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto);

    /// <summary>Deletes a department by identifier.</summary>
    /// <param name="id">The department identifier.</param>
    /// <returns><c>true</c> if deleted; <c>false</c> if not found.</returns>
    Task<bool> DeleteDepartmentAsync(int id);
}
