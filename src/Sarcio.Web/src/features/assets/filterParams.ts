import { readList, sameMembers } from '../../lib/useUrlFilters';
import type { FilterParams } from '../../lib/useUrlFilters';
import { defaultFilters } from './filters';
import type { AssetFilters } from './filters';
import { assetCategories, assetStatuses } from './types';

// Query string names, e.g. ?q=haas&category=Cnc,Press&location=Machining&location=Press+Shop&status=Active,Retired
const keys = { search: 'q', categories: 'category', locations: 'location', statuses: 'status' } as const;

/** The equipment list filters in the query string. Anything missing takes its default. */
export const assetFilterParams: FilterParams<AssetFilters> = {
  read: (params) => {
    // Locations are free text, which can hold commas, so each one is its own parameter. Any value is
    // kept; a single empty value means none.
    const locations = params.getAll(keys.locations);
    return {
      search: params.get(keys.search) ?? defaultFilters.search,
      categories: readList(params, keys.categories, assetCategories, defaultFilters.categories),
      locations: locations.length === 0 ? null : locations.filter((location) => location !== ''),
      statuses: readList(params, keys.statuses, assetStatuses, defaultFilters.statuses),
    };
  },
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    if (!sameMembers(filters.categories, defaultFilters.categories)) params.set(keys.categories, filters.categories.join(','));
    if (filters.locations?.length === 0) params.set(keys.locations, '');
    for (const location of filters.locations ?? []) params.append(keys.locations, location);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    return params;
  },
};
