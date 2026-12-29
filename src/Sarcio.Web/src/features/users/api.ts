import { getJson, postJson, putJson } from '../../lib/api';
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
  return postJson<User>('/api/users', toBody(user), signal);
}

/**
 * Saves corrected details. Fails with a 400 ApiError holding per-field errors, or a 409 with code
 * "concurrency" when someone else saved the user after `version`.
 */
export function updateUser(id: string, user: UserValues, version: string, signal?: AbortSignal): Promise<User> {
  return putJson<User>(userUrl(id), { ...toBody(user), version }, signal);
}

/** The form's values as the API takes them: no role chosen is null. */
function toBody(user: UserValues) {
  return { ...user, role: user.role || null };
}
