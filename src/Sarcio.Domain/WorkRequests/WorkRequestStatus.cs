namespace Sarcio.Domain.WorkRequests;

/// <summary>Where a work request is in its life.</summary>
public enum WorkRequestStatus
{
    Reported,
    Assigned,
    InProgress,
    WaitingForParts,
    Done,
    Closed,
    Cancelled,
}

public static class WorkRequestStatusExtensions
{
    /// <summary>Whether the repair is still to be done: not Done, Closed or Cancelled.</summary>
    public static bool IsOpen(this WorkRequestStatus status) =>
        status is not (WorkRequestStatus.Done or WorkRequestStatus.Closed or WorkRequestStatus.Cancelled);
}
