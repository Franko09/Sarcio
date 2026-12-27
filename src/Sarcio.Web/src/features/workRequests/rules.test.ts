import { describe, expect, it } from 'vitest';
import { requestLimits, validateCancellation, validateDetails, validateNewRequest } from './rules';
import type { NewWorkRequest } from './types';

const valid: NewWorkRequest = {
  title: 'Hydraulic leak',
  machine: 'Press 3',
  priority: 'High',
  description: '',
  reportedBy: 'Dana',
};

describe('validateDetails', () => {
  it('should return no errors when details are valid', () => {
    expect(validateDetails(valid)).toEqual({});
  });

  it('should require title and machine when they are blank', () => {
    expect(validateDetails({ ...valid, title: '  ', machine: '' })).toEqual({
      title: ['Title is required.'],
      machine: ['Machine is required.'],
    });
  });

  it('should refuse text when it is longer than the limit after trimming', () => {
    const atLimit = { ...valid, title: ` ${'t'.repeat(requestLimits.title)} `, description: 'd'.repeat(requestLimits.description) };
    expect(validateDetails(atLimit)).toEqual({});

    expect(
      validateDetails({
        ...valid,
        title: 't'.repeat(requestLimits.title + 1),
        machine: 'm'.repeat(requestLimits.machine + 1),
        description: 'd'.repeat(requestLimits.description + 1),
      }),
    ).toEqual({
      title: ["Title can't be longer than 120 characters."],
      machine: ["Machine can't be longer than 100 characters."],
      description: ["Description can't be longer than 2000 characters."],
    });
  });
});

describe('validateNewRequest', () => {
  it('should require who reported it when reported by is blank', () => {
    expect(validateNewRequest({ ...valid, title: '', reportedBy: ' ' })).toEqual({
      title: ['Title is required.'],
      reportedBy: ['Reported by is required.'],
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
