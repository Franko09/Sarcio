import { describe, expect, it } from 'vitest';
import {
  isWithin,
  permissionAreas,
  roleLimits,
  togglePermission,
  validateRole,
} from '../../../src/features/roles/rules';
import type { PermissionInfo, RoleValues } from '../../../src/features/roles/types';

const catalogue: PermissionInfo[] = [
  { permission: 'ViewRequests', area: 'Requests', label: 'See requests' },
  { permission: 'TakeRepairs', area: 'Requests', label: 'Be assigned repairs' },
  { permission: 'ViewEquipment', area: 'Equipment', label: 'See equipment' },
  { permission: 'ManageRoles', area: 'Roles', label: 'Add, edit and delete roles' },
];

const valid: RoleValues = { name: 'Team lead', description: '', permissions: [] };

describe('validateRole', () => {
  it('should return no errors when only a name is given', () => {
    expect(validateRole(valid)).toEqual({});
  });

  it('should require a name when it is blank', () => {
    expect(validateRole({ ...valid, name: '  ' })).toEqual({ name: ['Name is required.'] });
  });

  it('should accept text exactly at the limits and refuse one character more', () => {
    const atLimit = { ...valid, name: 'n'.repeat(roleLimits.name), description: 'd'.repeat(roleLimits.description) };
    expect(validateRole(atLimit)).toEqual({});
    expect(validateRole({ ...atLimit, name: `${atLimit.name}n`, description: `${atLimit.description}d` })).toEqual({
      name: [`Name can't be longer than ${roleLimits.name} characters.`],
      description: [`Description can't be longer than ${roleLimits.description} characters.`],
    });
  });
});

describe('isWithin', () => {
  it('should be true when every permission is held, or there are none', () => {
    expect(isWithin(['ViewRequests'], ['ViewRequests', 'TakeRepairs'])).toBe(true);
    expect(isWithin([], [])).toBe(true);
  });

  it('should be false when one permission is not held', () => {
    expect(isWithin(['ViewRequests', 'ManageRoles'], ['ViewRequests'])).toBe(false);
  });
});

describe('permissionAreas', () => {
  it('should group permissions by area in the catalogue order when areas follow each other', () => {
    expect(permissionAreas(catalogue).map((group) => [group.area, group.permissions.map((p) => p.permission)])).toEqual(
      [
        ['Requests', ['ViewRequests', 'TakeRepairs']],
        ['Equipment', ['ViewEquipment']],
        ['Roles', ['ManageRoles']],
      ],
    );
  });

  it('should return no areas when the catalogue is empty', () => {
    expect(permissionAreas([])).toEqual([]);
  });
});

describe('togglePermission', () => {
  it('should add a permission in the catalogue order when ticked', () => {
    expect(togglePermission(['ManageRoles'], 'ViewRequests', true, catalogue)).toEqual(['ViewRequests', 'ManageRoles']);
  });

  it('should remove a permission when unticked', () => {
    expect(togglePermission(['ViewRequests', 'TakeRepairs'], 'ViewRequests', false, catalogue)).toEqual([
      'TakeRepairs',
    ]);
  });

  it('should keep a permission once when ticked twice', () => {
    expect(togglePermission(['TakeRepairs'], 'TakeRepairs', true, catalogue)).toEqual(['TakeRepairs']);
  });
});
