import { readTexts, writeTexts } from '../../lib/textFilters';
import { readList, sameMembers } from '../../lib/composables/useUrlFilters';
import type { FilterParams } from '../../lib/composables/useUrlFilters';
import { defaultFilters } from './filters';
import type { UserFilters } from './filters';
import { userStatuses } from './types';

// Query string names, e.g. ?q=julie&role=Technician&team=Maintenance&team=Day+shift&status=Active,Deactivated
// Roles are names, each its own parameter like teams, since a name can hold commas.
const keys = { search: 'q', roles: 'role', teams: 'team', statuses: 'status' } as const;

/** The user list filters in the query string. Anything missing takes its default. */
export const userFilterParams: FilterParams<UserFilters> = {
  read: (params) => ({
    search: params.get(keys.search) ?? defaultFilters.search,
    roles: readTexts(params, keys.roles),
    teams: readTexts(params, keys.teams),
    statuses: readList(params, keys.statuses, userStatuses, defaultFilters.statuses),
  }),
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    writeTexts(params, keys.roles, filters.roles);
    writeTexts(params, keys.teams, filters.teams);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    return params;
  },
};

/** The user list showing everyone, active or not, with this role, e.g. from a role's drawer. */
export function usersWithRoleUrl(roleName: string): string {
  const params = userFilterParams.write({ ...defaultFilters, roles: [roleName], statuses: [...userStatuses] });
  return `/users?${params.toString()}`;
}
