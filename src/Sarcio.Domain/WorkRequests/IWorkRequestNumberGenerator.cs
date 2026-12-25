namespace Sarcio.Domain.WorkRequests;

/// <summary>
/// Hands out the next request number. Numbers are unique even when two people report at once,
/// so a request has its number from the moment it is created.
/// </summary>
public interface IWorkRequestNumberGenerator
{
    Task<WorkRequestNumber> NextAsync(CancellationToken cancellationToken = default);
}
