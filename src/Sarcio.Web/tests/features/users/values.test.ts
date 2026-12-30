import { describe, expect, it } from 'vitest';
import type { User } from '../../../src/features/users/types';
import { emptyUserValues, valuesOf } from '../../../src/features/users/values';

const user: User = {
  id: 'ebda4800-4850-4763-a74d-b084636b67f4',
  name: 'Luc Pelletier',
  roleId: '7d1f4e2a-1c3b-4a5e-9f00-000000000004',
  roleName: 'Operator',
  takesRepairs: false,
  email: null,
  phone: 'x203',
  team: null,
  status: 'Active',
  deactivatedAt: null,
  access: 'None',
  hasMfa: false,
  reported: { open: 0, total: 0 },
  assigned: { open: 0, total: 0 },
  version: 'AAAAAAAAB9E=',
};

describe('valuesOf', () => {
  it('should fill the form with the saved values and blank text when values are not recorded', () => {
    expect(valuesOf(user)).toEqual({
      name: 'Luc Pelletier',
      roleId: '7d1f4e2a-1c3b-4a5e-9f00-000000000004',
      email: '',
      phone: 'x203',
      team: '',
    });
  });
});

describe('emptyUserValues', () => {
  it('should be blank with no role chosen when adding', () => {
    expect(emptyUserValues).toEqual({ name: '', roleId: '', email: '', phone: '', team: '' });
  });
});
