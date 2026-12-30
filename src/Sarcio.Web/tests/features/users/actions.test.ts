import { describe, expect, it } from 'vitest';
import { userActions } from '../../../src/features/users/actions';

const none = { open: 0, total: 0 };
const some = { open: 1, total: 3 };

describe('userActions', () => {
  it('should offer deactivate and delete when the user is active and no request names them', () => {
    expect(userActions({ status: 'Active', reported: none, assigned: none })).toEqual(['deactivate', 'delete']);
  });

  it('should offer only deactivate when they reported requests', () => {
    expect(userActions({ status: 'Active', reported: some, assigned: none })).toEqual(['deactivate']);
  });

  it('should offer only deactivate when they are assigned requests', () => {
    expect(userActions({ status: 'Active', reported: none, assigned: some })).toEqual(['deactivate']);
  });

  it('should offer reactivate instead of deactivate when the user is deactivated', () => {
    expect(userActions({ status: 'Deactivated', reported: some, assigned: none })).toEqual(['reactivate']);
    expect(userActions({ status: 'Deactivated', reported: none, assigned: none })).toEqual(['reactivate', 'delete']);
  });
});
