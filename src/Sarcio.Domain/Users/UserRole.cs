namespace Sarcio.Domain.Users;

/// <summary>
/// What a user does, which decides what they can be given, e.g. only technicians are assigned repairs, and
/// only administrators manage who can sign in.
/// </summary>
public enum UserRole
{
    Operator,
    Technician,
    Supervisor,
    Administrator,
}
