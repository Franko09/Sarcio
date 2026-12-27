import { defaultFilters } from './filters';
import type { RequestFilters } from './filters';
import { priorities, statuses } from './types';

// Query string names, e.g. ?q=press&status=Reported,Assigned&priority=High&overdue=1
const keys = { search: 'q', statuses: 'status', priorities: 'priority', overdueOnly: 'overdue' } as const;

function readList<V extends string>(params: URLSearchParams, key: string, allowed: readonly V[], fallback: V[]): V[] {
  const value = params.get(key);
  if (value === null) return fallback;
  const listed = value.split(',');
  // Unknown values are ignored, and the list keeps the usual order.
  return allowed.filter((item) => listed.includes(item));
}

function sameMembers(a: readonly string[], b: readonly string[]): boolean {
  return a.length === b.length && a.every((item) => b.includes(item));
}

/** Reads filters from the query string. Anything missing takes its default. */
export function filtersFromParams(params: URLSearchParams): RequestFilters {
  return {
    search: params.get(keys.search) ?? defaultFilters.search,
    statuses: readList(params, keys.statuses, statuses, defaultFilters.statuses),
    priorities: readList(params, keys.priorities, priorities, defaultFilters.priorities),
    overdueOnly: params.get(keys.overdueOnly) === '1',
  };
}

/** Writes filters to a query string, leaving out what matches the default to keep links short. */
export function filtersToParams(filters: RequestFilters): URLSearchParams {
  const params = new URLSearchParams();
  if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
  if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
  if (!sameMembers(filters.priorities, defaultFilters.priorities)) params.set(keys.priorities, filters.priorities.join(','));
  if (filters.overdueOnly) params.set(keys.overdueOnly, '1');
  return params;
}
