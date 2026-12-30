import { toValue } from 'vue';
import type { MaybeRefOrGetter } from 'vue';
import { useAsync } from '../../lib/composables/useAsync';
import { fetchPermissions, fetchRole, fetchRoles } from './api';

/** Loads all the roles, with a way to try again after a failure. */
export function useRoles() {
  return useAsync(fetchRoles);
}

/** Loads one role by id, again whenever it changes. */
export function useRole(id: MaybeRefOrGetter<string>) {
  return useAsync(
    (signal) => fetchRole(toValue(id), signal),
    () => toValue(id),
  );
}

/** Loads the permission catalogue. */
export function usePermissionCatalogue() {
  return useAsync(fetchPermissions);
}
