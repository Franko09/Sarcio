namespace Sarcio.Domain.Users;

/// <summary>What a user does on the shop floor, which decides what they can be given, e.g. only technicians are assigned repairs.</summary>
public enum UserRole
{
    Operator,
    Technician,
    Supervisor,
}
