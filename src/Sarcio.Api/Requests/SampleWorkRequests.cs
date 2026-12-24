using Sarcio.Domain.WorkRequests;
using static Sarcio.Domain.WorkRequests.Priority;
using static Sarcio.Domain.WorkRequests.WorkRequestStatus;

namespace Sarcio.Api.Requests;

/// <summary>Sample requests covering every status and priority, reported relative to now.</summary>
internal static class SampleWorkRequests
{
    public static IReadOnlyList<WorkRequest> Create(DateTimeOffset now)
    {
        WorkRequest Request(
            int number, string title, string machine, Priority priority, WorkRequestStatus status,
            string reportedBy, string? assignedTo, int reportedHoursAgo) =>
            new(new WorkRequestNumber(number), title, machine, priority, status, reportedBy, assignedTo,
                now.AddHours(-reportedHoursAgo));

        return
        [
            Request(1001, "Hydraulic leak under the ram", "Press 3", Critical, InProgress, "Marc Tremblay", "Julie Gagnon", 2),
            Request(1002, "Conveyor belt slipping at the infeed", "Conveyor A", High, Assigned, "Sophie Roy", "Kevin Bouchard", 5),
            Request(1003, "Spindle making grinding noise", "CNC Lathe 2", High, Reported, "Luc Pelletier", null, 1),
            Request(1004, "Emergency stop button stuck", "Press 1", Critical, Done, "Marc Tremblay", "Julie Gagnon", 30),
            Request(1005, "Coolant pump not starting", "CNC Mill 1", Normal, WaitingForParts, "Nadia Côté", "Kevin Bouchard", 50),
            Request(1006, "Air compressor pressure drops", "Compressor 2", High, InProgress, "Éric Lavoie", "Simon Fortin", 20),
            Request(1007, "Label printer misaligned", "Packaging Line", Low, Reported, "Sophie Roy", null, 26),
            Request(1008, "Weld spatter on fixture clamps", "Welding Cell 4", Normal, Assigned, "Luc Pelletier", "Simon Fortin", 40),
            Request(1009, "Overhead light flickering", "Assembly Bay", Low, Closed, "Nadia Côté", "Kevin Bouchard", 200),
            Request(1010, "Robot arm stops mid-cycle", "Robot Cell 1", Critical, Reported, "Éric Lavoie", null, 6),
            Request(1011, "Oil level warning on gearbox", "Conveyor B", Normal, InProgress, "Sophie Roy", "Julie Gagnon", 60),
            Request(1012, "Door interlock sensor faulty", "CNC Mill 2", High, WaitingForParts, "Marc Tremblay", "Simon Fortin", 30),
            Request(1013, "Squeaking roller on line 2", "Packaging Line", Low, Cancelled, "Luc Pelletier", null, 150),
            Request(1014, "Temperature controller error E04", "Oven 1", High, Done, "Nadia Côté", "Kevin Bouchard", 70),
            Request(1015, "Chuck jaws worn", "CNC Lathe 1", Normal, Reported, "Éric Lavoie", null, 10),
            Request(1016, "Forklift charger not charging", "Shipping Dock", Normal, Closed, "Sophie Roy", "Simon Fortin", 300),
            Request(1017, "Vacuum gripper losing parts", "Robot Cell 2", High, Assigned, "Marc Tremblay", "Julie Gagnon", 3),
            Request(1018, "Guard panel bolt missing", "Press 2", Low, Done, "Luc Pelletier", "Kevin Bouchard", 90),
            Request(1019, "Exhaust fan vibration", "Paint Booth", Normal, InProgress, "Nadia Côté", "Simon Fortin", 100),
            Request(1020, "Scale reading off by 2 kg", "Shipping Dock", Low, Reported, "Éric Lavoie", null, 130),
        ];
    }
}
