import { getJson, postJson, putJson } from '../../lib/api';
import type { WorkRequestValues, WorkRequest, WorkRequestDetails } from './types';

/** Loads every work request from the API. */
export function fetchRequests(signal?: AbortSignal): Promise<WorkRequest[]> {
  return getJson<WorkRequest[]>('/api/requests', signal);
}

/** Loads one work request by its number, e.g. "WR-1042". Fails with a 404 ApiError if there is none. */
export function fetchRequest(number: string, signal?: AbortSignal): Promise<WorkRequest> {
  return getJson<WorkRequest>(`/api/requests/${encodeURIComponent(number)}`, signal);
}

/** Creates a request for broken equipment and returns it. Fails with a 400 ApiError holding per-field errors. */
export function createRequest(request: WorkRequestValues, signal?: AbortSignal): Promise<WorkRequest> {
  return postJson<WorkRequest>('/api/requests', request, signal);
}

/**
 * Saves corrected details. `version` is the one the details were edited from; if someone else saved
 * since, it fails with a 409 ApiError whose code is "concurrency".
 */
export function updateRequest(
  number: string,
  details: WorkRequestDetails,
  version: string,
  signal?: AbortSignal,
): Promise<WorkRequest> {
  return putJson<WorkRequest>(`/api/requests/${encodeURIComponent(number)}`, { ...details, version }, signal);
}

/**
 * Cancels a request with a reason and returns it, now Cancelled. Fails with a 400 ApiError if the reason
 * is missing, or a 409 if it is no longer open or someone else saved since `version` (code "concurrency").
 */
export function cancelRequest(
  number: string,
  reason: string,
  version: string,
  signal?: AbortSignal,
): Promise<WorkRequest> {
  return postJson<WorkRequest>(`/api/requests/${encodeURIComponent(number)}/cancel`, { reason, version }, signal);
}
