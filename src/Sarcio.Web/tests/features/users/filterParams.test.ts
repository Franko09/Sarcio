import { describe, expect, it } from 'vitest';
import { userFilterParams, usersWithRoleUrl } from '../../../src/features/users/filterParams';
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

  it('should read each role name as its own value when names hold commas or several are given', () => {
    expect(read('role=Lead%2C+nights&role=Operator').roles).toEqual(['Lead, nights', 'Operator']);
  });

  it('should read no role when the role is given empty', () => {
    expect(read('role=').roles).toEqual([]);
  });
});

describe('userFilterParams.write', () => {
  it('should write nothing when filters are the default', () => {
    expect(userFilterParams.write(defaultFilters).toString()).toBe('');
  });

  it('should read back the same filters when given what it wrote', () => {
    const filters = {
      search: 'x31',
      roles: ['Lead, nights'],
      teams: ['Night, weekends'],
      statuses: ['Deactivated' as const],
    };
    expect(userFilterParams.read(userFilterParams.write(filters))).toEqual(filters);
  });
});

describe('usersWithRoleUrl', () => {
  it('should list everyone with the role, active or not, when opened', () => {
    const url = usersWithRoleUrl('Team lead');
    expect(url.startsWith('/users?')).toBe(true);
    expect(read(url.slice('/users?'.length))).toEqual({
      ...defaultFilters,
      roles: ['Team lead'],
      statuses: ['Active', 'Deactivated'],
    });
  });
});
