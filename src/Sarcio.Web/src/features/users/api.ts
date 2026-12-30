import { deleteJson, getJson, postJson, putJson } from '../../lib/api';
import type { User, UserValues } from './types';

/** Loads all the users from the API, sorted by name. */
export function fetchUsers(signal?: AbortSignal): Promise<User[]> {
  return getJson<User[]>('/api/users', signal);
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

/** Takes someone out of the pickers and returns them. Fails with a 409 ApiError if already deactivated or `version` is out of date. */
export function deactivateUser(id: string, version: string, signal?: AbortSignal): Promise<User> {
  return postJson<User>(`${userUrl(id)}/deactivate`, { version }, signal);
}

/** Makes a deactivated user active again and returns them. Fails with a 409 ApiError if active or `version` is out of date. */
export function reactivateUser(id: string, version: string, signal?: AbortSignal): Promise<User> {
  return postJson<User>(`${userUrl(id)}/reactivate`, { version }, signal);
}

/** A user just given access, and the path of the setup link to send them, e.g. "/setup?user=…&token=…". */
export interface AccessGiven {
  user: User;
  setupPath: string;
}

/**
 * Gives access (needs the ManageAccess permission): makes a one-time setup link, valid 48 hours, replacing any older one
 * and ending their sessions. Fails with a 409 ApiError for a deactivated user, one without an email, or an
 * out-of-date `version`.
 */
export function giveUserAccess(id: string, version: string, signal?: AbortSignal): Promise<AccessGiven> {
  return postJson<AccessGiven>(`${userUrl(id)}/give-access`, { version }, signal);
}

/** Stops the user from signing in (needs the ManageAccess permission). Fails with a 409 ApiError if they have no access or `version` is out of date. */
export function removeUserAccess(id: string, version: string, signal?: AbortSignal): Promise<User> {
  return postJson<User>(`${userUrl(id)}/remove-access`, { version }, signal);
}

/** Turns off the user's MFA, e.g. after they lost their phone (needs the ManageAccess permission). */
export function resetUserMfa(id: string, signal?: AbortSignal): Promise<User> {
  return postJson<User>(`${userUrl(id)}/reset-mfa`, {}, signal);
}

/** Deletes a user no request names. Fails with a 409 ApiError ("Deactivate them instead") when requests name them. */
export function deleteUser(id: string, version: string, signal?: AbortSignal): Promise<void> {
  return deleteJson(userUrl(id), { version }, signal);
}

/** The API address of one user. */
const userUrl = (id: string) => `/api/users/${encodeURIComponent(id)}`;

/** The form's values as the API takes them: no role chosen is null. */
function toBody(user: UserValues) {
  return { ...user, roleId: user.roleId || null };
}
