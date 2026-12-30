import { getJson, postJson, putJson } from '../../lib/api';
import type { WorkRequest, WorkRequestValues } from './types';

/** Loads every work request from the API. */
export function fetchRequests(signal?: AbortSignal): Promise<WorkRequest[]> {
  return getJson<WorkRequest[]>('/api/requests', signal);
}

/** Loads one work request by its number, e.g. "WR-1042". Fails with a 404 ApiError if there is none. */
export function fetchRequest(number: string, signal?: AbortSignal): Promise<WorkRequest> {
  return getJson<WorkRequest>(requestUrl(number), signal);
}

/** Creates a request for broken equipment and returns it. Fails with a 400 ApiError holding per-field errors. */
export function createRequest(request: WorkRequestValues, signal?: AbortSignal): Promise<WorkRequest> {
  const { title, assetTag, priority, description, reportedById } = request;
  return postJson<WorkRequest>('/api/requests', { title, assetTag, priority, description, reportedById }, signal);
}

/**
 * Saves corrected details and reporter, and the technician when one is chosen ('' keeps it as it is). `version` is the
 * one the details were edited from; if someone else saved since, it fails with a 409 ApiError whose code
 * is "concurrency".
 */
export function updateRequest(
  number: string,
  request: WorkRequestValues,
  version: string,
  signal?: AbortSignal,
): Promise<WorkRequest> {
  const { title, assetTag, priority, description, reportedById, technicianId } = request;
  return putJson<WorkRequest>(
    requestUrl(number),
    { title, assetTag, priority, description, reportedById, technicianId: technicianId || null, version },
    signal,
  );
}

/**
 * Gives a request to a technician and returns it. Fails with a 400 ApiError holding a `technicianId` error
 * when they can't take it, or a 409 if it is no longer open or someone else saved since `version`.
 */
export function assignRequest(
  number: string,
  technicianId: string,
  version: string,
  signal?: AbortSignal,
): Promise<WorkRequest> {
  return postJson<WorkRequest>(`${requestUrl(number)}/assign`, { technicianId, version }, signal);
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
  return postJson<WorkRequest>(`${requestUrl(number)}/cancel`, { reason, version }, signal);
}

/** The API address of one request, by its number. */
const requestUrl = (number: string) => `/api/requests/${encodeURIComponent(number)}`;
