<script setup lang="ts">
import { computed } from 'vue';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import PageHeader from '../layout/PageHeader.vue';
import type { UserChange } from '../features/users/actions';
import { createUserPredicate, roleNamesOf, teamsOf } from '../features/users/filters';
import type { User } from '../features/users/types';
import UserDrawer from '../features/users/UserDrawer.vue';
import UserFilterBar from '../features/users/UserFilterBar.vue';
import UserList from '../features/users/UserList.vue';
import { useUserFilters } from '../features/users/useUserFilters';
import { useUsers } from '../features/users/useUsers';
import { useDrawerUrl } from '../lib/composables/useDrawerUrl';
import { useNotify } from '../lib/composables/useNotify';
import { useCurrentUser } from '../features/accounts/useCurrentUser';

const { state, retry, reload } = useUsers();
const { filters, changeFilters, clearFilters, isDefault } = useUserFilters();
const drawer = useDrawerUrl('/users', 'id');
const notify = useNotify();
const { can } = useCurrentUser();

const users = computed(() => (state.value.status === 'loaded' ? state.value.data : []));
const teams = computed(() => teamsOf(users.value));
const roleNames = computed(() => roleNamesOf(users.value));
const visibleUsers = computed(() => users.value.filter(createUserPredicate(filters.value)));
const emptyText = computed(() => {
  if (state.value.status === 'failed') return 'Users could not be loaded';
  return users.value.length > 0 ? 'No users match these filters' : undefined;
});

function created(user: User) {
  notify.saved(`${user.name} added`);
  drawer.openDetails(user.id);
  reload();
}

function changed(user: User, change: UserChange) {
  notify.saved(`${user.name} ${change}`);
  reload();
}

function deleted(user: User) {
  notify.saved(`${user.name} deleted`);
  drawer.close();
  reload();
}
</script>

<template>
  <PageHeader title="Users" description="The people on the shop floor. Each one's role sets what they can do.">
    <template #actions>
      <UButton v-if="can('ManageUsers')" icon="i-lucide-user-plus" @click="drawer.openCreate">Add user</UButton>
    </template>
  </PageHeader>
  <LoadErrorAlert
    v-if="state.status === 'failed'"
    message="Couldn't load the users."
    :error="state.error"
    @retry="retry"
  />
  <UserFilterBar
    :filters="filters"
    :role-names="roleNames"
    :teams="teams"
    :can-clear="!isDefault"
    @change="changeFilters"
    @clear="clearFilters"
  />
  <UserList
    :users="visibleUsers"
    :loading="state.status === 'loading'"
    :empty-text="emptyText"
    @open="(user: User) => drawer.openDetails(user.id)"
  />
  <UserDrawer
    :view="drawer.view.value"
    :teams="teams"
    @close="drawer.close"
    @created="created"
    @changed="changed"
    @deleted="deleted"
  />
</template>
