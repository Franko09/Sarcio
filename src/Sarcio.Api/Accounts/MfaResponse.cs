using System.Security.Claims;
using Sarcio.Domain.Settings;
using Sarcio.Domain.Users;
using Sarcio.Infrastructure.Accounts;

namespace Sarcio.Api.Accounts;

/// <summary>The signed-in user's MFA: on or off, required by their role or not, and recovery codes left.</summary>
public sealed record MfaResponse(bool IsOn, bool IsRequired, int RecoveryCodesLeft)
{
    /// <returns>The signed-in user's MFA, or null if nobody is signed in.</returns>
    public static async Task<MfaResponse?> ForAsync(
        ClaimsPrincipal principal,
        IUserRepository users,
        ISignInSettingsRepository signInSettings,
        IAccountService accounts,
        CancellationToken cancellationToken)
    {
        if (principal.UserId() is not { } id || await users.FindByIdAsync(id, cancellationToken) is not { } user)
        {
            return null;
        }

        var status = await accounts.GetMfaStatusAsync(user.Id);
        var settings = await signInSettings.GetAsync(cancellationToken);
        return new MfaResponse(status.IsOn, settings.RequiresMfa(user.RoleId), status.RecoveryCodesLeft);
    }
}
