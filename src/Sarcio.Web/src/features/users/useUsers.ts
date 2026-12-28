import { useAsync } from '../../lib/useAsync';
import { fetchUsers } from './api';

/** Loads all the users, with a way to try again after a failure. */
export function useUsers() {
  return useAsync(fetchUsers);
}
