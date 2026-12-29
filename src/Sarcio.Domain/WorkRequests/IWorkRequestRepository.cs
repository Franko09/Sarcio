using Sarcio.Domain.Common;

namespace Sarcio.Domain.WorkRequests;

/// <summary>Where work requests are kept. Infrastructure provides the implementation.</summary>
public interface IWorkRequestRepository
{
    Task<IReadOnlyList<WorkRequest>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <returns>The request with this number, or <see langword="null"/> if there is none.</returns>
    Task<WorkRequest?> FindByNumberAsync(WorkRequestNumber number, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads a request to change it. Saving fails with <see cref="ConcurrencyConflictException"/>
    /// if it no longer has <paramref name="expectedVersion"/>, i.e. someone else saved it since.
    /// </summary>
    /// <returns>The request with this number, or <see langword="null"/> if there is none.</returns>
    Task<WorkRequest?> FindForUpdateAsync(
        WorkRequestNumber number, byte[] expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Counts the requests of every piece of equipment that has any.</summary>
    /// <returns>Counts by <see cref="WorkRequest.AssetId"/>; equipment without requests is left out.</returns>
    Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByAssetAsync(CancellationToken cancellationToken = default);

    /// <summary>Counts the requests of one piece of equipment.</summary>
    Task<RequestCounts> CountForAssetAsync(Guid assetId, CancellationToken cancellationToken = default);

    /// <summary>Counts the requests every user reported, for those who reported any.</summary>
    /// <returns>Counts by <see cref="WorkRequest.ReportedById"/>.</returns>
    Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByReporterAsync(CancellationToken cancellationToken = default);

    /// <summary>Counts the requests one user reported.</summary>
    Task<RequestCounts> CountForReporterAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Counts the requests every technician is assigned, for those assigned any.</summary>
    /// <returns>Counts by <see cref="WorkRequest.AssignedToId"/>.</returns>
    Task<IReadOnlyDictionary<Guid, RequestCounts>> CountByTechnicianAsync(CancellationToken cancellationToken = default);

    /// <summary>Counts the requests one technician is assigned.</summary>
    Task<RequestCounts> CountForTechnicianAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Counts the requests that name a user, as reporter or technician; each request once.</summary>
    Task<int> CountNamingAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Adds a new request. It is stored when the unit of work saves.</summary>
    void Add(WorkRequest request);
}
