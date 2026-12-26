namespace Sarcio.Domain.WorkRequests;

/// <summary>Where work requests are kept. Infrastructure provides the implementation.</summary>
public interface IWorkRequestRepository
{
    Task<IReadOnlyList<WorkRequest>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The request with this number, or <see langword="null"/> if there is none.</returns>
    Task<WorkRequest?> FindByNumberAsync(WorkRequestNumber number, CancellationToken cancellationToken = default);

    /// <summary>Adds a new request. It is stored when the unit of work saves.</summary>
    void Add(WorkRequest request);
}
