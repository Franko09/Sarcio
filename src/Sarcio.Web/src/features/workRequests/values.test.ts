import { describe, expect, it } from 'vitest';
import type { WorkRequest } from './types';
import { valuesOf } from './values';

const request = {
  number: 'WR-1042',
  title: 'Hydraulic leak',
  asset: { assetTag: 'PRS-03', name: 'Press 3' },
  description: null,
  priority: 'High',
  reportedBy: { id: 'dana-id', name: 'Dana Roy' },
} as WorkRequest;

describe('valuesOf', () => {
  it('should fill the form with the saved values and a blank description when none was given', () => {
    expect(valuesOf(request)).toEqual({
      title: 'Hydraulic leak',
      assetTag: 'PRS-03',
      priority: 'High',
      description: '',
      reportedById: 'dana-id',
    });
  });
});
