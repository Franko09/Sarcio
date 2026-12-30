import { describe, expect, it } from 'vitest';
import { readList, sameMembers, toQuery, toSearchParams } from '../../../src/lib/composables/useUrlFilters';

const allowed = ['Low', 'Normal', 'High'] as const;
const read = (query: string) => readList(new URLSearchParams(query), 'p', allowed, ['Normal']);

describe('readList', () => {
  it('should return the fallback when the key is missing', () => {
    expect(read('')).toEqual(['Normal']);
  });

  it('should keep the allowed order and drop unknown values when the list is messy', () => {
    expect(read('p=High,Bogus,Low')).toEqual(['Low', 'High']);
  });

  it('should return an empty list when the value is empty', () => {
    expect(read('p=')).toEqual([]);
  });
});

describe('sameMembers', () => {
  it('should be true when the lists hold the same values in another order', () => {
    expect(sameMembers(['a', 'b'], ['b', 'a'])).toBe(true);
  });

  it('should be false when the lengths or values differ', () => {
    expect(sameMembers(['a'], ['a', 'b'])).toBe(false);
    expect(sameMembers(['a', 'b'], ['a', 'c'])).toBe(false);
  });
});

describe('toSearchParams', () => {
  it('should keep each key with its first value and drop empty ones when the query repeats keys', () => {
    expect(toSearchParams({ status: ['Done', 'Closed'], q: 'leak', empty: null }).toString()).toBe(
      'status=Done&q=leak',
    );
  });
});

describe('toQuery', () => {
  it('should give a plain object when given search params', () => {
    expect(toQuery(new URLSearchParams('status=Done,Closed&q=leak'))).toEqual({ status: 'Done,Closed', q: 'leak' });
  });
});
