using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Settings;

namespace Sarcio.Api.Settings;

/// <summary>GET /api/settings/sign-in: who must use MFA. Needs the ManageSignInSettings permission.</summary>
public sealed class GetSignInSettings : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/sign-in", HandleAsync).RequirePermission(Permission.ManageSignInSettings);

    private static async Task<Ok<SignInSettingsResponse>> HandleAsync(
        ISignInSettingsRepository repository, CancellationToken cancellationToken) =>
        TypedResults.Ok(SignInSettingsResponse.From(await repository.GetAsync(cancellationToken)));
}
