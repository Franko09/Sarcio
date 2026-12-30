<script setup lang="ts">
import ChoiceFilter from '../../components/filters/ChoiceFilter.vue';
import FilterBar from '../../components/filters/FilterBar.vue';
import MultiSelectFilter from '../../components/filters/MultiSelectFilter.vue';
import SearchField from '../../components/filters/SearchField.vue';
import { assetLabel } from '../assets/assetAppearance';
import type { RequestFilters } from './filters';
import { priorityAppearance, statusAppearance } from './requestAppearance';
import { prioritiesByUrgency, statuses } from './types';
import type { RequestAsset, RequestUser } from './types';

const props = defineProps<{
  filters: RequestFilters;
  /** The equipment to filter by: what the loaded requests are about. */
  assets: readonly RequestAsset[];
  /** The people to filter by: who reported the loaded requests. */
  reporters: readonly RequestUser[];
  /** The technicians to filter by: who the loaded requests are assigned to. */
  assignees: readonly RequestUser[];
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}>();

const emit = defineEmits<{ change: [change: Partial<RequestFilters>]; clear: [] }>();

const statusOptions = statuses.map((value) => ({ value, label: statusAppearance[value].label }));
// Most urgent first, the way a supervisor reads it.
const priorityOptions = prioritiesByUrgency.map((value) => ({ value, label: priorityAppearance[value].label }));
const userKey = (user: RequestUser) => user.id;
const userLabel = (user: RequestUser) => user.name;
const userWithoutRequests = (id: string): RequestUser => ({ id, name: 'Someone without requests' });

const toggleOverdue = () => emit('change', { overdueOnly: !props.filters.overdueOnly });
</script>

<!-- Search box and filters above the request list. -->
<template>
  <FilterBar :can-clear="canClear" @clear="$emit('clear')">
    <SearchField
      :model-value="filters.search"
      placeholder="Search number, title, asset or person"
      label="Search requests"
      @update:model-value="(search: string) => $emit('change', { search })"
    />
    <MultiSelectFilter
      :model-value="filters.statuses"
      label="Status"
      :options="statusOptions"
      @update:model-value="(selected) => $emit('change', { statuses: selected })"
    />
    <MultiSelectFilter
      :model-value="filters.priorities"
      label="Priority"
      :options="priorityOptions"
      @update:model-value="(selected) => $emit('change', { priorities: selected })"
    />
    <!-- A link can name equipment without requests yet; keep it shown, by its tag. -->
    <ChoiceFilter
      :model-value="filters.assetTag"
      label="Asset"
      :options="assets"
      :key-of="(asset: RequestAsset) => asset.assetTag"
      :label-of="assetLabel"
      :missing="(assetTag: string) => ({ assetTag, name: '' })"
      no-options-text="No equipment matches."
      @update:model-value="(assetTag: string) => $emit('change', { assetTag })"
    />
    <ChoiceFilter
      :model-value="filters.reportedById"
      label="Reported by"
      :options="reporters"
      :key-of="userKey"
      :label-of="userLabel"
      :missing="userWithoutRequests"
      no-options-text="No one matches."
      @update:model-value="(reportedById: string) => $emit('change', { reportedById })"
    />
    <ChoiceFilter
      :model-value="filters.assignedToId"
      label="Assigned to"
      :options="assignees"
      :key-of="userKey"
      :label-of="userLabel"
      :missing="userWithoutRequests"
      no-options-text="No one matches."
      @update:model-value="(assignedToId: string) => $emit('change', { assignedToId })"
    />
    <UButton
      icon="i-lucide-triangle-alert"
      :color="filters.overdueOnly ? 'primary' : 'neutral'"
      :variant="filters.overdueOnly ? 'subtle' : 'outline'"
      :aria-pressed="filters.overdueOnly"
      @click="toggleOverdue"
    >
      Overdue only
    </UButton>
  </FilterBar>
</template>
