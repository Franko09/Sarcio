import { describe, expect, it } from 'vitest';
import { userFilterParams } from '../../../src/features/users/filterParams';
import { defaultFilters } from '../../../src/features/users/filters';

const read = (query: string) => userFilterParams.read(new URLSearchParams(query));

describe('userFilterParams.read', () => {
  it('should return the defaults when the query string is empty', () => {
    expect(read('')).toEqual(defaultFilters);
  });

  it('should read every filter when all are in the query string', () => {
    expect(read('q=julie&role=Technician&team=Maintenance&team=Day+shift&status=Active,Deactivated')).toEqual({
      search: 'julie',
      roles: ['Technician'],
      teams: ['Maintenance', 'Day shift'],
      statuses: ['Active', 'Deactivated'],
    });
  });

  it('should ignore unknown roles and keep the usual order when lists are messy', () => {
    expect(read('role=Supervisor,Boss,Operator').roles).toEqual(['Operator', 'Supervisor']);
  });
});

describe('userFilterParams.write', () => {
  it('should write nothing when filters are the default', () => {
    expect(userFilterParams.write(defaultFilters).toString()).toBe('');
  });

  it('should read back the same filters when given what it wrote', () => {
    const filters = {
      search: 'x31',
      roles: ['Operator' as const],
      teams: ['Night, weekends'],
      statuses: ['Deactivated' as const],
    };
    expect(userFilterParams.read(userFilterParams.write(filters))).toEqual(filters);
  });
});
