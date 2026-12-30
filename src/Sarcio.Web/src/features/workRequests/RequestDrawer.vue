<script setup lang="ts">
import SideDrawer from '../../components/drawers/SideDrawer.vue';
import type { DrawerView } from '../../lib/composables/useDrawerUrl';
import CreateRequestForm from './CreateRequestForm.vue';
import RequestDetails from './RequestDetails.vue';
import type { RequestChange, WorkRequest } from './types';

defineProps<{
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
}>();

defineEmits<{
  close: [];
  created: [request: WorkRequest];
  /** An existing request was edited, assigned or cancelled. */
  changed: [request: WorkRequest, change: RequestChange];
}>();
</script>

<!-- The drawer over the request list: a request's details, or the new-request form. -->
<template>
  <SideDrawer :view="view" @close="$emit('close')">
    <template #default="{ view: shown }">
      <RequestDetails
        v-if="shown.kind === 'details'"
        :number="shown.id"
        @close="$emit('close')"
        @changed="(request, change) => $emit('changed', request, change)"
      />
      <CreateRequestForm v-else @close="$emit('close')" @created="(request) => $emit('created', request)" />
    </template>
  </SideDrawer>
</template>
