<script setup lang="ts">
import FilterBar from '../../components/filters/FilterBar.vue';
import MultiSelectFilter from '../../components/filters/MultiSelectFilter.vue';
import SearchField from '../../components/filters/SearchField.vue';
import TextListFilter from '../../components/filters/TextListFilter.vue';
import { assetStatusAppearance, categoryAppearance } from './assetAppearance';
import type { AssetFilters } from './filters';
import { assetCategories, assetStatuses } from './types';

defineProps<{
  filters: AssetFilters;
  /** The locations to choose from: those recorded on the equipment. */
  locations: readonly string[];
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}>();

defineEmits<{ change: [change: Partial<AssetFilters>]; clear: [] }>();

const categoryOptions = assetCategories.map((value) => ({ value, label: categoryAppearance[value].label }));
const statusOptions = assetStatuses.map((value) => ({ value, label: assetStatusAppearance[value].label }));
</script>

<!-- Search box and filters above the equipment list. -->
<template>
  <FilterBar :can-clear="canClear" @clear="$emit('clear')">
    <SearchField
      :model-value="filters.search"
      placeholder="Search tag, name, make, model or serial no."
      label="Search equipment"
      @update:model-value="(search: string) => $emit('change', { search })"
    />
    <MultiSelectFilter
      :model-value="filters.categories"
      label="Category"
      :options="categoryOptions"
      @update:model-value="(categories) => $emit('change', { categories })"
    />
    <TextListFilter
      :model-value="filters.locations"
      label="Location"
      :recorded="locations"
      @update:model-value="(picked) => $emit('change', { locations: picked })"
    />
    <MultiSelectFilter
      :model-value="filters.statuses"
      label="Status"
      :options="statusOptions"
      @update:model-value="(statuses) => $emit('change', { statuses })"
    />
  </FilterBar>
</template>
