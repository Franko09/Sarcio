<script setup lang="ts">
import FilterBar from '../../components/filters/FilterBar.vue';
import MultiSelectFilter from '../../components/filters/MultiSelectFilter.vue';
import SearchField from '../../components/filters/SearchField.vue';
import TextListFilter from '../../components/filters/TextListFilter.vue';
import type { UserFilters } from './filters';
import { userRoles, userStatuses } from './types';
import { roleAppearance, userStatusAppearance } from './userAppearance';

defineProps<{
  filters: UserFilters;
  /** The teams to choose from: those recorded on the users. */
  teams: readonly string[];
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}>();

defineEmits<{ change: [change: Partial<UserFilters>]; clear: [] }>();

const roleOptions = userRoles.map((value) => ({ value, label: roleAppearance[value].label }));
const statusOptions = userStatuses.map((value) => ({ value, label: userStatusAppearance[value].label }));
</script>

<!-- Search box and filters above the user list. -->
<template>
  <FilterBar :can-clear="canClear" @clear="$emit('clear')">
    <SearchField
      :model-value="filters.search"
      placeholder="Search name, email, phone or team"
      label="Search users"
      @update:model-value="(search: string) => $emit('change', { search })"
    />
    <MultiSelectFilter
      :model-value="filters.roles"
      label="Role"
      :options="roleOptions"
      @update:model-value="(roles) => $emit('change', { roles })"
    />
    <TextListFilter
      :model-value="filters.teams"
      label="Team"
      :recorded="teams"
      @update:model-value="(picked) => $emit('change', { teams: picked })"
    />
    <MultiSelectFilter
      :model-value="filters.statuses"
      label="Status"
      :options="statusOptions"
      @update:model-value="(statuses) => $emit('change', { statuses })"
    />
  </FilterBar>
</template>
