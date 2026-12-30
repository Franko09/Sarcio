import { describe, expect, it } from 'vitest';
import { findNavItem } from '../../src/layout/navigation';

describe('findNavItem', () => {
  it('should find the page when the path is its list or a drawer over it', () => {
    expect(findNavItem('/equipment')?.label).toBe('Equipment');
    expect(findNavItem('/requests/WR-1042')?.label).toBe('Requests');
  });

  it('should find nothing when the path only starts with the same letters', () => {
    expect(findNavItem('/usersettings')).toBeUndefined();
    expect(findNavItem('/nowhere')).toBeUndefined();
  });
});
