import type { WorkRequest } from './types';

/** Loads every work request from the API. */
export async function fetchRequests(signal?: AbortSignal): Promise<WorkRequest[]> {
  const response = await fetch('/api/requests', { signal });
  if (!response.ok) {
    throw new Error(`The server answered ${response.status} ${response.statusText}.`);
  }
  return (await response.json()) as WorkRequest[];
}
