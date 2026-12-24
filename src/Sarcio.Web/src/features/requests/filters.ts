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

type RequestRule = (request: WorkRequest) => boolean;

/**
 * Builds one test for the given filters (Specification pattern): each filter is a small rule,
 * and a request is shown when it passes them all. Adding a filter means adding one rule.
 */
export function createRequestPredicate(filters: RequestFilters): RequestRule {
  const term = filters.search.trim().toLocaleLowerCase();

  const rules: RequestRule[] = [
    (request) => filters.statuses.includes(request.status),
    (request) => filters.priorities.includes(request.priority),
    (request) => !filters.overdueOnly || request.isOverdue,
    (request) =>
      term === '' ||
      [request.number, request.title, request.machine].some((text) =>
        text.toLocaleLowerCase().includes(term),
      ),
  ];

  return (request) => rules.every((rule) => rule(request));
}
