<script setup lang="ts">
import SideDrawer from '../../components/drawers/SideDrawer.vue';
import type { DrawerView } from '../../lib/composables/useDrawerUrl';
import type { UserChange } from './actions';
import CreateUserForm from './CreateUserForm.vue';
import type { User } from './types';
import UserDetails from './UserDetails.vue';

defineProps<{
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  /** Teams already recorded, suggested in the form. */
  teams: readonly string[];
}>();

defineEmits<{
  close: [];
  created: [user: User];
  /** An existing user was edited, deactivated or reactivated. */
  changed: [user: User, change: UserChange];
  deleted: [user: User];
}>();
</script>

<!-- The drawer over the user list: one user, or the form to add one. -->
<template>
  <SideDrawer :view="view" @close="$emit('close')">
    <template #default="{ view: shown }">
      <UserDetails
        v-if="shown.kind === 'details'"
        :id="shown.id"
        :teams="teams"
        @close="$emit('close')"
        @changed="(user, change) => $emit('changed', user, change)"
        @deleted="(user) => $emit('deleted', user)"
      />
      <CreateUserForm v-else :teams="teams" @close="$emit('close')" @created="(user) => $emit('created', user)" />
    </template>
  </SideDrawer>
</template>
