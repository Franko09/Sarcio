import { describe, expect, it } from 'vitest';
import { readList, sameMembers } from './useUrlFilters';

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
