import { computed, shallowRef } from 'vue';
import { isUnauthorized } from '../../lib/api';
import { fetchCurrentUser } from './api';
import type { Permission } from '../roles/types';
import type { CurrentUser } from './types';

// One signed-in user for the whole app.
const current = shallowRef<CurrentUser>();
let loading: Promise<CurrentUser | undefined> | undefined;

const permissions = computed<readonly Permission[]>(() => current.value?.permissions ?? []);

/** Who is signed in, once known, and what their role allows. */
export function useCurrentUser() {
  return {
    currentUser: computed(() => current.value),
    permissions,
    /** Whether the signed-in user's role allows `permission`. */
    can: (permission: Permission) => permissions.value.includes(permission),
  };
}

/** Asks the API who is signed in, once; undefined when nobody is. Other failures are thrown. */
export function loadCurrentUser(): Promise<CurrentUser | undefined> {
  if (current.value) return Promise.resolve(current.value);
  loading ??= fetchCurrentUser()
    .then(
      (user) => (current.value = user),
      (error: unknown) => {
        if (isUnauthorized(error)) return undefined;
        throw error;
      },
    )
    .finally(() => (loading = undefined));
  return loading;
}

/** Asks the API again who is signed in, e.g. after turning on MFA their role required. */
export async function refreshCurrentUser(): Promise<void> {
  current.value = await fetchCurrentUser();
}

/** Records who just signed in. */
export function setCurrentUser(user: CurrentUser) {
  current.value = user;
}

/** Forgets the signed-in user, after signing out or when their session ended. */
export function clearCurrentUser() {
  current.value = undefined;
}
