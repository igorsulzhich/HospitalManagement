using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.WebAPI.Controllers;

/// <summary>API controller for managing patient department assignments and transfers.</summary>
[ApiController]
[Route("api/[controller]")]
public class PatientAssignmentsController(IPatientAssignmentService _patientAssignmentService) : ControllerBase
{
    /// <summary>
    /// Transfers a patient from one department to another.
    /// </summary>
    /// <param name="dto">Transfer data containing the patient, source department, and target department identifiers.</param>
    /// <returns>The created assignment DTO.</returns>
    [HttpPost("transfer")]
    public async Task<ActionResult<PatientAssignmentDto>> TransferPatient([FromBody] TransferPatientDto dto)
    {
        var assignment = await _patientAssignmentService.TransferPatientAsync(dto);
        return CreatedAtAction(nameof(GetPatientAssignmentById), new { id = assignment.Id }, assignment);
    }

    /// <summary>
    /// Returns patients assigned to a department on a given date.
    /// </summary>
    /// <param name="shortName">The department short name.</param>
    /// <param name="date">The date to check active assignments for.</param>
    /// <returns>A collection of assignment DTOs for the specified department and date.</returns>
    [HttpGet("department/{shortName}/on-date")]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatientsByDepartmentOnDate(
        string shortName,
        [FromQuery] DateTime date)
    {
        var utcDate = date.Kind == DateTimeKind.Utc ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc); // Postgres specific.
        
        var assignments = await _patientAssignmentService.GetPatientsByDepartmentOnDateAsync(shortName, utcDate);
        return Ok(assignments);
    }

    #region Additional endpoints for testing and retrieval.

    /// <summary>
    /// Assigns a patient to a department.
    /// </summary>
    /// <param name="dto">Data containing the patient and department identifiers.</param>
    /// <returns>The created assignment DTO.</returns>
    [HttpPost("assign")]
    public async Task<ActionResult<PatientAssignmentDto>> AssignPatient([FromBody] AssignPatientDto dto)
    {
        var assignment = await _patientAssignmentService.AssignPatientAsync(dto);
        return CreatedAtAction(nameof(GetPatientAssignmentById), new { id = assignment.Id }, assignment);
    }

    /// <summary>
    /// Returns a patient assignment by its identifier.
    /// </summary>
    /// <param name="id">The assignment identifier.</param>
    /// <returns>The assignment DTO.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientAssignmentDto>> GetPatientAssignmentById(int id)
    {
        var assignment = await _patientAssignmentService.GetPatientAssignmentByIdAsync(id);
        return Ok(assignment);
    }

    #endregion
}
