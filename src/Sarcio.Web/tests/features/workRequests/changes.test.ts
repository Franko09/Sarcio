import { describe, expect, it } from 'vitest';
import { changeMessage } from '../../../src/features/workRequests/changes';
import type { WorkRequest } from '../../../src/features/workRequests/types';

const request = { number: 'WR-1042', assignedTo: { id: 'kevin-id', name: 'Kevin Bouchard' } } as WorkRequest;

describe('changeMessage', () => {
  it('should name the technician when the request was assigned', () => {
    expect(changeMessage(request, 'assigned')).toBe('WR-1042 assigned to Kevin Bouchard');
  });

  it.each(['saved', 'cancelled'] as const)('should say what happened when the request was %s', (change) => {
    expect(changeMessage(request, change)).toBe(`WR-1042 ${change}`);
  });
});
