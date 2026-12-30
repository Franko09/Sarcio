import { describe, expect, it } from 'vitest';
import type { Asset } from '../../../src/features/assets/types';
import { valuesOf } from '../../../src/features/assets/values';

const asset: Asset = {
  id: '0b6e3e06-4971-4408-85d8-2b6923550563',
  assetTag: 'PRS-03',
  name: 'Press 3',
  category: 'Press',
  location: 'Press Shop',
  manufacturer: null,
  model: 'HFE 220',
  serialNumber: null,
  notes: null,
  status: 'Active',
  retiredAt: null,
  requests: { open: 0, total: 0 },
  version: 'AAAAAAAAB9E=',
};

describe('valuesOf', () => {
  it('should fill the form with the saved values and blank text when values are not recorded', () => {
    expect(valuesOf(asset)).toEqual({
      assetTag: 'PRS-03',
      name: 'Press 3',
      category: 'Press',
      location: 'Press Shop',
      manufacturer: '',
      model: 'HFE 220',
      serialNumber: '',
      notes: '',
    });
  });
});
