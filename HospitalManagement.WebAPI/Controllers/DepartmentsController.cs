using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.WebAPI.Controllers;

/// <summary>API controller for managing departments.</summary>
[ApiController]
[Route("api/[controller]")]
public class DepartmentsController(IDepartmentService _departmentService) : ControllerBase
{
    /// <summary>
    /// Returns a list of all departments.
    /// </summary>
    /// <returns>A collection of all department DTOs.</returns>
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return Ok(departments);
    }

    /// <summary>
    /// Returns a department by identifier.
    /// </summary>
    /// <param name="id">The department identifier.</param>
    /// <returns>The department DTO, or 404 if not found.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> GetById(int id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);
        if (department == null)
            return NotFound(new { message = $"Department with id {id} not found" });

        return Ok(department);
    }

    /// <summary>
    /// Returns a department by short name.
    /// </summary>
    /// <param name="shortName">The department short name.</param>
    /// <returns>The department DTO, or 404 if not found.</returns>
    [HttpGet("by-short-name/{shortName}")]
    public async Task<ActionResult<DepartmentDto>> GetByShortName(string shortName)
    {
        var department = await _departmentService.GetDepartmentByShortNameAsync(shortName);
        if (department == null)
            return NotFound(new { message = $"Department '{shortName}' not found" });

        return Ok(department);
    }

    /// <summary>
    /// Creates a new department.
    /// </summary>
    /// <param name="dto">Data for creating the department.</param>
    /// <returns>The created department DTO with its assigned identifier.</returns>
    [HttpPost("create")]
    public async Task<ActionResult<DepartmentDto>> Create([FromBody] CreateDepartmentDto dto)
    {
        var department = await _departmentService.CreateDepartmentAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
    }

    /// <summary>
    /// Updates an existing department.
    /// </summary>
    /// <param name="id">The department identifier.</param>
    /// <param name="dto">New department data.</param>
    /// <returns>The updated department DTO, or 404 if not found.</returns>
    [HttpPut("{id}/update")]
    public async Task<ActionResult<DepartmentDto>> Update(int id, [FromBody] UpdateDepartmentDto dto)
    {
        var department = await _departmentService.UpdateDepartmentAsync(id, dto);
        if (department == null)
            return NotFound(new { message = $"Department with id {id} not found" });

        return Ok(department);
    }

    /// <summary>
    /// Deletes a department by identifier.
    /// </summary>
    /// <param name="id">The department identifier.</param>
    /// <returns>204 No Content if deleted, or 404 if not found.</returns>
    [HttpDelete]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _departmentService.DeleteDepartmentAsync(id);
        if (!result)
            return NotFound(new { message = $"Department with id {id} not found" });

        return NoContent();
    }
}
