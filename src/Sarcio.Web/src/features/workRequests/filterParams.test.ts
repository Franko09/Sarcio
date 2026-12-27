import { describe, expect, it } from 'vitest';
import { requestFilterParams } from './filterParams';
import { defaultFilters } from './filters';

const read = (query: string) => requestFilterParams.read(new URLSearchParams(query));
const write = requestFilterParams.write;

describe('requestFilterParams.read', () => {
  it('should return the defaults when the query string is empty', () => {
    expect(read('')).toEqual(defaultFilters);
  });

  it('should read every filter when all are in the query string', () => {
    expect(read('q=press&status=Reported,Assigned&priority=High&overdue=1')).toEqual({
      search: 'press',
      statuses: ['Reported', 'Assigned'],
      priorities: ['High'],
      overdueOnly: true,
    });
  });

  it('should ignore unknown values and keep the usual order when lists are messy', () => {
    expect(read('status=Closed,Bogus,Reported&priority=Urgent').statuses).toEqual(['Reported', 'Closed']);
    expect(read('priority=Urgent').priorities).toEqual([]);
  });

  it('should choose nothing when a list is empty', () => {
    expect(read('status=').statuses).toEqual([]);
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
    const params = write({ search: 'press', statuses: ['Closed'], priorities: [], overdueOnly: true });
    expect(Object.fromEntries(params)).toEqual({ q: 'press', status: 'Closed', priority: '', overdue: '1' });
  });

  it('should read back the same filters when given what it wrote', () => {
    const filters = { search: 'oil, leak', statuses: ['Done' as const], priorities: ['Low' as const], overdueOnly: true };
    expect(requestFilterParams.read(write(filters))).toEqual(filters);
  });
});
