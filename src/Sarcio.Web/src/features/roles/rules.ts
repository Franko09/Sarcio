import type { FieldErrors } from '../../lib/api';
import { required, tooLong, withoutPasses } from '../../lib/validation';
import type { Permission, PermissionInfo, RoleValues } from './types';

/** Length limits for role text. Keep in step with the constants in Role.cs. */
export const roleLimits = { name: 50, description: 200 } as const;

/** Checks the role form with the same messages as the API. Whether the name is free is the API's to say. */
export function validateRole(role: RoleValues): FieldErrors {
  return withoutPasses({
    name: required(role.name, roleLimits.name, 'Name'),
    description: tooLong(role.description, roleLimits.description, 'Description'),
  });
}

/**
 * Whether every one of `permissions` is among `held`: someone holding those may give them, give a role
 * that has only those, or change people who have it. Keep in step with Grants.cs.
 */
export function isWithin(permissions: readonly Permission[], held: readonly Permission[]): boolean {
  return permissions.every((permission) => held.includes(permission));
}

/** The catalogue grouped by area, keeping the catalogue's order of areas and of permissions in each. */
export function permissionAreas(
  catalogue: readonly PermissionInfo[],
): { area: string; permissions: PermissionInfo[] }[] {
  const areas = new Map<string, PermissionInfo[]>();
  for (const info of catalogue) {
    areas.set(info.area, [...(areas.get(info.area) ?? []), info]);
  }
  return [...areas].map(([area, infos]) => ({ area, permissions: infos }));
}

/** The permissions ticked after ticking or unticking one, in the catalogue's order. */
export function togglePermission(
  ticked: readonly Permission[],
  permission: Permission,
  on: boolean,
  catalogue: readonly PermissionInfo[],
): Permission[] {
  const next = on ? [...ticked, permission] : ticked.filter((p) => p !== permission);
  return catalogue.map((info) => info.permission).filter((p) => next.includes(p));
}
