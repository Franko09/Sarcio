using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

public static class WorkRequestEndpoints
{
    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", async (IWorkRequestRepository repository, TimeProvider clock, CancellationToken cancellationToken) =>
        {
            var requests = await repository.GetAllAsync(cancellationToken);
            var now = clock.GetUtcNow();
            return requests.Select(request => WorkRequestResponse.From(request, now));
        });

        return app;
    }
}
