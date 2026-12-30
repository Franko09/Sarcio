import type { User, UserValues } from './types';

/** The user form when adding: everything blank, no role chosen. */
export const emptyUserValues: UserValues = { name: '', roleId: '', email: '', phone: '', team: '' };

/** The user form when editing: the saved values, with blank text for what isn't recorded. */
export function valuesOf(user: User): UserValues {
  return {
    name: user.name,
    roleId: user.roleId,
    email: user.email ?? '',
    phone: user.phone ?? '',
    team: user.team ?? '',
  };
}
