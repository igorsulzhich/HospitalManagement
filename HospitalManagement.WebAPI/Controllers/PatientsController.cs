using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.WebAPI.Controllers;

/// <summary>API controller for managing patients.</summary>
[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService _patientService) : ControllerBase
{
    /// <summary>
    /// Returns a list of all patients.
    /// </summary>
    /// <returns>A collection of all patient DTOs.</returns>
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll()
    {
        var patients = await _patientService.GetAllPatientsAsync();
        return Ok(patients);
    }

    /// <summary>
    /// Returns a patient by identifier.
    /// </summary>
    /// <param name="id">The patient identifier.</param>
    /// <returns>The patient DTO, or 404 if not found.</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetById(int id)
    {
        var patient = await _patientService.GetPatientByIdAsync(id);
        if (patient == null)
            return NotFound(new { message = $"Patient with id {id} not found" });

        return Ok(patient);
    }

    /// <summary>
    /// Returns a patient by admission number.
    /// </summary>
    /// <param name="admissionNumber">The admission number of the patient (e.g. <c>1111/2</c>).</param>
    /// <returns>The patient DTO, or 404 if not found.</returns>
    [HttpGet("search/admission")]
    public async Task<ActionResult<PatientDto>> GetByAdmissionNumber([FromQuery] string admissionNumber)
    {
        var patient = await _patientService.GetPatientByAdmissionNumberAsync(admissionNumber);
        if (patient == null)
            return NotFound(new { message = $"Patient with admission number '{admissionNumber}' not found" });

        return Ok(patient);
    }

    /// <summary>
    /// Creates a new patient.
    /// </summary>
    /// <param name="dto">Data for creating the patient.</param>
    /// <returns>The created patient DTO with its assigned identifier.</returns>
    [HttpPost("create")]
    public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientDto dto)
    {
        var patient = await _patientService.CreatePatientAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    /// <summary>
    /// Updates an existing patient.
    /// </summary>
    /// <param name="id">The patient identifier.</param>
    /// <param name="dto">New patient data.</param>
    /// <returns>The updated patient DTO, or 404 if not found.</returns>
    [HttpPut("{id}/update")]
    public async Task<ActionResult<PatientDto>> Update(int id, [FromBody] UpdatePatientDto dto)
    {
        var patient = await _patientService.UpdatePatientAsync(id, dto);
        if (patient == null)
            return NotFound(new { message = $"Patient with id {id} not found" });

        return Ok(patient);
    }

    /// <summary>
    /// Deletes a patient by identifier.
    /// </summary>
    /// <param name="id">The patient identifier.</param>
    /// <returns>204 No Content if deleted, or 404 if not found.</returns>
    [HttpDelete]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _patientService.DeletePatientAsync(id);
        if (!result)
            return NotFound(new { message = $"Patient with id {id} not found" });

        return NoContent();
    }
}
