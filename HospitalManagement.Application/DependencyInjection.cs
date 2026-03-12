namespace HospitalManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IPatientAssignmentService, PatientAssignmentService>();

        return services;
    }
}
