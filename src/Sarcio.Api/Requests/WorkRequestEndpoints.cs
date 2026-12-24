using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

public static class WorkRequestEndpoints
{
    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", (IWorkRequestRepository repository, TimeProvider clock) =>
        {
            var now = clock.GetUtcNow();
            return repository.GetAll().Select(request => WorkRequestResponse.From(request, now));
        });

        return app;
    }
}
