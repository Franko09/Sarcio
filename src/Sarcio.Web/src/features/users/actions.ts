import type { User } from './types';

/** What can be done to a user from their drawer, besides editing them. */
export type UserAction =
  | 'give-access'
  | 'new-setup-link'
  | 'reset-password'
  | 'reset-mfa'
  | 'remove-access'
  | 'deactivate'
  | 'reactivate'
  | 'delete';

/** The actions that make a setup link, which is then shown to copy. */
export const setupLinkActions: readonly UserAction[] = ['give-access', 'new-setup-link', 'reset-password'];

/** How a user was changed, e.g. for a "Dana Roy deactivated" message. */
export type UserChange =
  'saved' | 'deactivated' | 'reactivated' | 'given access' | 'removed from sign-in' | 'can set up MFA again';

/**
 * The actions offered for a user: first, for those who may manage access, who can sign in (Give access to an
 * active user with an email; a new link, or a password reset, and Remove access once given; Reset MFA for
 * someone who turned it on, e.g. after losing their phone); then, for those
 * who may manage users, Deactivate while active, Reactivate once deactivated, and Delete only when no request
 * names them, as reporter or technician (otherwise the history would lose them).
 */
export function userActions(
  user: Pick<User, 'status' | 'access' | 'hasMfa' | 'email' | 'reported' | 'assigned'>,
  { canManageUsers, canManageAccess }: { canManageUsers: boolean; canManageAccess: boolean },
): UserAction[] {
  const actions: UserAction[] = [];
  if (canManageAccess && user.status === 'Active') {
    if (user.access === 'None' && user.email) actions.push('give-access');
    if (user.access === 'Pending') actions.push('new-setup-link', 'remove-access');
    if (user.access === 'Active') actions.push('reset-password', 'remove-access');
  }
  if (canManageAccess && user.hasMfa) actions.push('reset-mfa');
  if (!canManageUsers) return actions;
  actions.push(user.status === 'Active' ? 'deactivate' : 'reactivate');
  if (user.reported.total === 0 && user.assigned.total === 0) actions.push('delete');
  return actions;
}
