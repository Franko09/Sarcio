import { getJson, postJson } from '../../lib/api';
import type { NewWorkRequest, WorkRequest } from './types';

/** Loads every work request from the API. */
export function fetchRequests(signal?: AbortSignal): Promise<WorkRequest[]> {
  return getJson<WorkRequest[]>('/api/requests', signal);
}

/** Loads one work request by its number, e.g. "WR-1042". Fails with a 404 ApiError if there is none. */
export function fetchRequest(number: string, signal?: AbortSignal): Promise<WorkRequest> {
  return getJson<WorkRequest>(`/api/requests/${encodeURIComponent(number)}`, signal);
}

/** Reports a broken machine and returns the new request. Fails with a 400 ApiError holding per-field errors. */
export function reportRequest(request: NewWorkRequest, signal?: AbortSignal): Promise<WorkRequest> {
  return postJson<WorkRequest>('/api/requests', request, signal);
}
