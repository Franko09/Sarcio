import { describe, expect, it } from 'vitest';
import { describeRequestCounts } from '../../../src/features/workRequests/requestCounts';

describe('describeRequestCounts', () => {
  it('should say none yet when the equipment has no requests', () => {
    expect(describeRequestCounts({ open: 0, total: 0 })).toBe('None yet');
  });

  it('should give open and total counts when the equipment has requests', () => {
    expect(describeRequestCounts({ open: 2, total: 5 })).toBe('2 open, 5 in total');
  });

  it('should say zero open when every request is finished', () => {
    expect(describeRequestCounts({ open: 0, total: 3 })).toBe('0 open, 3 in total');
  });
});
