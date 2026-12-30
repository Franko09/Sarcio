import { describe, expect, it } from 'vitest';
import { userActions } from '../../../src/features/users/actions';
import type { User } from '../../../src/features/users/types';

const none = { open: 0, total: 0 };
const some = { open: 1, total: 3 };

type ActionUser = Pick<User, 'status' | 'access' | 'email' | 'reported' | 'assigned'>;

function user(overrides: Partial<ActionUser> = {}): ActionUser {
  return {
    status: 'Active',
    access: 'None',
    email: 'dana@sarcio.example',
    reported: none,
    assigned: none,
    ...overrides,
  };
}

const forAnyone = { canManageAccess: false };
const forAdministrators = { canManageAccess: true };

describe('userActions', () => {
  it('should offer deactivate and delete when the user is active and no request names them', () => {
    expect(userActions(user(), forAnyone)).toEqual(['deactivate', 'delete']);
  });

  it('should offer only deactivate when they reported requests', () => {
    expect(userActions(user({ reported: some }), forAnyone)).toEqual(['deactivate']);
  });

  it('should offer only deactivate when they are assigned requests', () => {
    expect(userActions(user({ assigned: some }), forAnyone)).toEqual(['deactivate']);
  });

  it('should offer reactivate instead of deactivate when the user is deactivated', () => {
    expect(userActions(user({ status: 'Deactivated', reported: some }), forAnyone)).toEqual(['reactivate']);
    expect(userActions(user({ status: 'Deactivated' }), forAnyone)).toEqual(['reactivate', 'delete']);
  });

  it('should offer give access first when an administrator looks at an active user with an email and no access', () => {
    expect(userActions(user({ reported: some }), forAdministrators)).toEqual(['give-access', 'deactivate']);
  });

  it('should not offer give access when the user has no email', () => {
    expect(userActions(user({ email: null, reported: some }), forAdministrators)).toEqual(['deactivate']);
  });

  it('should offer a new setup link and remove access when their link is waiting to be used', () => {
    expect(userActions(user({ access: 'Pending', reported: some }), forAdministrators)).toEqual([
      'new-setup-link',
      'remove-access',
      'deactivate',
    ]);
  });

  it('should offer reset password and remove access when they can sign in', () => {
    expect(userActions(user({ access: 'Active', reported: some }), forAdministrators)).toEqual([
      'reset-password',
      'remove-access',
      'deactivate',
    ]);
  });

  it('should offer no access actions when the user is deactivated', () => {
    expect(userActions(user({ status: 'Deactivated', reported: some }), forAdministrators)).toEqual(['reactivate']);
  });

  it('should offer no access actions when the viewer is not an administrator', () => {
    expect(userActions(user({ access: 'Active', reported: some }), forAnyone)).toEqual(['deactivate']);
  });
});
