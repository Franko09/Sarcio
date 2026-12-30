import { describe, expect, it } from 'vitest';
import { roleActions } from '../../../src/features/roles/actions';

describe('roleActions', () => {
  it('should offer delete when nobody has the role', () => {
    expect(roleActions({ isAdministrator: false, userCount: 0 })).toEqual(['delete']);
  });

  it('should offer nothing when users have the role', () => {
    expect(roleActions({ isAdministrator: false, userCount: 3 })).toEqual([]);
  });

  it('should never offer delete when it is the administrator role', () => {
    expect(roleActions({ isAdministrator: true, userCount: 0 })).toEqual([]);
  });
});
