import type { User } from './types';

/** What can be done to a user from their drawer, besides editing them. */
export type UserAction = 'deactivate' | 'reactivate' | 'delete';

/** How a user was changed, e.g. for a "Dana Roy deactivated" message. */
export type UserChange = 'saved' | 'deactivated' | 'reactivated';

/**
 * The actions offered for a user: Deactivate while active, Reactivate once deactivated, and Delete
 * only when no request names them, as reporter or technician (otherwise the history would lose them).
 */
export function userActions(user: Pick<User, 'status' | 'reported' | 'assigned'>): UserAction[] {
  const actions: UserAction[] = [user.status === 'Active' ? 'deactivate' : 'reactivate'];
  if (user.reported.total === 0 && user.assigned.total === 0) actions.push('delete');
  return actions;
}
