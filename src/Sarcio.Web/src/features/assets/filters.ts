import { allOf, matchesSearch } from '../../lib/predicates';
import type { Predicate } from '../../lib/predicates';
import { assetCategories } from './types';
import type { Asset, AssetCategory, AssetStatus } from './types';

/** What the supervisor has narrowed the equipment list down to. */
export interface AssetFilters {
  /** Matched against asset tag, name, manufacturer, model and serial number, ignoring case. */
  search: string;
  /** Categories to show. */
  categories: AssetCategory[];
  /** Locations to show, or null for every location (including equipment with none recorded). */
  locations: string[] | null;
  /** Statuses to show. */
  statuses: AssetStatus[];
}

/** The default view: active equipment of every category, everywhere. */
export const defaultFilters: AssetFilters = {
  search: '',
  categories: [...assetCategories],
  locations: null,
  statuses: ['Active'],
};

/** One test for the given filters: equipment is shown when it passes every filter. */
export function createAssetPredicate(filters: AssetFilters): Predicate<Asset> {
  const { locations } = filters;
  return allOf<Asset>([
    (asset) => filters.categories.includes(asset.category),
    (asset) => filters.statuses.includes(asset.status),
    (asset) => locations === null || (asset.location !== null && locations.includes(asset.location)),
    matchesSearch(filters.search, (asset) => [
      asset.assetTag,
      asset.name,
      asset.manufacturer,
      asset.model,
      asset.serialNumber,
    ]),
  ]);
}

/** The distinct locations recorded on the equipment, in alphabetical order. */
export function locationsOf(assets: readonly Asset[]): string[] {
  const locations = new Set(assets.flatMap((asset) => (asset.location === null ? [] : [asset.location])));
  return [...locations].sort((a, b) => a.localeCompare(b));
}

/**
 * The locations to offer in the filter: those recorded on the equipment, then any a link picked
 * that no equipment has any more, so they show and can be unticked.
 */
export function locationChoices(recorded: readonly string[], picked: readonly string[] | null): string[] {
  return [...recorded, ...(picked ?? []).filter((location) => !recorded.includes(location))];
}
