import { readTexts, writeTexts } from '../../lib/textFilters';
import { readList, sameMembers } from '../../lib/composables/useUrlFilters';
import type { FilterParams } from '../../lib/composables/useUrlFilters';
import { defaultFilters } from './filters';
import type { AssetFilters } from './filters';
import { assetCategories, assetStatuses } from './types';

// Query string names, e.g. ?q=haas&category=Cnc,Press&location=Machining&location=Press+Shop&status=Active,Retired
const keys = { search: 'q', categories: 'category', locations: 'location', statuses: 'status' } as const;

/** The equipment list filters in the query string. Anything missing takes its default. */
export const assetFilterParams: FilterParams<AssetFilters> = {
  read: (params) => ({
    search: params.get(keys.search) ?? defaultFilters.search,
    categories: readList(params, keys.categories, assetCategories, defaultFilters.categories),
    locations: readTexts(params, keys.locations),
    statuses: readList(params, keys.statuses, assetStatuses, defaultFilters.statuses),
  }),
  write: (filters) => {
    const params = new URLSearchParams();
    if (filters.search !== defaultFilters.search) params.set(keys.search, filters.search);
    if (!sameMembers(filters.categories, defaultFilters.categories))
      params.set(keys.categories, filters.categories.join(','));
    writeTexts(params, keys.locations, filters.locations);
    if (!sameMembers(filters.statuses, defaultFilters.statuses)) params.set(keys.statuses, filters.statuses.join(','));
    return params;
  },
};
