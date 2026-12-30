import { deleteJson, getJson, postJson, putJson } from '../../lib/api';
import type { PermissionInfo, Role, RoleValues } from './types';

/** Loads all the roles, sorted by name, with how many users have each. */
export function fetchRoles(signal?: AbortSignal): Promise<Role[]> {
  return getJson<Role[]>('/api/roles', signal);
}

/** Loads one role by id. */
export function fetchRole(id: string, signal?: AbortSignal): Promise<Role> {
  return getJson<Role>(roleUrl(id), signal);
}

/** Loads the permission catalogue, by area. */
export function fetchPermissions(signal?: AbortSignal): Promise<PermissionInfo[]> {
  return getJson<PermissionInfo[]>('/api/roles/permissions', signal);
}

/**
 * Adds a role. Fails with a 400 ApiError holding per-field errors, e.g. a name already used, or a 403 when
 * it holds permissions the signed-in user doesn't have.
 */
export function createRole(role: RoleValues, signal?: AbortSignal): Promise<Role> {
  return postJson<Role>('/api/roles', role, signal);
}

/**
 * Saves a role's name, description and permissions. Fails with a 400 ApiError holding per-field errors, a 403
 * for permissions the signed-in user doesn't have, or a 409 with code "concurrency" when someone else saved it.
 */
export function updateRole(id: string, role: RoleValues, version: string, signal?: AbortSignal): Promise<Role> {
  return putJson<Role>(roleUrl(id), { ...role, version }, signal);
}

/** Deletes a role nobody has. Fails with a 409 ApiError for the Administrator role or a role people have. */
export function deleteRole(id: string, version: string, signal?: AbortSignal): Promise<void> {
  return deleteJson(roleUrl(id), { version }, signal);
}

/** The API address of one role. */
const roleUrl = (id: string) => `/api/roles/${encodeURIComponent(id)}`;
