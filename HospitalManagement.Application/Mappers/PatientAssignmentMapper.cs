using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Mappers;

public static class PatientAssignmentMapper
{
    extension(PatientAssignment assignment)
    {
        public PatientAssignmentDto ToDto(Patient? patient = null, Department? department = null)
            => new(
                assignment.Id,
                assignment.PatientId,
                assignment.DepartmentId,
                assignment.AssignedDate,
                assignment.DischargedAt,
                patient?.ToDto(),
                department?.ToDto()
            );
    }
}
