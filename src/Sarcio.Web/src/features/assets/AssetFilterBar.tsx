import FilterBar from '../../components/FilterBar';
import MultiSelectFilter from '../../components/MultiSelectFilter';
import SearchField from '../../components/SearchField';
import { sameMembers } from '../../lib/useUrlFilters';
import { assetStatusAppearance, categoryAppearance } from './assetAppearance';
import { locationChoices } from './filters';
import type { AssetFilters } from './filters';
import { assetCategories, assetStatuses } from './types';

const categoryOptions = assetCategories.map((value) => ({ value, label: categoryAppearance[value].label }));
const statusOptions = assetStatuses.map((value) => ({ value, label: assetStatusAppearance[value].label }));

interface AssetFilterBarProps {
  filters: AssetFilters;
  /** The locations to choose from: those recorded on the equipment. */
  locations: readonly string[];
  onChange: (change: Partial<AssetFilters>) => void;
  onClear: () => void;
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}

/** Search box and filters above the equipment list. */
export default function AssetFilterBar({ filters, locations, onChange, onClear, canClear }: AssetFilterBarProps) {
  const locationOptions = locationChoices(locations, filters.locations).map((value) => ({ value, label: value }));

  return (
    <FilterBar onClear={onClear} canClear={canClear}>
      <SearchField
        value={filters.search}
        onChange={(search) => onChange({ search })}
        placeholder="Search tag, name, make, model or serial no."
        label="Search equipment"
      />
      <MultiSelectFilter
        label="Category"
        options={categoryOptions}
        selected={filters.categories}
        onChange={(selected) => onChange({ categories: selected })}
      />
      <MultiSelectFilter
        label="Location"
        options={locationOptions}
        selected={filters.locations ?? locations}
        // Every location picked means no location filter, so equipment with none recorded still shows.
        onChange={(selected) => onChange({ locations: sameMembers(selected, locations) ? null : selected })}
      />
      <MultiSelectFilter
        label="Status"
        options={statusOptions}
        selected={filters.statuses}
        onChange={(selected) => onChange({ statuses: selected })}
      />
    </FilterBar>
  );
}
