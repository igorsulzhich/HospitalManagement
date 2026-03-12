using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Application.DTOs;

public record CreatePatientDto(
    [Required(ErrorMessage = "PatientName is required.")]
    [RegularExpression(@"^[^,]+, [^,]+$", ErrorMessage = "PatientName must be in 'LastName, FirstName' format.")]
    string PatientName
);

public record UpdatePatientDto( // [Required] attributes can be removed once AutoMapper is introduced for mapping validation.
    [Required(ErrorMessage = "PatientName is required.")]
    [RegularExpression(@"^[^,]+, [^,]+$", ErrorMessage = "PatientName must be in 'LastName, FirstName' format.")]
    string PatientName
);

public record PatientDto(int Id, string AdmissionNumber, string PatientName, DateTime CreatedAt);

public record AdmissionNumberDto(string AdmissionNumber);
