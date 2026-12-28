namespace Sarcio.Domain.Users;

/// <summary>Whether a user is still around. A deactivated user keeps their name on past requests but can't be chosen for new ones.</summary>
public enum UserStatus
{
    Active,
    Deactivated,
}
