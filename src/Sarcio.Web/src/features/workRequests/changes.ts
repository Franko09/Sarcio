import type { RequestChange, WorkRequest } from './types';

/** The message confirming a change made from the drawer, e.g. "WR-1042 assigned to Kevin Bouchard". */
export function changeMessage(request: WorkRequest, change: RequestChange): string {
  if (change === 'assigned' && request.assignedTo) return `${request.number} assigned to ${request.assignedTo.name}`;
  return `${request.number} ${change}`;
}
