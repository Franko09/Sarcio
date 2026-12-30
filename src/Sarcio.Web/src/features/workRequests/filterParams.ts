import { readList, sameMembers } from '../../lib/composables/useUrlFilters';
import type { FilterParams } from '../../lib/composables/useUrlFilters';
import { defaultFilters } from './filters';
import type { RequestFilters } from './filters';
import { priorities, statuses } from './types';

// Query string names, e.g. ?q=press&status=Reported,Assigned&priority=High&overdue=1&asset=PRS-03&reportedBy=<user id>&assignedTo=<user id>
const keys = {
  search: 'q',
  statuses: 'status',
  priorities: 'priority',
  overdueOnly: 'overdue',
  assetTag: 'asset',
  reportedById: 'reportedBy',
  assignedToId: 'assignedTo',
} as const;

/** The request list filters in the query string. Anything missing takes its default. */
export const requestFilterParams: FilterParams<RequestFilters> = {
  read: (params) => ({
    search: params.get(keys.search) ?? defaultFilters.search,
    statuses: readList(params, keys.statuses, statuses, defaultFilters.statuses),
    priorities: readList(params, keys.priorities, priorities, defaultFilters.priorities),
    overdueOnly: params.get(keys.overdueOnly) === '1',
    // Tags are stored in upper case; a typed link may not be.
    assetTag: params.get(keys.assetTag)?.trim().toUpperCase() ?? defaultFilters.assetTag,
    // Ids are compared as the API writes them, in lower case.
    reportedById: params.get(keys.reportedById)?.trim().toLowerCase() ?? defaultFilters.reportedById,
    assignedToId: params.get(keys.assignedToId)?.trim().toLowerCase() ?? defaultFilters.assignedToId,
  }),
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    if (!sameMembers(filters.priorities, defaultFilters.priorities))
      params.set(keys.priorities, filters.priorities.join(','));
    if (filters.overdueOnly) params.set(keys.overdueOnly, '1');
    if (filters.assetTag) params.set(keys.assetTag, filters.assetTag);
    if (filters.reportedById) params.set(keys.reportedById, filters.reportedById);
    if (filters.assignedToId) params.set(keys.assignedToId, filters.assignedToId);
    return params;
  },
};

/** The request list showing every request of one piece of equipment, whatever its status. */
export function requestsOfAssetUrl(assetTag: string): string {
  return allRequestsUrl({ assetTag });
}

/** The request list showing every request one user reported, whatever its status. */
export function requestsReportedByUrl(userId: string): string {
  return allRequestsUrl({ reportedById: userId });
}

/** The request list showing every request assigned to one technician, whatever its status. */
export function requestsAssignedToUrl(userId: string): string {
  return allRequestsUrl({ assignedToId: userId });
}

function allRequestsUrl(filters: Partial<RequestFilters>): string {
  return `/requests?${requestFilterParams.write({ ...defaultFilters, statuses: [...statuses], ...filters })}`;
}
