export const priorities = ['Low', 'Normal', 'High', 'Critical'] as const;
export type Priority = (typeof priorities)[number];

/** Priorities for pickers, most urgent first. */
export const prioritiesByUrgency: readonly Priority[] = [...priorities].reverse();

export const statuses = [
  'Reported',
  'Assigned',
  'InProgress',
  'WaitingForParts',
  'Done',
  'Closed',
  'Cancelled',
] as const;
export type WorkRequestStatus = (typeof statuses)[number];

/** A maintenance request: a broken machine reported on the shop floor. Matches the API's WorkRequestResponse. */
export interface WorkRequest {
  /** GUID. */
  id: string;
  /** Human-readable number, e.g. "WR-1042". */
  number: string;
  title: string;
  machine: string;
  /** What's wrong, in the reporter's words, or null if they gave none. */
  description: string | null;
  priority: Priority;
  status: WorkRequestStatus;
  reportedBy: string;
  /** The technician working on it, or null while unassigned. */
  assignedTo: string | null;
  /** ISO 8601 date and time. */
  reportedAt: string;
  /** ISO 8601 date and time, set from the priority when reported. */
  dueAt: string;
  /** Still open after its due date. Worked out by the API when the list is loaded. */
  isOverdue: boolean;
  /** Whether its details can still be changed: false once done, closed or cancelled. */
  isEditable: boolean;
  /** Whether it can be cancelled: false once done, closed or already cancelled. */
  canCancel: boolean;
  /** ISO 8601 date and time it was cancelled, or null if it wasn't. */
  cancelledAt: string | null;
  /** Why it was cancelled, or null if it wasn't. */
  cancellationReason: string | null;
  /** Opaque token sent back with changes, so the API can refuse a save over someone else's. */
  version: string;
}

/** How a request was changed from its drawer, e.g. for a "WR-1042 saved" message. */
export type RequestChange = 'saved' | 'cancelled';

/** The details a supervisor can correct. Matches the API's UpdateWorkRequest, without the version. */
export interface WorkRequestDetails {
  title: string;
  machine: string;
  priority: Priority;
  description: string;
}

/** What someone fills in to report a broken machine. Matches the API's ReportWorkRequest. */
export interface WorkRequestValues extends WorkRequestDetails {
  reportedBy: string;
}
