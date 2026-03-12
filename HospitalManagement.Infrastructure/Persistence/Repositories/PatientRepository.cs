using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Infrastructure.Persistence.Repositories;

public class PatientRepository(HospitalDbContext context) : IPatientRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Patient>> GetAllAsync()
        => await context.Patients.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    /// <inheritdoc />
    public async Task<Patient?> GetByIdAsync(int id) => await context.Patients.FindAsync(id);

    /// <inheritdoc />
    public async Task<Patient?> GetByAdmissionNumberAsync(string admissionNumber)
        => await context.Patients.FirstOrDefaultAsync(p => p.AdmissionNumber == admissionNumber);

    /// <inheritdoc />
    public void Add(Patient patient) => context.Patients.Add(patient);

    /// <inheritdoc />
    public void Remove(Patient patient) => context.Patients.Remove(patient);

    /// <inheritdoc />
    public async Task<string?> GetLastAdmissionNumberAsync()
        => await context.Patients
            .OrderByDescending(p => p.Id)
            .Select(p => p.AdmissionNumber)
            .FirstOrDefaultAsync();
}
