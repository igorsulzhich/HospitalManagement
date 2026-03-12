using HospitalManagement.Application.DTOs;

namespace HospitalManagement.Application.Mappers;

public static class DepartmentMapper
{
    extension(Department department)
    {
        public DepartmentDto ToDto()
            => new(department.Id, department.ShortName, department.LongName);
    }
}
