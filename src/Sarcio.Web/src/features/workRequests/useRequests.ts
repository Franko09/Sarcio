import { useCallback } from 'react';
import { useAsync } from '../../lib/useAsync';
import { fetchRequest, fetchRequests } from './api';

/** Loads the work requests, with a way to try again after a failure. */
export function useRequests() {
  return useAsync(fetchRequests);
}

/** Loads one work request by its number, again whenever the number changes. */
export function useRequest(number: string) {
  return useAsync(useCallback((signal: AbortSignal) => fetchRequest(number, signal), [number]));
}
