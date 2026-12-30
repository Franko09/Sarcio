using System.Text.RegularExpressions;
using Sarcio.Domain.Common;

namespace Sarcio.Domain.Users;

/// <summary>
/// A person who uses the shop floor: an operator who reports breakdowns, a technician who repairs them,
/// or a supervisor. Identified by an id, since names aren't unique.
/// </summary>
/// <remarks>
/// Someone who leaves is taken out of the pickers with <see cref="Deactivate"/> and back with
/// <see cref="Reactivate"/>; they are deleted only if no request names them (<see cref="EnsureCanBeDeleted"/>).
/// Who can sign in is decided here too (<see cref="GiveAccess"/>, <see cref="CompleteAccessSetup"/>,
/// <see cref="RemoveAccess"/>); their password itself is kept apart, by the infrastructure.
/// </remarks>
public sealed partial class User
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int PhoneMaxLength = 30;
    public const int TeamMaxLength = 50;

    /// <summary>Creates an active user, e.g. for sample data.</summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public User(string? name, UserRole role, string? email, string? phone, string? team)
        : this(ValidateOrThrow(name, role, email, phone, team))
    {
    }

    private User(ValidDetails details)
    {
        Id = Guid.NewGuid();
        Name = details.Name;
        Role = details.Role;
        Email = details.Email;
        Phone = details.Phone;
        Team = details.Team;
    }

    /// <summary>Used only when loading a saved user; its values come from storage.</summary>
    private User()
    {
        Name = null!;
        Version = null!;
    }

    public Guid Id { get; }

    public string Name { get; private set; }

    public UserRole Role { get; private set; }

    /// <summary>Their email address, unique among users, or null if not recorded.</summary>
    public string? Email { get; private set; }

    /// <summary>A phone number or extension, as people write it, e.g. "x214", or null.</summary>
    public string? Phone { get; private set; }

    /// <summary>Their team or shift, e.g. "Day shift", or null.</summary>
    public string? Team { get; private set; }

    /// <summary>When they were deactivated, or null while active.</summary>
    public DateTimeOffset? DeactivatedAt { get; private set; }

    public UserStatus Status => DeactivatedAt is null ? UserStatus.Active : UserStatus.Deactivated;

    /// <summary>When they were last given access (a new setup link), or null while they have none.</summary>
    public DateTimeOffset? AccessGivenAt { get; private set; }

    /// <summary>When they chose their password with their setup link, or null until they do.</summary>
    public DateTimeOffset? AccessSetUpAt { get; private set; }

    public UserAccess Access => AccessGivenAt is null ? UserAccess.None
        : AccessSetUpAt is null ? UserAccess.Pending
        : UserAccess.Active;

    /// <summary>Whether they may sign in now: active, with access set up.</summary>
    public bool CanSignIn => Status == UserStatus.Active && Access == UserAccess.Active;

    /// <summary>
    /// Changes every time the user is saved. A client sends back the version it read, so an edit made
    /// to an out-of-date copy is refused instead of silently overwriting someone else's changes.
    /// </summary>
    public byte[] Version { get; private set; } = [];

    /// <summary>Creates an active user, checking every rule, including that no other user has the email.</summary>
    /// <remarks>Doesn't add the user to <paramref name="users"/>; the caller does, then saves.</remarks>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public static async Task<User> CreateAsync(
        IUserRepository users,
        string? name,
        UserRole? role,
        string? email,
        string? phone,
        string? team,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(users);

        var errors = new ValidationErrors();
        var details = Validate(errors, name, role, email, phone, team);
        if (IsWellFormedEmail(details.Email) && await users.EmailExistsAsync(details.Email!, excludingId: null, cancellationToken))
        {
            errors.Add(nameof(email), $"{details.Email} is already used by another user.");
        }

        errors.ThrowIfAny();
        return new User(details);
    }

    /// <summary>
    /// Corrects the user's details with the same rules as <see cref="CreateAsync"/>; the email may stay
    /// theirs but can't be another user's. Nothing changes if a value is refused.
    /// </summary>
    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    public async Task UpdateDetailsAsync(
        IUserRepository users,
        string? name,
        UserRole? role,
        string? email,
        string? phone,
        string? team,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(users);

        var errors = new ValidationErrors();
        var details = Validate(errors, name, role, email, phone, team);
        // Their own email, even in other letters, needs no lookup.
        var emailChanged = !string.Equals(details.Email, Email, StringComparison.OrdinalIgnoreCase);
        if (emailChanged && IsWellFormedEmail(details.Email)
            && await users.EmailExistsAsync(details.Email!, excludingId: Id, cancellationToken))
        {
            errors.Add(nameof(email), $"{details.Email} is already used by another user.");
        }

        if (details.Email is null && Access != UserAccess.None)
        {
            errors.Add(nameof(email), "Email is required while they have access: it's what they sign in with.");
        }

        errors.ThrowIfAny();

        Name = details.Name;
        Role = details.Role;
        Email = details.Email;
        Phone = details.Phone;
        Team = details.Team;
    }

    /// <summary>
    /// Marks the user as gone: they stay on the requests they reported or worked on, but can't be chosen
    /// for new ones.
    /// </summary>
    /// <exception cref="ConflictException">The user is already deactivated.</exception>
    public void Deactivate(DateTimeOffset now)
    {
        if (Status == UserStatus.Deactivated)
        {
            throw new ConflictException("User can't be deactivated", $"{Name} is already deactivated.");
        }

        DeactivatedAt = now;
        // Someone who leaves can't sign in any more; access is given again only on purpose.
        AccessGivenAt = null;
        AccessSetUpAt = null;
    }

    /// <summary>Makes a deactivated user active again, so new requests can choose them.</summary>
    /// <exception cref="ConflictException">The user is already active.</exception>
    public void Reactivate()
    {
        if (Status == UserStatus.Active)
        {
            throw new ConflictException("User can't be reactivated", $"{Name} is already active.");
        }

        DeactivatedAt = null;
    }

    /// <summary>
    /// Lets the user sign in once they choose a password with the setup link the caller makes now. Giving
    /// access again, e.g. when someone forgot their password, starts over: they need the new link.
    /// </summary>
    /// <exception cref="ConflictException">The user is deactivated, or has no email to sign in with.</exception>
    public void GiveAccess(DateTimeOffset now)
    {
        if (Status == UserStatus.Deactivated)
        {
            throw new ConflictException("Access can't be given", $"{Name} is deactivated. Reactivate them first.");
        }

        if (Email is null)
        {
            throw new ConflictException(
                "Access can't be given", $"{Name} has no email. Add one first: it's what they sign in with.");
        }

        AccessGivenAt = now;
        AccessSetUpAt = null;
    }

    /// <summary>Records that they chose their password with their setup link, so they can sign in.</summary>
    /// <exception cref="ConflictException">They have no access, e.g. it was removed after the link was made.</exception>
    public void CompleteAccessSetup(DateTimeOffset now)
    {
        if (Access == UserAccess.None || Status == UserStatus.Deactivated)
        {
            throw new ConflictException("Access can't be set up", $"{Name} doesn't have access to Sarcio.");
        }

        AccessSetUpAt = now;
    }

    /// <summary>Stops the user from signing in; they stay a user, on their requests.</summary>
    /// <exception cref="ConflictException">They have no access.</exception>
    public void RemoveAccess()
    {
        if (Access == UserAccess.None)
        {
            throw new ConflictException("Access can't be removed", $"{Name} doesn't have access to Sarcio.");
        }

        AccessGivenAt = null;
        AccessSetUpAt = null;
    }

    /// <summary>
    /// Refuses to delete a user that requests name, as reporter or technician, so the history keeps
    /// who did what. Someone no request names can go.
    /// </summary>
    /// <param name="requestCount">How many requests, open or finished, name them.</param>
    /// <exception cref="ConflictException">Some request names them.</exception>
    public void EnsureCanBeDeleted(int requestCount)
    {
        if (requestCount > 0)
        {
            throw new ConflictException(
                "User can't be deleted",
                $"{Name} is on {Plural.Of(requestCount, "request")}. Deactivate them instead.",
                code: ConflictException.InUseCode);
        }
    }

    /// <exception cref="DomainValidationException">A value breaks a rule.</exception>
    private static ValidDetails ValidateOrThrow(string? name, UserRole? role, string? email, string? phone, string? team)
    {
        var errors = new ValidationErrors();
        var details = Validate(errors, name, role, email, phone, team);
        errors.ThrowIfAny();
        return details;
    }

    /// <summary>Checks every value, trimming text; blank optional text becomes null.</summary>
    private static ValidDetails Validate(
        ValidationErrors errors, string? name, UserRole? role, string? email, string? phone, string? team)
    {
        var details = new ValidDetails(
            errors.Required(name, NameMaxLength, "Name"),
            role ?? default,
            errors.Optional(email, EmailMaxLength, "Email"),
            errors.Optional(phone, PhoneMaxLength, "Phone"),
            errors.Optional(team, TeamMaxLength, "Team"));
        errors.Defined(role, "Choose a role.");
        if (details.Email is { Length: <= EmailMaxLength } && !IsWellFormedEmail(details.Email))
        {
            errors.Add(nameof(email), "Enter an email like name@example.com.");
        }

        return details;
    }

    /// <summary>Whether the email is within the limit and looks like one.</summary>
    private static bool IsWellFormedEmail(string? email) =>
        email is { Length: <= EmailMaxLength } && EmailPattern().IsMatch(email);

    /// <summary>
    /// A name of letters, digits and the usual symbols, with single dots between parts, then a domain of
    /// letters, digits and inner hyphens, ending in a top-level domain of two letters or more. Keep in step
    /// with <c>emailPattern</c> in the web's users/rules.ts.
    /// </summary>
    [GeneratedRegex(
        @"^[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@([A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,}$")]
    private static partial Regex EmailPattern();

    /// <summary>Values that passed <see cref="Validate"/>, trimmed and ready to store.</summary>
    private sealed record ValidDetails(string Name, UserRole Role, string? Email, string? Phone, string? Team);
}
