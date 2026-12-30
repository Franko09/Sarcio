import { describe, expect, it } from 'vitest';
import {
  requestFilterParams,
  requestsAssignedToUrl,
  requestsOfAssetUrl,
  requestsReportedByUrl,
} from '../../../src/features/workRequests/filterParams';
import { defaultFilters } from '../../../src/features/workRequests/filters';
import { statuses } from '../../../src/features/workRequests/types';

const read = (query: string) => requestFilterParams.read(new URLSearchParams(query));
const write = requestFilterParams.write;

describe('requestFilterParams.read', () => {
  it('should return the defaults when the query string is empty', () => {
    expect(read('')).toEqual(defaultFilters);
  });

  it('should read every filter when all are in the query string', () => {
    expect(
      read(
        'q=press&status=Reported,Assigned&priority=High&overdue=1&asset=PRS-03&reportedBy=dana-id&assignedTo=kevin-id',
      ),
    ).toEqual({
      search: 'press',
      statuses: ['Reported', 'Assigned'],
      priorities: ['High'],
      overdueOnly: true,
      assetTag: 'PRS-03',
      reportedById: 'dana-id',
      assignedToId: 'kevin-id',
    });
  });

  it('should read the reporter in lower case when a typed link uses upper case', () => {
    expect(read('reportedBy=%20EBDA4800-4850%20').reportedById).toEqual('ebda4800-4850');
  });

  it('should ignore unknown values and keep the usual order when lists are messy', () => {
    expect(read('status=Closed,Bogus,Reported&priority=Urgent').statuses).toEqual(['Reported', 'Closed']);
    expect(read('priority=Urgent').priorities).toEqual([]);
  });

  it('should choose nothing when a list is empty', () => {
    expect(read('status=').statuses).toEqual([]);
  });

  it('should read the asset tag in upper case without spaces when the link was typed by hand', () => {
    expect(read('asset=%20prs-03%20').assetTag).toBe('PRS-03');
  });

  it('should leave overdue off when its value is not 1', () => {
    expect(read('overdue=true').overdueOnly).toBe(false);
  });
});

describe('requestFilterParams.write', () => {
  it('should write nothing when filters are the default', () => {
    expect(write(defaultFilters).toString()).toBe('');
  });

  it('should leave out statuses when they are the default in another order', () => {
    const statuses = [...defaultFilters.statuses].reverse();
    expect(write({ ...defaultFilters, statuses }).has('status')).toBe(false);
  });

  it('should write each filter when it differs from the default', () => {
    const params = write({
      search: 'press',
      statuses: ['Closed'],
      priorities: [],
      overdueOnly: true,
      assetTag: 'PRS-03',
      reportedById: 'dana-id',
      assignedToId: 'kevin-id',
    });
    expect(Object.fromEntries(params)).toEqual({
      q: 'press',
      status: 'Closed',
      priority: '',
      overdue: '1',
      asset: 'PRS-03',
      reportedBy: 'dana-id',
      assignedTo: 'kevin-id',
    });
  });

  it('should read back the same filters when given what it wrote', () => {
    const filters = {
      search: 'oil, leak',
      statuses: ['Done' as const],
      priorities: ['Low' as const],
      overdueOnly: true,
      assetTag: 'OVN-01',
      reportedById: 'dana-id',
      assignedToId: 'kevin-id',
    };
    expect(requestFilterParams.read(write(filters))).toEqual(filters);
  });
});

describe('requestsOfAssetUrl', () => {
  it('should link to every request of the equipment, whatever its status, when given a tag', () => {
    const url = new URL(requestsOfAssetUrl('PRS-03'), 'http://localhost');
    expect(url.pathname).toBe('/requests');
    expect(requestFilterParams.read(url.searchParams)).toEqual({
      ...defaultFilters,
      statuses: [...statuses],
      assetTag: 'PRS-03',
    });
  });
});

describe('requestsReportedByUrl', () => {
  it('should link to every request the user reported, whatever its status, when given an id', () => {
    const url = new URL(requestsReportedByUrl('dana-id'), 'http://localhost');
    expect(url.pathname).toBe('/requests');
    expect(requestFilterParams.read(url.searchParams)).toEqual({
      ...defaultFilters,
      statuses: [...statuses],
      reportedById: 'dana-id',
    });
  });
});

describe('requestsAssignedToUrl', () => {
  it('should link to every request assigned to the technician, whatever its status, when given an id', () => {
    const url = new URL(requestsAssignedToUrl('kevin-id'), 'http://localhost');
    expect(url.pathname).toBe('/requests');
    expect(requestFilterParams.read(url.searchParams)).toEqual({
      ...defaultFilters,
      statuses: [...statuses],
      assignedToId: 'kevin-id',
    });
  });
});
