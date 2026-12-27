import { describe, expect, it } from 'vitest';
import { createRequestPredicate, defaultFilters } from './filters';
import type { RequestFilters } from './filters';
import type { WorkRequest } from './types';

function request(overrides: Partial<WorkRequest> = {}): WorkRequest {
  return {
    id: '1',
    number: 'WR-1042',
    title: 'Hydraulic leak',
    machine: 'Press 3',
    description: null,
    priority: 'Normal',
    status: 'Reported',
    reportedBy: 'Dana',
    assignedTo: null,
    reportedAt: '2026-12-24T08:15:00Z',
    dueAt: '2026-12-27T08:15:00Z',
    isOverdue: false,
    isEditable: true,
    canCancel: true,
    cancelledAt: null,
    cancellationReason: null,
    version: 'AAAAAAAAB9E=',
    ...overrides,
  };
}

const shows = (filters: Partial<RequestFilters>, overrides: Partial<WorkRequest> = {}) =>
  createRequestPredicate({ ...defaultFilters, ...filters })(request(overrides));

describe('createRequestPredicate', () => {
  it('should hide closed and cancelled requests when filters are the default', () => {
    expect(shows({}, { status: 'WaitingForParts' })).toBe(true);
    expect(shows({}, { status: 'Done' })).toBe(true);
    expect(shows({}, { status: 'Closed' })).toBe(false);
    expect(shows({}, { status: 'Cancelled' })).toBe(false);
  });

  it('should show only chosen priorities when priorities are filtered', () => {
    expect(shows({ priorities: ['High', 'Critical'] }, { priority: 'High' })).toBe(true);
    expect(shows({ priorities: ['High', 'Critical'] }, { priority: 'Low' })).toBe(false);
    expect(shows({ priorities: [] })).toBe(false);
  });

  it('should show only overdue requests when overdue only is on', () => {
    expect(shows({ overdueOnly: true }, { isOverdue: true })).toBe(true);
    expect(shows({ overdueOnly: true }, { isOverdue: false })).toBe(false);
  });

  it.each([
    ['number', 'wr-1042'],
    ['title', 'LEAK'],
    ['machine', 'press 3'],
  ])('should match when the search is found in the %s, ignoring case', (_, search) => {
    expect(shows({ search })).toBe(true);
  });

  it('should ignore surrounding spaces when searching', () => {
    expect(shows({ search: '  leak  ' })).toBe(true);
  });

  it('should match every request when the search is blank', () => {
    expect(shows({ search: '   ' })).toBe(true);
  });

  it('should not match when the search is only in other fields', () => {
    expect(shows({ search: 'dana' })).toBe(false);
  });

  it('should hide the request when any filter fails', () => {
    expect(shows({ search: 'leak', overdueOnly: true }, { isOverdue: false })).toBe(false);
  });
});
