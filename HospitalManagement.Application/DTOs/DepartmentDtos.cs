using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Application.DTOs;

public record CreateDepartmentDto(
    [Required(ErrorMessage = "ShortName is required.")]
    string ShortName,

    [Required(ErrorMessage = "LongName is required.")]
    string LongName
);

public record UpdateDepartmentDto( // [Required] attributes can be removed once AutoMapper is introduced for mapping validation.
    [Required(ErrorMessage = "ShortName is required.")]
    string ShortName,

    [Required(ErrorMessage = "LongName is required.")]
    string LongName
);

public record DepartmentDto(int Id, string ShortName, string LongName);

public record PatientAssignmentDto(
    int Id,
    int PatientId,
    int DepartmentId,
    DateTime AssignedDate,
    DateTime? DischargedAt,
    PatientDto? Patient = null,
    DepartmentDto? Department = null);
