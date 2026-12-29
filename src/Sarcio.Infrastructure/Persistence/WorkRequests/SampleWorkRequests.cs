using Sarcio.Domain.Assets;
using Sarcio.Domain.Users;
using Sarcio.Domain.WorkRequests;
using static Sarcio.Domain.WorkRequests.Priority;
using static Sarcio.Domain.WorkRequests.WorkRequestStatus;

namespace Sarcio.Infrastructure.Persistence.WorkRequests;

/// <summary>
/// Sample requests for development, covering every status and priority, reported relative to now and
/// linked to the <see cref="Assets.SampleAssets"/> and <see cref="Users.SampleUsers"/> by name.
/// </summary>
internal static class SampleWorkRequests
{
    private const string SampleCancellationReason = "Not a fault on this line: the squeak came from line 3's conveyor.";

    private static readonly Sample[] Samples =
    [
        new("Hydraulic leak under the ram", "Press 3", "Oil pooling under the ram after each stroke. Line stopped, area roped off.", Critical, InProgress, "Marc Tremblay", "Julie Gagnon", 2),
        new("Conveyor belt slipping at the infeed", "Conveyor A", "Belt slips under full load; parts pile up at the infeed. Tension looks low.", High, Assigned, "Sophie Roy", "Kevin Bouchard", 5),
        new("Spindle making grinding noise", "CNC Lathe 2", "Grinding noise above 2000 rpm, gets worse as the machine warms up.", High, Reported, "Luc Pelletier", null, 1),
        new("Emergency stop button stuck", "Press 1", "E-stop stays pressed in and has to be pulled out by hand.", Critical, Done, "Marc Tremblay", "Julie Gagnon", 30),
        new("Coolant pump not starting", "CNC Mill 1", "Pump hums but doesn't turn. Breaker is fine.", Normal, WaitingForParts, "Nadia Côté", "Kevin Bouchard", 50),
        new("Air compressor pressure drops", "Compressor 2", "Pressure falls from 110 to 80 psi within minutes of the shift starting.", High, InProgress, "Éric Lavoie", "Simon Fortin", 20),
        new("Label printer misaligned", "Packaging Line", "Labels print about 5 mm too far left.", Low, Reported, "Sophie Roy", null, 26),
        new("Weld spatter on fixture clamps", "Welding Cell 4", "Spatter build-up stops the clamps from closing fully.", Normal, Assigned, "Luc Pelletier", "Simon Fortin", 40),
        new("Overhead light flickering", "Assembly Bay", "Second row of lights flickers near station 6.", Low, Closed, "Nadia Côté", "Kevin Bouchard", 200),
        new("Robot arm stops mid-cycle", "Robot Cell 1", "Arm stops at random with a servo fault; reset gets it going for about 10 minutes.", Critical, Reported, "Éric Lavoie", null, 6),
        new("Oil level warning on gearbox", "Conveyor B", "Low-oil light on, no visible leak.", Normal, InProgress, "Sophie Roy", "Julie Gagnon", 60),
        new("Door interlock sensor faulty", "CNC Mill 2", "Machine won't start with the door closed; sensor light flickers.", High, WaitingForParts, "Marc Tremblay", "Simon Fortin", 30),
        new("Squeaking roller on line 2", "Packaging Line", "Squeak from the third roller. Turned out to be the next line over.", Low, Cancelled, "Luc Pelletier", null, 150),
        new("Temperature controller error E04", "Oven 1", "Controller shows E04 and the oven won't heat past 150 °C.", High, Done, "Nadia Côté", "Kevin Bouchard", 70),
        new("Chuck jaws worn", "CNC Lathe 1", "Parts slip in the chuck; jaws are visibly worn.", Normal, Reported, "Éric Lavoie", null, 10),
        new("Forklift charger not charging", "Shipping Dock", "Charger display stays blank when plugged in.", Normal, Closed, "Sophie Roy", "Simon Fortin", 300),
        new("Vacuum gripper losing parts", "Robot Cell 2", "Gripper drops about one part in twenty during the move.", High, Assigned, "Marc Tremblay", "Julie Gagnon", 3),
        new("Guard panel bolt missing", "Press 2", "Lower guard panel is missing a bolt and rattles.", Low, Done, "Luc Pelletier", "Kevin Bouchard", 90),
        new("Exhaust fan vibration", "Paint Booth", "Fan shakes noticeably at full speed.", Normal, InProgress, "Nadia Côté", "Simon Fortin", 100),
        new("Scale reading off by 2 kg", "Shipping Dock", "Scale reads 2 kg heavy against the test weight.", Low, Reported, "Éric Lavoie", null, 130),
    ];

    /// <param name="assets">The equipment to link to; a sample whose equipment isn't there is left out.</param>
    /// <param name="users">The people to link to; a sample whose reporter or technician isn't there is left out.</param>
    public static async Task<IReadOnlyList<WorkRequest>> CreateAsync(
        IWorkRequestNumberGenerator numbers,
        IReadOnlyList<Asset> assets,
        IReadOnlyList<User> users,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var assetsByName = assets.ToLookup(asset => asset.Name);
        var usersByName = users.ToLookup(user => user.Name);
        var requests = new List<WorkRequest>(Samples.Length);
        foreach (var sample in Samples)
        {
            if (assetsByName[sample.AssetName].FirstOrDefault() is not { } asset
                || usersByName[sample.ReportedBy].FirstOrDefault() is not { } reporter)
            {
                continue;
            }

            var technician = sample.AssignedTo is null ? null : usersByName[sample.AssignedTo].FirstOrDefault();
            if (sample.AssignedTo is not null && technician is null)
            {
                continue;
            }

            // A cancelled request starts open and is then cancelled, which records the reason and time.
            var reportedAt = now.AddHours(-sample.ReportedHoursAgo);
            var request = new WorkRequest(
                await numbers.NextAsync(cancellationToken),
                sample.Title, asset, sample.Description, sample.Priority,
                sample.Status == Cancelled ? Reported : sample.Status,
                reporter, technician, reportedAt);
            if (sample.Status == Cancelled)
            {
                request.Cancel(SampleCancellationReason, reportedAt.AddHours(3));
            }

            requests.Add(request);
        }

        return requests;
    }

    private sealed record Sample(
        string Title, string AssetName, string Description, Priority Priority, WorkRequestStatus Status,
        string ReportedBy, string? AssignedTo, int ReportedHoursAgo);
}
