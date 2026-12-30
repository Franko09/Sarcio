import { describe, expect, it } from 'vitest';
import {
  requestLimits,
  validateCancellation,
  validateDetails,
  validateRequest,
} from '../../../src/features/workRequests/rules';
import type { WorkRequestValues } from '../../../src/features/workRequests/types';

const valid: WorkRequestValues = {
  title: 'Hydraulic leak',
  assetTag: 'PRS-03',
  priority: 'High',
  description: '',
  reportedById: 'dana-id',
  technicianId: '',
};

describe('validateDetails', () => {
  it('should return no errors when details are valid', () => {
    expect(validateDetails(valid)).toEqual({});
  });

  it('should require title and asset when they are blank', () => {
    expect(validateDetails({ ...valid, title: '  ', assetTag: '' })).toEqual({
      title: ['Title is required.'],
      assetTag: ['Choose an asset.'],
    });
  });

  it('should refuse text when it is longer than the limit after trimming', () => {
    const atLimit = {
      ...valid,
      title: ` ${'t'.repeat(requestLimits.title)} `,
      description: 'd'.repeat(requestLimits.description),
    };
    expect(validateDetails(atLimit)).toEqual({});

    expect(
      validateDetails({
        ...valid,
        title: 't'.repeat(requestLimits.title + 1),
        description: 'd'.repeat(requestLimits.description + 1),
      }),
    ).toEqual({
      title: ["Title can't be longer than 120 characters."],
      description: ["Description can't be longer than 2000 characters."],
    });
  });
});

describe('validateRequest', () => {
  it('should return no errors when a reporter is chosen', () => {
    expect(validateRequest(valid)).toEqual({});
  });

  it('should ask who reported it when no one is chosen', () => {
    expect(validateRequest({ ...valid, title: '', reportedById: '' })).toEqual({
      title: ['Title is required.'],
      reportedById: ['Choose who reported it.'],
    });
  });
});

describe('validateCancellation', () => {
  it('should require a reason within the limit when cancelling', () => {
    expect(validateCancellation('Reported twice')).toEqual({});
    expect(validateCancellation('   ')).toEqual({ reason: ['Reason is required.'] });
    expect(validateCancellation('r'.repeat(requestLimits.cancellationReason + 1))).toEqual({
      reason: ["Reason can't be longer than 500 characters."],
    });
  });
});
