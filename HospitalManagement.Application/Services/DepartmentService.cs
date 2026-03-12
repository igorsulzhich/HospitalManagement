using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Services;

public class DepartmentService(IDepartmentRepository repository, IUnitOfWork unitOfWork) : IDepartmentService
{
    /// <inheritdoc />
    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        var department = await repository.GetByIdAsync(id);
        return department?.ToDto();
    }

    /// <inheritdoc />
    public async Task<DepartmentDto?> GetDepartmentByShortNameAsync(string shortName)
    {
        var department = await repository.GetByShortNameAsync(shortName);
        return department?.ToDto();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
    {
        var departments = await repository.GetAllAsync();
        return departments.Select(d => d.ToDto());
    }

    /// <inheritdoc />
    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            ShortName = dto.ShortName,
            LongName = dto.LongName
        };

        repository.Add(department);
        await unitOfWork.SaveChangesAsync();

        return department.ToDto();
    }

    /// <inheritdoc />
    public async Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto dto)
    {
        var department = await repository.GetByIdAsync(id);
        if (department == null)
            return null;

        // consider replacing manual mapping with AutoMapper
        department.ShortName = dto.ShortName;
        department.LongName = dto.LongName;

        await unitOfWork.SaveChangesAsync();

        return department.ToDto();
    }

    /// <inheritdoc />
    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        var department = await repository.GetByIdAsync(id);
        if (department == null) return false;

        repository.Remove(department);
        await unitOfWork.SaveChangesAsync();

        return true;
    }
}
