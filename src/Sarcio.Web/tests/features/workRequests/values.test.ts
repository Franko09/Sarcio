import { describe, expect, it } from 'vitest';
import type { WorkRequest } from '../../../src/features/workRequests/types';
import { valuesOf } from '../../../src/features/workRequests/values';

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
      technicianId: '',
    });
  });

  it('should fill in the technician when the request is assigned', () => {
    expect(valuesOf({ ...request, assignedTo: { id: 'kevin-id', name: 'Kevin Bouchard' } }).technicianId).toBe(
      'kevin-id',
    );
  });
});
