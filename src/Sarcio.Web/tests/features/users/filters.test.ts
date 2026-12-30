import { describe, expect, it } from 'vitest';
import { createUserPredicate, defaultFilters, roleNamesOf, teamsOf } from '../../../src/features/users/filters';
import type { UserFilters } from '../../../src/features/users/filters';
import type { User } from '../../../src/features/users/types';

function user(overrides: Partial<User> = {}): User {
  return {
    id: '1',
    name: 'Julie Gagnon',
    roleId: '7d1f4e2a-1c3b-4a5e-9f00-000000000003',
    roleName: 'Technician',
    takesRepairs: true,
    email: 'julie.gagnon@sarcio.example',
    phone: 'x310',
    team: 'Maintenance',
    status: 'Active',
    deactivatedAt: null,
    access: 'None',
    hasMfa: false,
    reported: { open: 0, total: 0 },
    assigned: { open: 0, total: 0 },
    version: 'AAAAAAAAB9E=',
    ...overrides,
  };
}

const shows = (filters: Partial<UserFilters>, overrides: Partial<User> = {}) =>
  createUserPredicate({ ...defaultFilters, ...filters })(user(overrides));

describe('createUserPredicate', () => {
  it('should show only active users when filters are the default', () => {
    expect(shows({})).toBe(true);
    expect(shows({}, { status: 'Deactivated' })).toBe(false);
  });

  it('should show only chosen roles when roles are filtered', () => {
    expect(shows({ roles: ['Technician'] })).toBe(true);
    expect(shows({ roles: ['Operator', 'Supervisor'] })).toBe(false);
    expect(shows({ roles: [] })).toBe(false);
  });

  it('should show every role when the role filter is off', () => {
    expect(shows({ roles: null }, { roleName: 'Team lead' })).toBe(true);
  });

  it('should show only chosen teams, and not users without one, when teams are filtered', () => {
    expect(shows({ teams: ['Maintenance'] })).toBe(true);
    expect(shows({ teams: ['Day shift'] })).toBe(false);
    expect(shows({ teams: ['Maintenance'] }, { team: null })).toBe(false);
    expect(shows({ teams: null }, { team: null })).toBe(true);
  });

  it.each([
    ['name', 'gagnon'],
    ['email', 'SARCIO.example'],
    ['phone', 'x31'],
    ['team', 'maint'],
  ])('should match when the search is found in the %s, ignoring case', (_, search) => {
    expect(shows({ search })).toBe(true);
  });

  it('should not match when the search is only in other fields', () => {
    expect(shows({ search: 'technician' })).toBe(false);
  });

  it('should match when optional fields are empty and the search is blank', () => {
    expect(shows({ search: ' ' }, { email: null, phone: null, team: null })).toBe(true);
  });
});

describe('roleNamesOf', () => {
  it('should list each role the users have once, alphabetically, when users share one', () => {
    const users = [user({ roleName: 'Technician' }), user({ roleName: 'Operator' }), user({ roleName: 'Technician' })];
    expect(roleNamesOf(users)).toEqual(['Operator', 'Technician']);
  });
});

describe('teamsOf', () => {
  it('should list each recorded team once, alphabetically, when users share or lack one', () => {
    const users = [
      user({ team: 'Night shift' }),
      user({ team: 'Day shift' }),
      user({ team: null }),
      user({ team: 'Night shift' }),
    ];
    expect(teamsOf(users)).toEqual(['Day shift', 'Night shift']);
  });
});
