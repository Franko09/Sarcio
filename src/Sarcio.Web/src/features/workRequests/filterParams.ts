import { readList, sameMembers } from '../../lib/useUrlFilters';
import type { FilterParams } from '../../lib/useUrlFilters';
import { defaultFilters } from './filters';
import type { RequestFilters } from './filters';
import { priorities, statuses } from './types';

// Query string names, e.g. ?q=press&status=Reported,Assigned&priority=High&overdue=1
const keys = { search: 'q', statuses: 'status', priorities: 'priority', overdueOnly: 'overdue' } as const;

/** The request list filters in the query string. Anything missing takes its default. */
export const requestFilterParams: FilterParams<RequestFilters> = {
  read: (params) => ({
    search: params.get(keys.search) ?? defaultFilters.search,
    statuses: readList(params, keys.statuses, statuses, defaultFilters.statuses),
    priorities: readList(params, keys.priorities, priorities, defaultFilters.priorities),
    overdueOnly: params.get(keys.overdueOnly) === '1',
  }),
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    if (!sameMembers(filters.priorities, defaultFilters.priorities)) params.set(keys.priorities, filters.priorities.join(','));
    if (filters.overdueOnly) params.set(keys.overdueOnly, '1');
    return params;
  },
};
