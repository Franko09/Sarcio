import { allOf, matchesSearch } from '../../lib/predicates';
import type { Predicate } from '../../lib/predicates';
import { priorities, statuses } from './types';
import type { Priority, RequestAsset, RequestUser, WorkRequest, WorkRequestStatus } from './types';

/** What the supervisor has narrowed the request list down to. */
export interface RequestFilters {
  /** Matched against number, title, asset tag and name, and the reporter's and technician's names, ignoring case. */
  search: string;
  /** Statuses to show. */
  statuses: WorkRequestStatus[];
  /** Priorities to show. */
  priorities: Priority[];
  overdueOnly: boolean;
  /** Only this equipment's requests, by asset tag; '' for all. */
  assetTag: string;
  /** Only the requests this user reported, by user id; '' for all. */
  reportedById: string;
}

/** The default view: every request except Closed and Cancelled ones. */
export const defaultFilters: RequestFilters = {
  search: '',
  statuses: statuses.filter((status) => status !== 'Closed' && status !== 'Cancelled'),
  priorities: [...priorities],
  overdueOnly: false,
  assetTag: '',
  reportedById: '',
};

/** One test for the given filters: a request is shown when it passes every filter. */
export function createRequestPredicate(filters: RequestFilters): Predicate<WorkRequest> {
  return allOf<WorkRequest>([
    (request) => filters.statuses.includes(request.status),
    (request) => filters.priorities.includes(request.priority),
    (request) => !filters.overdueOnly || request.isOverdue,
    (request) => !filters.assetTag || request.asset.assetTag === filters.assetTag,
    (request) => !filters.reportedById || request.reportedBy.id === filters.reportedById,
    matchesSearch(filters.search, (request) => [
      request.number,
      request.title,
      request.asset.assetTag,
      request.asset.name,
      request.reportedBy.name,
      request.assignedTo?.name ?? null,
    ]),
  ]);
}

/** The equipment the requests are about, each once, by tag: the choices for the asset filter. */
export function assetsOf(requests: readonly WorkRequest[]): RequestAsset[] {
  const byTag = new Map(requests.map((request) => [request.asset.assetTag, request.asset]));
  return [...byTag.values()].sort((a, b) => a.assetTag.localeCompare(b.assetTag));
}

/** The people who reported the requests, each once, by name: the choices for the "reported by" filter. */
export function reportersOf(requests: readonly WorkRequest[]): RequestUser[] {
  const byId = new Map(requests.map((request) => [request.reportedBy.id, request.reportedBy]));
  return [...byId.values()].sort((a, b) => a.name.localeCompare(b.name));
}
