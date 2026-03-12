namespace HospitalManagement.Application.Interfaces;

/// <summary>Coordinates persistence operations and manages transactions.</summary>
public interface IUnitOfWork
{
    /// <summary>Saves all pending changes to the store.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
