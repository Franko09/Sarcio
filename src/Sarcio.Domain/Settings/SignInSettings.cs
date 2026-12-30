using Sarcio.Domain.Common;
using Sarcio.Domain.Roles;

namespace Sarcio.Domain.Settings;

/// <summary>
/// How people sign in, set once for the whole app: for now, who must use multi-factor authentication (MFA).
/// There is exactly one, with the id <see cref="SingletonId"/>; a new database gets it from its migration.
/// </summary>
public sealed class SignInSettings
{
    /// <summary>The id of the one sign-in settings record.</summary>
    public static readonly Guid SingletonId = new("5e771265-0000-4000-8000-000000000001");

    // Stored as a list of ids; empty unless MfaRequirement is ChosenRoles.
    private List<Guid> mfaRoleIds = [];

    /// <summary>Settings where nobody has to use MFA, e.g. for tests.</summary>
    public SignInSettings()
    {
        Id = SingletonId;
    }

    public Guid Id { get; private set; }

    public MfaRequirement MfaRequirement { get; private set; }

    /// <summary>The roles whose people must use MFA, when <see cref="MfaRequirement"/> is ChosenRoles.</summary>
    public IReadOnlyList<Guid> MfaRoleIds => mfaRoleIds;

    /// <summary>Changes every time the settings are saved; see <c>User.Version</c>.</summary>
    public byte[] Version { get; private set; } = [];

    /// <summary>Whether people with the role <paramref name="roleId"/> must use MFA.</summary>
    public bool RequiresMfa(Guid roleId) => MfaRequirement switch
    {
        MfaRequirement.Everyone => true,
        MfaRequirement.ChosenRoles => mfaRoleIds.Contains(roleId),
        _ => false,
    };

    /// <summary>
    /// Sets who must use MFA: chosen roles need at least one, and each must exist; for nobody or everyone the
    /// roles are forgotten. Nothing changes if a value is refused.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public async Task UpdateMfaAsync(
        IRoleRepository roles, MfaRequirement? requirement, IEnumerable<Guid>? roleIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(roles);

        var errors = new ValidationErrors();
        var chosen = (roleIds ?? []).Distinct().ToList();
        if (requirement is not { } valid || !Enum.IsDefined(valid))
        {
            errors.Add("mfaRequirement", "Choose who must use MFA.");
        }
        else if (valid == MfaRequirement.ChosenRoles)
        {
            if (chosen.Count == 0)
            {
                errors.Add("mfaRoleIds", "Choose at least one role.");
            }
            else
            {
                var known = (await roles.GetAllAsync(cancellationToken)).Select(role => role.Id).ToHashSet();
                if (!chosen.All(known.Contains))
                {
                    errors.Add("mfaRoleIds", "There is no such role. Choose roles in the list.");
                }
            }
        }

        errors.ThrowIfAny();
        MfaRequirement = requirement!.Value;
        mfaRoleIds = MfaRequirement == MfaRequirement.ChosenRoles ? chosen : [];
    }

    /// <summary>Stops requiring MFA because of a role that is being deleted.</summary>
    /// <remarks>
    /// When it was the last chosen role, nobody is left required by role, so the requirement becomes Nobody
    /// rather than an empty list of roles.
    /// </remarks>
    public void ForgetRole(Guid roleId)
    {
        if (mfaRoleIds.Remove(roleId) && mfaRoleIds.Count == 0)
        {
            MfaRequirement = MfaRequirement.Nobody;
        }
    }
}
