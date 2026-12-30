import { describe, expect, it } from 'vitest';
import type { Role } from '../../../src/features/roles/types';
import { emptyRoleValues, valuesOf } from '../../../src/features/roles/values';

const role: Role = {
  id: '7d1f4e2a-1c3b-4a5e-9f00-000000000003',
  name: 'Technician',
  description: null,
  isAdministrator: false,
  permissions: ['ViewRequests', 'TakeRepairs'],
  userCount: 3,
  version: 'AAAAAAAAB9E=',
};

describe('valuesOf', () => {
  it('should fill the form with the saved values and blank text when there is no description', () => {
    expect(valuesOf(role)).toEqual({
      name: 'Technician',
      description: '',
      permissions: ['ViewRequests', 'TakeRepairs'],
    });
  });

  it('should copy the permissions when filling the form, so ticking leaves the role unchanged', () => {
    valuesOf(role).permissions.push('ManageRoles');
    expect(role.permissions).toEqual(['ViewRequests', 'TakeRepairs']);
  });
});

describe('emptyRoleValues', () => {
  it('should be blank with no permissions when adding', () => {
    expect(emptyRoleValues).toEqual({ name: '', description: '', permissions: [] });
  });
});
