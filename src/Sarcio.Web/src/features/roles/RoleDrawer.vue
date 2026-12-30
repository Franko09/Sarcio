<script setup lang="ts">
import SideDrawer from '../../components/drawers/SideDrawer.vue';
import type { DrawerView } from '../../lib/composables/useDrawerUrl';
import CreateRoleForm from './CreateRoleForm.vue';
import RoleDetails from './RoleDetails.vue';
import type { Role } from './types';

defineProps<{
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
}>();

defineEmits<{ close: []; created: [role: Role]; changed: [role: Role]; deleted: [role: Role] }>();
</script>

<!-- The drawer over the role list: one role, or the form to add one. -->
<template>
  <SideDrawer :view="view" @close="$emit('close')">
    <template #default="{ view: shown }">
      <RoleDetails
        v-if="shown.kind === 'details'"
        :id="shown.id"
        @close="$emit('close')"
        @changed="(role) => $emit('changed', role)"
        @deleted="(role) => $emit('deleted', role)"
      />
      <CreateRoleForm v-else @close="$emit('close')" @created="(role) => $emit('created', role)" />
    </template>
  </SideDrawer>
</template>
