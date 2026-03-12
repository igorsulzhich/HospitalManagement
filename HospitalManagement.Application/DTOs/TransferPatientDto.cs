using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Application.DTOs;

public record TransferPatientDto(
    [Required(ErrorMessage = "AdmissionNumber is required.")]
    string AdmissionNumber,

    [Required(ErrorMessage = "FromDepartmentShortName is required.")]
    string FromDepartmentShortName,

    [Required(ErrorMessage = "ToDepartmentShortName is required.")]
    string ToDepartmentShortName
);
