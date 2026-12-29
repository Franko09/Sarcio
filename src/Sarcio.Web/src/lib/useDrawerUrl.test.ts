import { describe, expect, it } from 'vitest';
import { drawerPath } from './useDrawerUrl';

describe('drawerPath', () => {
  it('should put the record after the list path when given an id', () => {
    expect(drawerPath('/users', 'e554c294-c183-449b-94a0-d7f9b3c0f829')).toBe('/users/e554c294-c183-449b-94a0-d7f9b3c0f829');
  });

  it('should encode the id when it holds characters with a meaning in URLs', () => {
    expect(drawerPath('/equipment', 'PRS 03/#')).toBe('/equipment/PRS%2003%2F%23');
  });
});
