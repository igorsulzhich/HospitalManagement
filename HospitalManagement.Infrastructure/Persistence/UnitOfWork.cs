using HospitalManagement.Application.Interfaces;

namespace HospitalManagement.Infrastructure.Persistence;

public class UnitOfWork(HospitalDbContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await context.SaveChangesAsync(cancellationToken);
}
