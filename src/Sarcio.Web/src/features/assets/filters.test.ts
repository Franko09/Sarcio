import { describe, expect, it } from 'vitest';
import { createAssetPredicate, defaultFilters, locationChoices, locationsOf } from './filters';
import type { AssetFilters } from './filters';
import type { Asset } from './types';

function asset(overrides: Partial<Asset> = {}): Asset {
  return {
    id: '1',
    assetTag: 'CNC-M1',
    name: 'CNC Mill 1',
    category: 'Cnc',
    location: 'Machining',
    manufacturer: 'Haas',
    model: 'VF-2',
    serialNumber: 'HS-1188402',
    notes: 'Coolant pump in stock.',
    status: 'Active',
    retiredAt: null,
    requests: { open: 1, total: 2 },
    version: 'AAAAAAAAB9E=',
    ...overrides,
  };
}

const shows = (filters: Partial<AssetFilters>, overrides: Partial<Asset> = {}) =>
  createAssetPredicate({ ...defaultFilters, ...filters })(asset(overrides));

describe('createAssetPredicate', () => {
  it('should show active and hide retired equipment when filters are the default', () => {
    expect(shows({})).toBe(true);
    expect(shows({}, { status: 'Retired', retiredAt: '2026-12-01T00:00:00Z' })).toBe(false);
  });

  it('should show only chosen categories when categories are filtered', () => {
    expect(shows({ categories: ['Cnc', 'Press'] })).toBe(true);
    expect(shows({ categories: ['Press'] })).toBe(false);
  });

  it('should show every location, including none, when the location filter is off', () => {
    expect(shows({ locations: null }, { location: null })).toBe(true);
  });

  it('should show only chosen locations when locations are filtered', () => {
    expect(shows({ locations: ['Machining'] })).toBe(true);
    expect(shows({ locations: ['Assembly'] })).toBe(false);
    expect(shows({ locations: ['Machining'] }, { location: null })).toBe(false);
  });

  it.each([
    ['asset tag', 'cnc-m1'],
    ['name', 'MILL'],
    ['manufacturer', 'haas'],
    ['model', 'vf-2'],
    ['serial number', 'hs-1188'],
  ])('should match when the search is found in the %s, ignoring case', (_, search) => {
    expect(shows({ search })).toBe(true);
  });

  it('should not match when the search is only in the notes or location', () => {
    expect(shows({ search: 'coolant' })).toBe(false);
    expect(shows({ search: 'machining' })).toBe(false);
  });

  it('should match when optional fields are empty and the search is blank', () => {
    expect(shows({ search: ' ' }, { manufacturer: null, model: null, serialNumber: null })).toBe(true);
  });
});

describe('locationsOf', () => {
  it('should list each recorded location once, alphabetically, when equipment shares or lacks one', () => {
    const assets = [
      asset({ location: 'Press Shop' }),
      asset({ location: 'Assembly' }),
      asset({ location: null }),
      asset({ location: 'Press Shop' }),
    ];
    expect(locationsOf(assets)).toEqual(['Assembly', 'Press Shop']);
  });
});

describe('locationChoices', () => {
  it('should offer the recorded locations when the location filter is off', () => {
    expect(locationChoices(['Assembly', 'Machining'], null)).toEqual(['Assembly', 'Machining']);
  });

  it('should add picked locations at the end when no equipment has them', () => {
    expect(locationChoices(['Assembly', 'Machining'], ['Machining', 'Mezzanine'])).toEqual([
      'Assembly',
      'Machining',
      'Mezzanine',
    ]);
  });
});
