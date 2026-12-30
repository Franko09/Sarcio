using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Assets;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.WorkRequests;

/// <summary>
/// PUT /api/requests/{number}: corrects a request's details. 409 if it is done, closed or cancelled, or if
/// someone else saved it after the version the client edited (see <see cref="ErrorHandling.ProblemDetailsExceptionHandler"/>).
/// </summary>
public sealed class UpdateWorkRequest : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/{number}", HandleAsync).RequireVersion().RequirePermission(Permission.EditRequests);

    private static async Task<Results<Ok<WorkRequestResponse>, ValidationProblem, ProblemHttpResult>> HandleAsync(
        string number,
        ClaimsPrincipal principal,
        Body body,
        IWorkRequestRepository repository,
        IAssetRepository assets,
        IUserRepository users,
        IRoleRepository roles,
        IUnitOfWork unitOfWork,
        TimeProvider clock,
        CancellationToken cancellationToken)
    {
        // Unlike creating, where it defaults to Normal, an edit must say which priority it keeps.
        if (body.Priority is not { } priority)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["priority"] = ["Choose a priority."] });
        }

        if (await WorkRequestLookup.FindForUpdateAsync(repository, number, body.CheckedVersion(), cancellationToken) is not { } request)
        {
            return WorkRequestLookup.NotFound(number);
        }

        // Giving it to a technician, or another one, is assigning: it needs that permission too.
        if (body.TechnicianId is { } technicianId && technicianId != request.AssignedToId && !principal.Has(Permission.AssignRequests))
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: "You don't have permission to assign requests.");
        }

        await request.UpdateDetailsAsync(
            assets, users, roles, body.Title, body.AssetTag, body.Description, priority, body.ReportedById, body.TechnicianId,
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(await WorkRequestResponse.FromAsync(request, assets, users, clock.GetUtcNow(), cancellationToken));
    }

    /// <summary>
    /// The new details, and the version they were edited from. <c>ReportedById</c> corrects who reported it
    /// and <c>TechnicianId</c> gives it to a technician; either left out stays as it is.
    /// </summary>
    public sealed record Body(
        string? Title,
        string? AssetTag,
        string? Description,
        Priority? Priority,
        Guid? ReportedById,
        Guid? TechnicianId,
        byte[]? Version) : IVersionedBody;
}
