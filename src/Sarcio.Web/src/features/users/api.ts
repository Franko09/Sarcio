import { getJson, postJson } from '../../lib/api';
import type { User, UserValues } from './types';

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

/** Adds a user. Fails with a 400 ApiError holding per-field errors, e.g. an email already used. */
export function createUser(user: UserValues, signal?: AbortSignal): Promise<User> {
  return postJson<User>('/api/users', { ...user, role: user.role || null }, signal);
}
