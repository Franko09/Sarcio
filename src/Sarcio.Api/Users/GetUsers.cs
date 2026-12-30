using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Api.Roles;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Users;

/// <summary>GET /api/users: every user, active and deactivated, by name, with how many requests they reported and are assigned.</summary>
public sealed class GetUsers : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/", HandleAsync).RequirePermission(
            // The request forms pick a reporter and a technician from this list.
            Permission.ViewUsers, Permission.ReportRequests, Permission.EditRequests, Permission.AssignRequests);

    private static async Task<Ok<IEnumerable<UserResponse>>> HandleAsync(
        IUserRepository repository,
        IRoleRepository roles,
        IWorkRequestRepository requests,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        var users = await repository.GetAllAsync(cancellationToken);
        var rolesById = (await roles.GetAllAsync(cancellationToken)).ToDictionary(role => role.Id);
        var reported = await requests.CountByReporterAsync(cancellationToken);
        var assigned = await requests.CountByTechnicianAsync(cancellationToken);
        var withMfa = await accounts.GetUsersWithMfaAsync(cancellationToken);
        return TypedResults.Ok(users.Select(user => UserResponse.From(
            user,
            rolesById[user.RoleId],
            reported.GetValueOrDefault(user.Id, RequestCounts.None),
            assigned.GetValueOrDefault(user.Id, RequestCounts.None),
            withMfa.Contains(user.Id))));
    }
}
