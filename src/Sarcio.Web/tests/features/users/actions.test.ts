import { describe, expect, it } from 'vitest';
import { userActions } from '../../../src/features/users/actions';
import type { User } from '../../../src/features/users/types';

const none = { open: 0, total: 0 };
const some = { open: 1, total: 3 };

type ActionUser = Pick<User, 'status' | 'access' | 'hasMfa' | 'email' | 'reported' | 'assigned'>;

function user(overrides: Partial<ActionUser> = {}): ActionUser {
  return {
    status: 'Active',
    access: 'None',
    hasMfa: false,
    email: 'dana@sarcio.example',
    reported: none,
    assigned: none,
    ...overrides,
  };
}

const forUserManagers = { canManageUsers: true, canManageAccess: false };
const forAdministrators = { canManageUsers: true, canManageAccess: true };
const forAccessDesk = { canManageUsers: false, canManageAccess: true };

describe('userActions', () => {
  it('should offer deactivate and delete when the user is active and no request names them', () => {
    expect(userActions(user(), forUserManagers)).toEqual(['deactivate', 'delete']);
  });

  it('should offer only deactivate when they reported requests', () => {
    expect(userActions(user({ reported: some }), forUserManagers)).toEqual(['deactivate']);
  });

  it('should offer only deactivate when they are assigned requests', () => {
    expect(userActions(user({ assigned: some }), forUserManagers)).toEqual(['deactivate']);
  });

  it('should offer reactivate instead of deactivate when the user is deactivated', () => {
    expect(userActions(user({ status: 'Deactivated', reported: some }), forUserManagers)).toEqual(['reactivate']);
    expect(userActions(user({ status: 'Deactivated' }), forUserManagers)).toEqual(['reactivate', 'delete']);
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
    expect(userActions(user({ access: 'Active', reported: some }), forUserManagers)).toEqual(['deactivate']);
  });

  it('should offer only access actions when they may manage access but not users', () => {
    expect(userActions(user(), forAccessDesk)).toEqual(['give-access']);
    expect(userActions(user({ access: 'Active' }), forAccessDesk)).toEqual(['reset-password', 'remove-access']);
  });

  it('should offer nothing when they may manage neither users nor access', () => {
    expect(userActions(user(), { canManageUsers: false, canManageAccess: false })).toEqual([]);
  });

  it('should offer reset MFA when they turned it on and the viewer may manage access', () => {
    expect(userActions(user({ access: 'Active', hasMfa: true }), forAccessDesk)).toEqual([
      'reset-password',
      'remove-access',
      'reset-mfa',
    ]);
    expect(userActions(user({ access: 'Active', hasMfa: true }), forUserManagers)).toEqual(['deactivate', 'delete']);
  });
});
