import { toValue } from 'vue';
import type { MaybeRefOrGetter } from 'vue';
import { useAsync } from '../../lib/composables/useAsync';
import { fetchUsers, fetchUser } from './api';

/** Loads all the users, with a way to try again after a failure. */
export function useUsers() {
  return useAsync(fetchUsers);
}

/** Loads one user by id, again whenever it changes. */
export function useUser(id: MaybeRefOrGetter<string>) {
  return useAsync(
    (signal) => fetchUser(toValue(id), signal),
    () => toValue(id),
  );
}
