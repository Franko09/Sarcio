import { describe, expect, it } from 'vitest';
import { drawerPath, drawerViewOf } from '../../../src/lib/composables/useDrawerUrl';

describe('drawerPath', () => {
  it('should put the record after the list path when given an id', () => {
    expect(drawerPath('/users', 'e554c294-c183-449b-94a0-d7f9b3c0f829')).toBe(
      '/users/e554c294-c183-449b-94a0-d7f9b3c0f829',
    );
  });

  it('should encode the id when it holds characters with a meaning in URLs', () => {
    expect(drawerPath('/equipment', 'PRS 03/#')).toBe('/equipment/PRS%2003%2F%23');
  });
});

describe('drawerViewOf', () => {
  it('should be closed when there is no segment', () => {
    expect(drawerViewOf(undefined)).toBeUndefined();
    expect(drawerViewOf('')).toBeUndefined();
  });

  it('should show the create form only when the segment is "new" in lower case', () => {
    expect(drawerViewOf('new')).toEqual({ kind: 'create' });
    expect(drawerViewOf('NEW')).toEqual({ kind: 'details', id: 'NEW' });
  });

  it('should show the record when the segment is an id', () => {
    expect(drawerViewOf('WR-1042')).toEqual({ kind: 'details', id: 'WR-1042' });
  });
});
