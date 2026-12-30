using System.Diagnostics.CodeAnalysis;
using Sarcio.Domain.Common;

namespace Sarcio.Domain.Roles;

/// <summary>
/// What a group of people may do: a name, such as "Technician", and a set of <see cref="Permission"/>s.
/// Every user has one. The built-in Administrator role (<see cref="IsAdministrator"/>) always has every
/// permission, including ones added later, and can't be deleted, so someone can always manage the rest.
/// </summary>
public sealed class Role
{
    public const int NameMaxLength = 50;
    public const int DescriptionMaxLength = 200;

    // Stored as a list of names; empty for the Administrator role, whose Permissions are always every one.
    private List<Permission> permissions = [];

    /// <summary>Creates a role without checking its name is free, e.g. for tests and seeding.</summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public Role(string? name, string? description, IEnumerable<Permission>? permissions)
        : this(Guid.NewGuid(), ValidateOrThrow(name, description, permissions), isAdministrator: false)
    {
    }

    private Role(Guid id, ValidDetails details, bool isAdministrator)
    {
        Id = id;
        IsAdministrator = isAdministrator;
        Apply(details);
    }

    /// <summary>Used only when loading a saved role; its values come from storage.</summary>
    private Role()
    {
        Name = null!;
        Version = null!;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    /// <summary>Who has it or what it is for, e.g. "Maintenance staff who do the repairs", or null.</summary>
    public string? Description { get; private set; }

    /// <summary>Whether this is the built-in Administrator role: every permission, never deleted.</summary>
    public bool IsAdministrator { get; private set; }

    /// <summary>What people with this role may do.</summary>
    public IReadOnlySet<Permission> Permissions =>
        IsAdministrator ? PermissionCatalogue.Every : permissions.ToHashSet();

    /// <summary>Changes every time the role is saved; see <c>User.Version</c>.</summary>
    public byte[] Version { get; private set; } = [];

    /// <summary>Creates the built-in Administrator role, e.g. for tests; a database gets its own from the AddRoles migration.</summary>
    public static Role CreateAdministrator(Guid id, string name, string? description) =>
        new(id, ValidateOrThrow(name, description, permissions: []), isAdministrator: true);

    /// <summary>Creates a role, checking every rule, including that no other role has the name.</summary>
    /// <remarks>Doesn't add the role to <paramref name="roles"/>; the caller does, then saves.</remarks>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public static async Task<Role> CreateAsync(
        IRoleRepository roles,
        string? name,
        string? description,
        IEnumerable<Permission>? permissions,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(roles);

        var errors = new ValidationErrors();
        var details = Validate(errors, name, description, permissions);
        await CheckNameIsFreeAsync(errors, roles, details.Name, excludingId: null, cancellationToken);
        errors.ThrowIfAny();
        return new Role(Guid.NewGuid(), details, isAdministrator: false);
    }

    /// <summary>
    /// Changes the name, description and permissions with the same rules as <see cref="CreateAsync"/>. The
    /// Administrator role keeps every permission whatever is asked. Nothing changes if a value is refused.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public async Task UpdateDetailsAsync(
        IRoleRepository roles,
        string? name,
        string? description,
        IEnumerable<Permission>? permissions,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(roles);

        var errors = new ValidationErrors();
        var details = Validate(errors, name, description, permissions);
        if (!string.Equals(details.Name, Name, StringComparison.OrdinalIgnoreCase))
        {
            await CheckNameIsFreeAsync(errors, roles, details.Name, Id, cancellationToken);
        }

        errors.ThrowIfAny();
        Apply(details);
    }

    /// <summary>Whether people with this role may do <paramref name="permission"/>.</summary>
    public bool Allows(Permission permission) => Permissions.Contains(permission);

    /// <summary>
    /// Whether every permission of this role is among <paramref name="held"/>, so someone holding those may
    /// give this role, or change people who have it, without gaining anything they don't have.
    /// </summary>
    public bool IsWithin(IReadOnlySet<Permission> held) => Permissions.IsSubsetOf(held);

    /// <summary>
    /// Refuses to delete the Administrator role, or a role people have: each user keeps exactly one role, so
    /// they are given another one first.
    /// </summary>
    /// <param name="userCount">How many users, active or not, have the role.</param>
    /// <exception cref="ConflictException">It is the Administrator role, or some users have it.</exception>
    public void EnsureCanBeDeleted(int userCount)
    {
        if (IsAdministrator)
        {
            throw new ConflictException(
                "Role can't be deleted", $"{Name} is the built-in administrator role: someone must always be able to manage access.");
        }

        if (userCount > 0)
        {
            throw new ConflictException(
                "Role can't be deleted",
                $"{Plural.Of(userCount, "user")} {(userCount == 1 ? "has" : "have")} the {Name} role. Give them another role first.",
                code: ConflictException.InUseCode);
        }
    }

    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    private static ValidDetails ValidateOrThrow(string? name, string? description, IEnumerable<Permission>? permissions)
    {
        var errors = new ValidationErrors();
        var details = Validate(errors, name, description, permissions);
        errors.ThrowIfAny();
        return details;
    }

    /// <summary>Checks every value, trimming text; blank description becomes null; repeated permissions count once.</summary>
    private static ValidDetails Validate(
        ValidationErrors errors, string? name, string? description, IEnumerable<Permission>? permissions)
    {
        var chosen = (permissions ?? []).Distinct().ToList();
        if (chosen.Any(permission => !Enum.IsDefined(permission)))
        {
            errors.Add(nameof(permissions), "Choose permissions from the list.");
        }

        return new ValidDetails(
            errors.Required(name, NameMaxLength, "Name"),
            errors.Optional(description, DescriptionMaxLength, "Description"),
            chosen);
    }

    private static async Task CheckNameIsFreeAsync(
        ValidationErrors errors, IRoleRepository roles, string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        if (name.Length is > 0 and <= NameMaxLength && await roles.NameExistsAsync(name, excludingId, cancellationToken))
        {
            errors.Add(nameof(name), $"There is already a role named {name}.");
        }
    }

    [MemberNotNull(nameof(Name))]
    private void Apply(ValidDetails details)
    {
        Name = details.Name;
        Description = details.Description;
        permissions = IsAdministrator ? [] : [.. details.Permissions.Order()];
    }

    /// <summary>Values that passed <see cref="Validate"/>, trimmed and ready to store.</summary>
    private sealed record ValidDetails(string Name, string? Description, IReadOnlyList<Permission> Permissions);
}
