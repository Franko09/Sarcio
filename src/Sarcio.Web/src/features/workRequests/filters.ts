import { allOf, matchesSearch } from '../../lib/predicates';
import type { Predicate } from '../../lib/predicates';
import { priorities, statuses } from './types';
import type { Priority, WorkRequest, WorkRequestStatus } from './types';

/** What the supervisor has narrowed the request list down to. */
export interface RequestFilters {
  /** Matched against number, title and machine, ignoring case. */
  search: string;
  /** Statuses to show. */
  statuses: WorkRequestStatus[];
  /** Priorities to show. */
  priorities: Priority[];
  overdueOnly: boolean;
}

/** The default view: every request except Closed and Cancelled ones. */
export const defaultFilters: RequestFilters = {
  search: '',
  statuses: statuses.filter((status) => status !== 'Closed' && status !== 'Cancelled'),
  priorities: [...priorities],
  overdueOnly: false,
};

/** One test for the given filters: a request is shown when it passes every filter. */
export function createRequestPredicate(filters: RequestFilters): Predicate<WorkRequest> {
  return allOf<WorkRequest>([
    (request) => filters.statuses.includes(request.status),
    (request) => filters.priorities.includes(request.priority),
    (request) => !filters.overdueOnly || request.isOverdue,
    matchesSearch(filters.search, (request) => [request.number, request.title, request.machine]),
  ]);
}
