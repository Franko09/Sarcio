namespace Sarcio.Domain.WorkRequests;

/// <summary>Where work requests are kept. Infrastructure provides the implementation.</summary>
public interface IWorkRequestRepository
{
    IReadOnlyList<WorkRequest> GetAll();
}
