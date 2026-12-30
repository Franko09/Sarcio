import { describe, expect, it } from 'vitest';
import { assetFilterParams } from '../../../src/features/assets/filterParams';
import { defaultFilters } from '../../../src/features/assets/filters';
import type { AssetFilters } from '../../../src/features/assets/filters';

const read = (query: string) => assetFilterParams.read(new URLSearchParams(query));

describe('assetFilterParams.read', () => {
  it('should return the defaults when the query string is empty', () => {
    expect(read('')).toEqual(defaultFilters);
  });

  it('should read every filter when all are in the query string', () => {
    expect(read('q=haas&category=Press,Cnc&location=Machining&location=Press+Shop&status=Active,Retired')).toEqual({
      search: 'haas',
      categories: ['Press', 'Cnc'],
      locations: ['Machining', 'Press Shop'],
      statuses: ['Active', 'Retired'],
    });
  });

  it('should keep any location when it is not a known value', () => {
    expect(read('location=Mezzanine').locations).toEqual(['Mezzanine']);
  });

  it('should choose no location when the location value is empty', () => {
    expect(read('location=').locations).toEqual([]);
  });

  it('should ignore unknown categories and statuses when the lists are messy', () => {
    expect(read('category=Bogus,Oven&status=Gone').categories).toEqual(['Oven']);
    expect(read('status=Gone').statuses).toEqual([]);
  });
});

describe('assetFilterParams.write', () => {
  it('should write nothing when filters are the default', () => {
    expect(assetFilterParams.write(defaultFilters).toString()).toBe('');
  });

  it('should write each filter when it differs from the default', () => {
    const params = assetFilterParams.write({
      search: 'haas',
      categories: ['Cnc'],
      locations: [],
      statuses: ['Retired'],
    });
    expect(Object.fromEntries(params)).toEqual({ q: 'haas', category: 'Cnc', location: '', status: 'Retired' });
  });

  it('should keep a location whole when its name has a comma', () => {
    const filters: AssetFilters = { ...defaultFilters, locations: ['Bay 1, North', 'Machining'] };
    expect(assetFilterParams.read(assetFilterParams.write(filters)).locations).toEqual(['Bay 1, North', 'Machining']);
  });

  it('should read back the same filters when given what it wrote', () => {
    const filters: AssetFilters = {
      search: 'a, b',
      categories: ['Oven'],
      locations: ['Heat Treat', 'Utility Room'],
      statuses: ['Active'],
    };
    expect(assetFilterParams.read(assetFilterParams.write(filters))).toEqual(filters);
  });
});
