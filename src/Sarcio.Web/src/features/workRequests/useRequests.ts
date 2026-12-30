import { toValue } from 'vue';
import type { MaybeRefOrGetter } from 'vue';
import { useAsync } from '../../lib/composables/useAsync';
import { fetchRequests, fetchRequest } from './api';

/** Loads the work requests, with a way to try again after a failure. */
export function useRequests() {
  return useAsync(fetchRequests);
}

/** Loads one work request by its number, again whenever it changes. */
export function useRequest(number: MaybeRefOrGetter<string>) {
  return useAsync(
    (signal) => fetchRequest(toValue(number), signal),
    () => toValue(number),
  );
}
