using HospitalManagement.Application.DTOs;
using HospitalManagement.Application.Exceptions;

namespace HospitalManagement.Application.Services;

public class PatientAssignmentService(
    IPatientRepository _patientRepository,
    IDepartmentRepository _departmentRepository,
    IPatientAssignmentRepository _assignmentRepository,
    IUnitOfWork _unitOfWork)
    : IPatientAssignmentService
{
    /// <inheritdoc />
    public async Task<PatientAssignmentDto> GetPatientAssignmentByIdAsync(int id)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(id);
        if (assignment is null)
            throw new NotFoundException($"Patient assignment with id {id} not found.");

        return assignment.ToDto(assignment.Patient, assignment.Department);
    }

    /// <inheritdoc />
    public async Task<PatientAssignmentDto> AssignPatientAsync(AssignPatientDto dto)
    {
        var patient = await _patientRepository.GetByAdmissionNumberAsync(dto.AdmissionNumber);
        if (patient is null)
            throw new NotFoundException($"Patient with admission number '{dto.AdmissionNumber}' not found.");

        var department = await _departmentRepository.GetByShortNameAsync(dto.DepartmentShortName);
        if (department is null)
            throw new NotFoundException($"Department '{dto.DepartmentShortName}' not found.");

        var assignment = new PatientAssignment
        {
            PatientId = patient.Id,
            DepartmentId = department.Id,
            AssignedDate = DateTime.UtcNow
        };

        _assignmentRepository.Assign(assignment);
        await _unitOfWork.SaveChangesAsync();

        return assignment.ToDto(patient, department);
    }

    /// <inheritdoc />
    public async Task<PatientAssignmentDto> TransferPatientAsync(TransferPatientDto dto)
    {
        var patient = await _patientRepository.GetByAdmissionNumberAsync(dto.AdmissionNumber);
        if (patient is null)
            throw new NotFoundException($"Patient with admission number '{dto.AdmissionNumber}' not found.");

        var fromDepartment = await _departmentRepository.GetByShortNameAsync(dto.FromDepartmentShortName);
        if (fromDepartment is null)
            throw new NotFoundException($"Department '{dto.FromDepartmentShortName}' not found.");

        var toDepartment = await _departmentRepository.GetByShortNameAsync(dto.ToDepartmentShortName);
        if (toDepartment is null)
            throw new NotFoundException($"Department '{dto.ToDepartmentShortName}' not found.");

        var previousAssignment = await _assignmentRepository.DischargeAsync(patient.Id, fromDepartment.Id);
        if (previousAssignment is null)
            throw new NotFoundException($"No active assignment for patient '{dto.AdmissionNumber}' in department '{dto.FromDepartmentShortName}'.");

        var newAssignment = new PatientAssignment
        {
            PatientId = patient.Id,
            DepartmentId = toDepartment.Id,
            AssignedDate = DateTime.UtcNow
        };

        _assignmentRepository.Assign(newAssignment);
        await _unitOfWork.SaveChangesAsync();

        return newAssignment.ToDto(patient, toDepartment);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PatientDto>> GetPatientsByDepartmentOnDateAsync(string shortName, DateTime date)
    {
        var department = await _departmentRepository.GetByShortNameAsync(shortName);
        if (department is null)
            throw new NotFoundException($"Department '{shortName}' not found.");

        var assignments = await _assignmentRepository.GetPatientsByDepartmentOnDateAsync(department.Id, date);
        return assignments.Select(a => a.ToDto());
    }
}
