import type { Role, RoleValues } from './types';

/** The role form when adding: blank, no permissions ticked. */
export const emptyRoleValues: RoleValues = { name: '', description: '', permissions: [] };

/** The role form when editing: the saved values, with blank text for no description. */
export function valuesOf(role: Role): RoleValues {
  return { name: role.name, description: role.description ?? '', permissions: [...role.permissions] };
}
