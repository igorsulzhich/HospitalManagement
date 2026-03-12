using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Application.DTOs;

public record AssignPatientDto(
    [Required(ErrorMessage = "AdmissionNumber is required.")]
    string AdmissionNumber,

    [Required(ErrorMessage = "DepartmentShortName is required.")]
    string DepartmentShortName
);
