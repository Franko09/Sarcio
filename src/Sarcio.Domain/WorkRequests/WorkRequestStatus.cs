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
