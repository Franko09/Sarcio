import { describe, expect, it } from 'vitest';
import type { WorkRequest } from './types';
import { valuesOf } from './values';

const request = {
  number: 'WR-1042',
  title: 'Hydraulic leak',
  machine: 'Press 3',
  description: null,
  priority: 'High',
  reportedBy: 'Dana',
} as WorkRequest;

describe('valuesOf', () => {
  it('should fill the form with the saved values and a blank description when none was given', () => {
    expect(valuesOf(request)).toEqual({
      title: 'Hydraulic leak',
      machine: 'Press 3',
      priority: 'High',
      description: '',
      reportedBy: 'Dana',
    });
  });
});
