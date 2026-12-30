using Sarcio.Domain.Users;
using static Sarcio.Infrastructure.Persistence.Roles.SeededRoles;

namespace Sarcio.Infrastructure.Persistence.Users;

/// <summary>
/// Sample users for development: the people named in <see cref="WorkRequests.SampleWorkRequests"/>, with the
/// same names so requests can be linked to them later, and a supervisor.
/// </summary>
internal static class SampleUsers
{
    public static IReadOnlyList<User> Create() =>
    [
        new("Marc Tremblay", Operator, "marc.tremblay@sarcio.example", "x201", "Day shift"),
        new("Sophie Roy", Operator, "sophie.roy@sarcio.example", "x202", "Day shift"),
        new("Luc Pelletier", Operator, null, "x203", "Night shift"),
        new("Nadia Côté", Operator, "nadia.cote@sarcio.example", null, "Night shift"),
        new("Éric Lavoie", Operator, "eric.lavoie@sarcio.example", "x205", "Day shift"),
        new("Julie Gagnon", Technician, "julie.gagnon@sarcio.example", "x310", "Maintenance"),
        new("Kevin Bouchard", Technician, "kevin.bouchard@sarcio.example", "x311", "Maintenance"),
        new("Simon Fortin", Technician, "simon.fortin@sarcio.example", "514-555-0142", "Maintenance"),
        new("Isabelle Martin", Supervisor, "isabelle.martin@sarcio.example", "x100", null),
    ];
}
