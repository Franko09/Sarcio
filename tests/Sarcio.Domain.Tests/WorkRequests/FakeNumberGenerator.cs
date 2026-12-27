using Sarcio.Domain.WorkRequests;

namespace Sarcio.Domain.Tests.WorkRequests;

/// <summary>Hands out WR-1001, WR-1002, … and counts how many numbers were taken.</summary>
internal sealed class FakeNumberGenerator : IWorkRequestNumberGenerator
{
    public int Taken { get; private set; }

    public Task<WorkRequestNumber> NextAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new WorkRequestNumber(1000 + ++Taken));
}
