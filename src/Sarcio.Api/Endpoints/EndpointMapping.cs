using Sarcio.Api.Assets;
using Sarcio.Api.Users;
using Sarcio.Api.WorkRequests;

namespace Sarcio.Api.Endpoints;

/// <summary>Every endpoint of the API, by aggregate. A new endpoint is added to its group here.</summary>
public static class EndpointMapping
{
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        var requests = app.MapGroup("/api/requests");
        Map<GetWorkRequests>(requests);
        Map<GetWorkRequest>(requests);
        Map<CreateWorkRequest>(requests);
        Map<UpdateWorkRequest>(requests);
        Map<AssignWorkRequest>(requests);
        Map<CancelWorkRequest>(requests);

        var assets = app.MapGroup("/api/equipment");
        Map<GetAssets>(assets);
        Map<GetAsset>(assets);
        Map<CreateAsset>(assets);
        Map<UpdateAsset>(assets);
        Map<RetireAsset>(assets);
        Map<ReactivateAsset>(assets);
        Map<DeleteAsset>(assets);

        var users = app.MapGroup("/api/users");
        Map<GetUsers>(users);
        Map<GetUser>(users);
        Map<CreateUser>(users);
        Map<UpdateUser>(users);
        Map<DeactivateUser>(users);
        Map<ReactivateUser>(users);
        Map<DeleteUser>(users);

        return app;
    }

    private static void Map<TEndpoint>(IEndpointRouteBuilder group)
        where TEndpoint : IEndpoint =>
        TEndpoint.Map(group);
}
