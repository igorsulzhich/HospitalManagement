using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Services;

public class PatientService(IPatientRepository repository, IUnitOfWork unitOfWork) : IPatientService
{
    /// <inheritdoc />
    public async Task<PatientDto?> GetPatientByIdAsync(int id)
    {
        var patient = await repository.GetByIdAsync(id);
        return patient?.ToDto();
    }

    /// <inheritdoc />
    public async Task<PatientDto?> GetPatientByAdmissionNumberAsync(string admissionNumber)
    {
        var patient = await repository.GetByAdmissionNumberAsync(admissionNumber);
        return patient?.ToDto();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PatientDto>> GetAllPatientsAsync()
    {
        var patients = await repository.GetAllAsync();
        return patients.Select(p => p.ToDto());
    }

    /// <inheritdoc />
    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto dto)
    {
        // Should be replaced with an admission number generation service in a real application.
        var lastNumber = await repository.GetLastAdmissionNumberAsync();
        var nextPrefix = 1;

        if (lastNumber is not null)
        {
            var slashIndex = lastNumber.IndexOf('/');
            if (slashIndex > 0 && int.TryParse(lastNumber[..slashIndex], out var parsed))
                nextPrefix = parsed + 1;
        }
        // End.

        var patient = new Patient
        {
            AdmissionNumber = $"{nextPrefix}/1",
            PatientName = dto.PatientName
        };
        repository.Add(patient);
        await unitOfWork.SaveChangesAsync();
        return patient.ToDto();
    }

    /// <inheritdoc />
    public async Task<PatientDto?> UpdatePatientAsync(int id, UpdatePatientDto dto)
    {
        var patient = await repository.GetByIdAsync(id);
        if (patient == null) return null;

        patient.PatientName = dto.PatientName; // consider replacing manual mapping with AutoMapper
        
        await unitOfWork.SaveChangesAsync();
        return patient.ToDto();
    }

    /// <inheritdoc />
    public async Task<bool> DeletePatientAsync(int id)
    {
        var patient = await repository.GetByIdAsync(id);
        if (patient == null) return false;

        repository.Remove(patient);
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}
