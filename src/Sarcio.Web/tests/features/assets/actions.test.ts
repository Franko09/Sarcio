import { describe, expect, it } from 'vitest';
import { assetActions } from '../../../src/features/assets/actions';

const none = { open: 0, total: 0 };
const some = { open: 1, total: 3 };

describe('assetActions', () => {
  it('should offer retire and delete when the equipment is in use and no request uses it', () => {
    expect(assetActions({ status: 'Active', requests: none })).toEqual(['retire', 'delete']);
  });

  it('should offer only retire when requests use the equipment', () => {
    expect(assetActions({ status: 'Active', requests: some })).toEqual(['retire']);
  });

  it('should offer reactivate instead of retire when the equipment is retired', () => {
    expect(assetActions({ status: 'Retired', requests: some })).toEqual(['reactivate']);
    expect(assetActions({ status: 'Retired', requests: none })).toEqual(['reactivate', 'delete']);
  });
});
