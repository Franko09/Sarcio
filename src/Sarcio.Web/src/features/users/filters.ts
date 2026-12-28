import { allOf, matchesSearch } from '../../lib/predicates';
import type { Predicate } from '../../lib/predicates';
import { distinctTexts, matchesTexts } from '../../lib/textFilters';
import { userRoles } from './types';
import type { User, UserRole, UserStatus } from './types';

/** What the supervisor has narrowed the user list down to. */
export interface UserFilters {
  /** Matched against name, email, phone and team, ignoring case. */
  search: string;
  /** Roles to show. */
  roles: UserRole[];
  /** Teams to show, or null for every team (including users with none recorded). */
  teams: string[] | null;
  /** Statuses to show. */
  statuses: UserStatus[];
}

/** The default view: active users of every role and team. */
export const defaultFilters: UserFilters = {
  search: '',
  roles: [...userRoles],
  teams: null,
  statuses: ['Active'],
};

/** One test for the given filters: a user is shown when they pass every filter. */
export function createUserPredicate(filters: UserFilters): Predicate<User> {
  return allOf<User>([
    (user) => filters.roles.includes(user.role),
    (user) => filters.statuses.includes(user.status),
    (user) => matchesTexts(filters.teams, user.team),
    matchesSearch(filters.search, (user) => [user.name, user.email, user.phone, user.team]),
  ]);
}

/** The distinct teams recorded on the users, in alphabetical order. */
export function teamsOf(users: readonly User[]): string[] {
  return distinctTexts(users, (user) => user.team);
}
