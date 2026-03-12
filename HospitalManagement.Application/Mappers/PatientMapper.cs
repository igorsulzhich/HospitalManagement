using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Mappers;

public static class PatientMapper
{
    extension(Patient patient)
    {
        public PatientDto ToDto()
            => new(patient.Id, patient.AdmissionNumber, patient.PatientName, patient.CreatedAt);
    }
}
