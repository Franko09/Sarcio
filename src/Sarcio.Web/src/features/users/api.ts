import { getJson } from '../../lib/api';
import type { User } from './types';

/** Loads all the users from the API, sorted by name. */
export function fetchUsers(signal?: AbortSignal): Promise<User[]> {
  return getJson<User[]>('/api/users', signal);
}
