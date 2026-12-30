using Microsoft.AspNetCore.Http.HttpResults;
using Sarcio.Api.Endpoints;
using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;
using Sarcio.Domain.Settings;

namespace Sarcio.Api.Settings;

/// <summary>
/// PUT /api/settings/sign-in: sets who must use MFA: nobody, everyone, or people with chosen roles. Needs the
/// ManageSignInSettings permission. People newly required set MFA up before going further, from their next
/// request on.
/// </summary>
public sealed class UpdateSignInSettings : IEndpoint
{
    public static void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/sign-in", HandleAsync).RequireVersion().RequirePermission(Permission.ManageSignInSettings);

    private static async Task<Ok<SignInSettingsResponse>> HandleAsync(
        Body body,
        ISignInSettingsRepository repository,
        IRoleRepository roles,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var settings = await repository.GetForUpdateAsync(body.CheckedVersion(), cancellationToken);
        await settings.UpdateMfaAsync(roles, body.MfaRequirement, body.MfaRoleIds, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TypedResults.Ok(SignInSettingsResponse.From(settings));
    }

    public sealed record Body(MfaRequirement? MfaRequirement, IReadOnlyList<Guid>? MfaRoleIds, byte[]? Version) : IVersionedBody;
}
