<script setup lang="ts">
import { computed } from 'vue';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import PageHeader from '../layout/PageHeader.vue';
import RoleDrawer from '../features/roles/RoleDrawer.vue';
import RoleList from '../features/roles/RoleList.vue';
import type { Role } from '../features/roles/types';
import { useRoles } from '../features/roles/useRoles';
import { useDrawerUrl } from '../lib/composables/useDrawerUrl';
import { useNotify } from '../lib/composables/useNotify';
import { useCurrentUser } from '../features/accounts/useCurrentUser';

const { state, retry, reload } = useRoles();
const drawer = useDrawerUrl('/roles', 'id');
const notify = useNotify();
const { can } = useCurrentUser();

const roles = computed(() => (state.value.status === 'loaded' ? state.value.data : []));
const emptyText = computed(() => (state.value.status === 'failed' ? 'Roles could not be loaded' : undefined));

function created(role: Role) {
  notify.saved(`${role.name} added`);
  drawer.openDetails(role.id);
  reload();
}

function changed(role: Role) {
  notify.saved(`${role.name} saved`);
  reload();
}

function deleted(role: Role) {
  notify.saved(`${role.name} deleted`);
  drawer.close();
  reload();
}
</script>

<template>
  <PageHeader title="Roles" description="What each group of people can do. Every user has one role.">
    <template #actions>
      <UButton v-if="can('ManageRoles')" icon="i-lucide-shield-plus" @click="drawer.openCreate">Add role</UButton>
    </template>
  </PageHeader>
  <LoadErrorAlert
    v-if="state.status === 'failed'"
    message="Couldn't load the roles."
    :error="state.error"
    @retry="retry"
  />
  <RoleList
    :roles="roles"
    :loading="state.status === 'loading'"
    :empty-text="emptyText"
    @open="(role: Role) => drawer.openDetails(role.id)"
  />
  <RoleDrawer
    :view="drawer.view.value"
    @close="drawer.close"
    @created="created"
    @changed="changed"
    @deleted="deleted"
  />
</template>
