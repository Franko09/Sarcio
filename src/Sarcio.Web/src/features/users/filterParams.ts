import { readTexts, writeTexts } from '../../lib/textFilters';
import { readList, sameMembers } from '../../lib/composables/useUrlFilters';
import type { FilterParams } from '../../lib/composables/useUrlFilters';
import { defaultFilters } from './filters';
import type { UserFilters } from './filters';
import { userRoles, userStatuses } from './types';

// Query string names, e.g. ?q=julie&role=Technician&team=Maintenance&team=Day+shift&status=Active,Deactivated
const keys = { search: 'q', roles: 'role', teams: 'team', statuses: 'status' } as const;

/** The user list filters in the query string. Anything missing takes its default. */
export const userFilterParams: FilterParams<UserFilters> = {
  read: (params) => ({
    search: params.get(keys.search) ?? defaultFilters.search,
    roles: readList(params, keys.roles, userRoles, defaultFilters.roles),
    teams: readTexts(params, keys.teams),
    statuses: readList(params, keys.statuses, userStatuses, defaultFilters.statuses),
  }),
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    if (!sameMembers(filters.roles, defaultFilters.roles)) params.set(keys.roles, filters.roles.join(','));
    writeTexts(params, keys.teams, filters.teams);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    return params;
  },
};
