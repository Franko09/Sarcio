namespace Sarcio.Domain.Users;

/// <summary>Whether a user can sign in to Sarcio.</summary>
public enum UserAccess
{
    /// <summary>They can't sign in.</summary>
    None,

    /// <summary>They were given access but haven't chosen their password with their setup link yet.</summary>
    Pending,

    /// <summary>They chose their password and can sign in.</summary>
    Active,
}
