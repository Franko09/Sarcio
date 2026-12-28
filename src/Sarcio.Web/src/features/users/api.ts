import { getJson } from '../../lib/api';
import type { User } from './types';

/** Loads all the users from the API, sorted by name. */
export function fetchUsers(signal?: AbortSignal): Promise<User[]> {
  return getJson<User[]>('/api/users', signal);
}

/** The API address of one user. */
export function userUrl(id: string): string {
  return `/api/users/${encodeURIComponent(id)}`;
}

/** Loads one user by id. */
export function fetchUser(id: string, signal?: AbortSignal): Promise<User> {
  return getJson<User>(userUrl(id), signal);
}
