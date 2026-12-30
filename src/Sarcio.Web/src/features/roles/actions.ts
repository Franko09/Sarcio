import type { Role } from './types';

/** What can be done to a role from its drawer, besides editing it. */
export type RoleAction = 'delete';

/** Delete is offered only for a role nobody has, and never for the built-in Administrator role. */
export function roleActions(role: Pick<Role, 'isAdministrator' | 'userCount'>): RoleAction[] {
  return !role.isAdministrator && role.userCount === 0 ? ['delete'] : [];
}
