import { getJson } from '../../lib/api';
import type { WorkRequest } from './types';

/** Loads every work request from the API. */
export function fetchRequests(signal?: AbortSignal): Promise<WorkRequest[]> {
  return getJson<WorkRequest[]>('/api/requests', signal);
}

/** Loads one work request by its number, e.g. "WR-1042". Fails with a 404 ApiError if there is none. */
export function fetchRequest(number: string, signal?: AbortSignal): Promise<WorkRequest> {
  return getJson<WorkRequest>(`/api/requests/${encodeURIComponent(number)}`, signal);
}
