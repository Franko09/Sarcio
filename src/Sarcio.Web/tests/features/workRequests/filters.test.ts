import { describe, expect, it } from 'vitest';
import {
  assetsOf,
  assigneesOf,
  createRequestPredicate,
  defaultFilters,
  reportersOf,
} from '../../../src/features/workRequests/filters';
import type { RequestFilters } from '../../../src/features/workRequests/filters';
import type { WorkRequest } from '../../../src/features/workRequests/types';

function request(overrides: Partial<WorkRequest> = {}): WorkRequest {
  return {
    id: '1',
    number: 'WR-1042',
    title: 'Hydraulic leak',
    asset: { assetTag: 'PRS-03', name: 'Press 3' },
    description: null,
    priority: 'Normal',
    status: 'Reported',
    reportedBy: { id: 'dana-id', name: 'Dana Roy' },
    assignedTo: null,
    reportedAt: '2026-12-24T08:15:00Z',
    dueAt: '2026-12-27T08:15:00Z',
    isOverdue: false,
    isEditable: true,
    canAssign: true,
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
    ['asset name', 'press 3'],
    ['asset tag', 'prs-03'],
    ["reporter's name", 'dana'],
  ])('should match when the search is found in the %s, ignoring case', (_, search) => {
    expect(shows({ search })).toBe(true);
  });

  it('should ignore surrounding spaces when searching', () => {
    expect(shows({ search: '  leak  ' })).toBe(true);
  });

  it('should match every request when the search is blank', () => {
    expect(shows({ search: '   ' })).toBe(true);
  });

  it("should match when the search is found in the technician's name", () => {
    expect(shows({ search: 'julie' }, { assignedTo: { id: 'julie-id', name: 'Julie Gagnon' } })).toBe(true);
  });

  it('should not match when the search is only in other fields', () => {
    expect(shows({ search: 'oil pooling' }, { description: 'Oil pooling under the ram' })).toBe(false);
  });

  it('should hide the request when any filter fails', () => {
    expect(shows({ search: 'leak', overdueOnly: true }, { isOverdue: false })).toBe(false);
  });
});

describe('createRequestPredicate with an asset', () => {
  it("should show only that equipment's requests when an asset tag is chosen", () => {
    expect(shows({ assetTag: 'PRS-03' })).toBe(true);
    expect(shows({ assetTag: 'PRS-02' })).toBe(false);
  });

  it("should show every equipment's requests when no asset tag is chosen", () => {
    expect(shows({ assetTag: '' }, { asset: { assetTag: 'OVN-01', name: 'Oven 1' } })).toBe(true);
  });
});

describe('createRequestPredicate with a reporter', () => {
  it("should show only that user's requests when a reporter is chosen", () => {
    expect(shows({ reportedById: 'dana-id' })).toBe(true);
    expect(shows({ reportedById: 'luc-id' })).toBe(false);
  });

  it("should show everyone's requests when no reporter is chosen", () => {
    expect(shows({ reportedById: '' }, { reportedBy: { id: 'luc-id', name: 'Luc Pelletier' } })).toBe(true);
  });
});

describe('createRequestPredicate with a technician', () => {
  const kevin = { id: 'kevin-id', name: 'Kevin Bouchard' };

  it("should show only that technician's requests when one is chosen", () => {
    expect(shows({ assignedToId: 'kevin-id' }, { assignedTo: kevin })).toBe(true);
    expect(shows({ assignedToId: 'kevin-id' }, { assignedTo: { id: 'julie-id', name: 'Julie Gagnon' } })).toBe(false);
  });

  it('should hide unassigned requests when a technician is chosen', () => {
    expect(shows({ assignedToId: 'kevin-id' }, { assignedTo: null })).toBe(false);
  });

  it('should show every request when no technician is chosen', () => {
    expect(shows({ assignedToId: '' }, { assignedTo: null })).toBe(true);
  });
});

describe('assigneesOf', () => {
  it('should list each technician once, by name, leaving out unassigned requests', () => {
    const kevin = { id: 'kevin-id', name: 'Kevin Bouchard' };
    const julie = { id: 'julie-id', name: 'Julie Gagnon' };
    const requests = [
      request({ assignedTo: kevin }),
      request({ assignedTo: null }),
      request({ assignedTo: julie }),
      request({ assignedTo: { ...kevin } }),
    ];
    expect(assigneesOf(requests)).toEqual([julie, kevin]);
  });

  it('should list nothing when no request is assigned', () => {
    expect(assigneesOf([request()])).toEqual([]);
  });
});

describe('reportersOf', () => {
  it('should list each reporter once, by name, when several requests share one', () => {
    const dana = { id: 'dana-id', name: 'Dana Roy' };
    const ana = { id: 'ana-id', name: 'Ana Côté' };
    const requests = [
      request({ reportedBy: dana }),
      request({ reportedBy: ana }),
      request({ reportedBy: { ...dana } }),
    ];
    expect(reportersOf(requests)).toEqual([ana, dana]);
  });

  it('should keep two people apart when they share a name', () => {
    const requests = [
      request({ reportedBy: { id: 'a', name: 'Marc Tremblay' } }),
      request({ reportedBy: { id: 'b', name: 'Marc Tremblay' } }),
    ];
    expect(reportersOf(requests).map((user) => user.id)).toEqual(['a', 'b']);
  });
});

describe('assetsOf', () => {
  it('should list each piece of equipment once, by tag, when several requests share it', () => {
    const press = { assetTag: 'PRS-03', name: 'Press 3' };
    const oven = { assetTag: 'OVN-01', name: 'Oven 1' };
    expect(assetsOf([request({ asset: press }), request({ asset: oven }), request({ asset: press })])).toEqual([
      oven,
      press,
    ]);
  });

  it('should list nothing when there are no requests', () => {
    expect(assetsOf([])).toEqual([]);
  });
});
