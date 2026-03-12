using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Infrastructure.Persistence.Repositories;

public class DepartmentRepository(HospitalDbContext context) : IDepartmentRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Department>> GetAllAsync()
        => await context.Departments.AsNoTracking().OrderBy(d => d.Id).ToListAsync();

    /// <inheritdoc />
    public async Task<Department?> GetByIdAsync(int id) => await context.Departments.FindAsync(id);

    /// <inheritdoc />
    public void Add(Department department) => context.Departments.Add(department);

    /// <inheritdoc />
    public void Remove(Department department) => context.Departments.Remove(department);

    /// <inheritdoc />
    public async Task<Department?> GetByShortNameAsync(string shortName)
        => await context.Departments.FirstOrDefaultAsync(d => d.ShortName == shortName);
}
