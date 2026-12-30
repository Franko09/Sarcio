<script setup lang="ts">
import { computed } from 'vue';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import PageHeader from '../layout/PageHeader.vue';
import { changeMessage } from '../features/workRequests/changes';
import { assetsOf, assigneesOf, createRequestPredicate, reportersOf } from '../features/workRequests/filters';
import RequestDrawer from '../features/workRequests/RequestDrawer.vue';
import RequestFilterBar from '../features/workRequests/RequestFilterBar.vue';
import RequestList from '../features/workRequests/RequestList.vue';
import type { RequestChange, WorkRequest } from '../features/workRequests/types';
import { useRequestFilters } from '../features/workRequests/useRequestFilters';
import { useRequests } from '../features/workRequests/useRequests';
import { useDrawerUrl } from '../lib/composables/useDrawerUrl';
import { useNotify } from '../lib/composables/useNotify';
import { useCurrentUser } from '../features/accounts/useCurrentUser';

const { state, retry, reload } = useRequests();
const { filters, changeFilters, clearFilters, isDefault } = useRequestFilters();
const drawer = useDrawerUrl('/requests', 'number');
const notify = useNotify();
const { can } = useCurrentUser();

const requests = computed(() => (state.value.status === 'loaded' ? state.value.data : []));
const visibleRequests = computed(() => requests.value.filter(createRequestPredicate(filters.value)));
const allAssets = computed(() => assetsOf(requests.value));
const allReporters = computed(() => reportersOf(requests.value));
const allAssignees = computed(() => assigneesOf(requests.value));
const emptyText = computed(() => {
  if (state.value.status === 'failed') return 'Requests could not be loaded';
  return requests.value.length > 0 ? 'No requests match these filters' : undefined;
});

function created(request: WorkRequest) {
  notify.saved(`${request.number} reported`);
  drawer.openDetails(request.number);
  reload();
}

function changed(request: WorkRequest, change: RequestChange) {
  notify.saved(changeMessage(request, change));
  reload();
}
</script>

<template>
  <PageHeader title="Requests" description="Equipment breakdowns reported on the shop floor, from report to repair.">
    <template #actions>
      <UButton v-if="can('ReportRequests')" icon="i-lucide-plus" @click="drawer.openCreate">New request</UButton>
    </template>
  </PageHeader>
  <LoadErrorAlert
    v-if="state.status === 'failed'"
    message="Couldn't load the requests."
    :error="state.error"
    @retry="retry"
  />
  <RequestFilterBar
    :filters="filters"
    :assets="allAssets"
    :reporters="allReporters"
    :assignees="allAssignees"
    :can-clear="!isDefault"
    @change="changeFilters"
    @clear="clearFilters"
  />
  <RequestList
    :requests="visibleRequests"
    :loading="state.status === 'loading'"
    :empty-text="emptyText"
    @open="(request: WorkRequest) => drawer.openDetails(request.number)"
  />
  <RequestDrawer :view="drawer.view.value" @close="drawer.close" @created="created" @changed="changed" />
</template>
