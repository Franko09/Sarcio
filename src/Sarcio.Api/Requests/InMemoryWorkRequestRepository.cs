using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

/// <summary>
/// Keeps work requests in memory, seeded with sample data when the app starts.
/// Temporary until a database is added: everything is lost on restart.
/// </summary>
public sealed class InMemoryWorkRequestRepository(TimeProvider clock) : IWorkRequestRepository
{
    private readonly IReadOnlyList<WorkRequest> _requests = SampleWorkRequests.Create(clock.GetUtcNow());

    public IReadOnlyList<WorkRequest> GetAll() => _requests;
}
