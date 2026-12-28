import { useCallback } from 'react';
import { useAsync } from '../../lib/useAsync';
import { fetchUser, fetchUsers } from './api';

/** Loads all the users, with a way to try again after a failure. */
export function useUsers() {
  return useAsync(fetchUsers);
}

/** Loads one user by id, again whenever the id changes. */
export function useUser(id: string) {
  return useAsync(useCallback((signal: AbortSignal) => fetchUser(id, signal), [id]));
}
