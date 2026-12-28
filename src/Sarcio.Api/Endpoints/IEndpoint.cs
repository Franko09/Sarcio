namespace Sarcio.Api.Endpoints;

/// <summary>
/// One API operation (Request-Endpoint-Response): its route, its handler and, nested, its request body.
/// Each lives in its aggregate's folder, named after the operation, e.g. <c>Assets/RetireAsset</c>.
/// </summary>
public interface IEndpoint
{
    /// <summary>Maps the route on its aggregate's group, e.g. <c>/api/equipment</c>.</summary>
    static abstract void Map(IEndpointRouteBuilder group);
}
