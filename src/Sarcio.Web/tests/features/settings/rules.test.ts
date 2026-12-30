import { describe, expect, it } from 'vitest';
import { toggleRole, validateSignInSettings } from '../../../src/features/settings/rules';

describe('validateSignInSettings', () => {
  it('should ask for a role when chosen roles has none', () => {
    expect(validateSignInSettings({ mfaRequirement: 'ChosenRoles', mfaRoleIds: [] })).toEqual({
      mfaRoleIds: ['Choose at least one role.'],
    });
  });

  it('should pass when nobody or everyone must use MFA, whatever roles are ticked', () => {
    expect(validateSignInSettings({ mfaRequirement: 'Nobody', mfaRoleIds: [] })).toEqual({});
    expect(validateSignInSettings({ mfaRequirement: 'Everyone', mfaRoleIds: [] })).toEqual({});
  });
});

describe('toggleRole', () => {
  const all = ['a', 'b', 'c'];

  it('should keep the order of all roles when ticking in another order', () => {
    expect(toggleRole(['c'], 'a', true, all)).toEqual(['a', 'c']);
  });

  it('should drop the role when unticked', () => {
    expect(toggleRole(['a', 'c'], 'c', false, all)).toEqual(['a']);
  });
});
