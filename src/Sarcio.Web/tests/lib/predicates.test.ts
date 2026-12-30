import { describe, expect, it } from 'vitest';
import { allOf, matchesSearch } from '../../src/lib/predicates';

describe('allOf', () => {
  const isEven = (n: number) => n % 2 === 0;
  const isPositive = (n: number) => n > 0;

  it('should pass when every predicate passes', () => {
    expect(allOf([isEven, isPositive])(4)).toBe(true);
  });

  it('should fail when any predicate fails', () => {
    expect(allOf([isEven, isPositive])(-4)).toBe(false);
    expect(allOf([isEven, isPositive])(3)).toBe(false);
  });

  it('should pass everything when there are no predicates', () => {
    expect(allOf<number>([])(7)).toBe(true);
  });
});

describe('matchesSearch', () => {
  const texts = (item: { name: string; note: string | null }) => [item.name, item.note];
  const item = { name: 'Press 3', note: null };

  it('should match when any text contains the term, ignoring case and surrounding spaces', () => {
    expect(matchesSearch('  PRESS ', texts)(item)).toBe(true);
  });

  it('should not match when no text contains the term', () => {
    expect(matchesSearch('lathe', texts)(item)).toBe(false);
  });

  it('should skip null texts when matching', () => {
    expect(matchesSearch('null', texts)(item)).toBe(false);
  });

  it('should match everything when the term is blank', () => {
    expect(matchesSearch('   ', texts)(item)).toBe(true);
  });
});
