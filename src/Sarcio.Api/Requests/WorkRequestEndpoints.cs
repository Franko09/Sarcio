using Sarcio.Domain.WorkRequests;

namespace Sarcio.Api.Requests;

public static class WorkRequestEndpoints
{
    public static IEndpointRouteBuilder MapWorkRequestEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/requests");

        group.MapGet("/", (IWorkRequestRepository repository) =>
            repository.GetAll().Select(WorkRequestResponse.From));

        return app;
    }
}
