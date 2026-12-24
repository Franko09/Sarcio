import type { WorkRequestStatus } from './types';

/** Display text for each status. */
export const statusLabels: Record<WorkRequestStatus, string> = {
  Reported: 'Reported',
  Assigned: 'Assigned',
  InProgress: 'In progress',
  WaitingForParts: 'Waiting for parts',
  Done: 'Done',
  Closed: 'Closed',
  Cancelled: 'Cancelled',
};
