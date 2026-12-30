<script setup lang="ts">
import { computed } from 'vue';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import PageHeader from '../layout/PageHeader.vue';
import type { AssetChange } from '../features/assets/actions';
import AssetDrawer from '../features/assets/AssetDrawer.vue';
import AssetFilterBar from '../features/assets/AssetFilterBar.vue';
import AssetList from '../features/assets/AssetList.vue';
import { createAssetPredicate, locationsOf } from '../features/assets/filters';
import type { Asset } from '../features/assets/types';
import { useAssetFilters } from '../features/assets/useAssetFilters';
import { useAssets } from '../features/assets/useAssets';
import { useDrawerUrl } from '../lib/composables/useDrawerUrl';
import { useNotify } from '../lib/composables/useNotify';
import { useCurrentUser } from '../features/accounts/useCurrentUser';

const { state, retry, reload } = useAssets();
const { filters, changeFilters, clearFilters, isDefault } = useAssetFilters();
const drawer = useDrawerUrl('/equipment', 'tag');
const notify = useNotify();
const { can } = useCurrentUser();

const assets = computed(() => (state.value.status === 'loaded' ? state.value.data : []));
const locations = computed(() => locationsOf(assets.value));
const visibleAssets = computed(() => assets.value.filter(createAssetPredicate(filters.value)));
const emptyText = computed(() => {
  if (state.value.status === 'failed') return 'Equipment could not be loaded';
  return assets.value.length > 0 ? 'No equipment matches these filters' : undefined;
});

function created(asset: Asset) {
  notify.saved(`${asset.assetTag} added`);
  drawer.openDetails(asset.assetTag);
  reload();
}

function changed(asset: Asset, change: AssetChange) {
  notify.saved(`${asset.assetTag} ${change}`);
  reload();
}

function deleted(asset: Asset) {
  notify.saved(`${asset.assetTag} deleted`);
  drawer.close();
  reload();
}
</script>

<template>
  <PageHeader title="Equipment" description="The shop's machines and facilities that requests can be raised against.">
    <template #actions>
      <UButton v-if="can('ManageEquipment')" icon="i-lucide-plus" @click="drawer.openCreate">Add equipment</UButton>
    </template>
  </PageHeader>
  <LoadErrorAlert
    v-if="state.status === 'failed'"
    message="Couldn't load the equipment."
    :error="state.error"
    @retry="retry"
  />
  <AssetFilterBar
    :filters="filters"
    :locations="locations"
    :can-clear="!isDefault"
    @change="changeFilters"
    @clear="clearFilters"
  />
  <AssetList
    :assets="visibleAssets"
    :loading="state.status === 'loading'"
    :empty-text="emptyText"
    @open="(asset: Asset) => drawer.openDetails(asset.assetTag)"
  />
  <AssetDrawer
    :view="drawer.view.value"
    :locations="locations"
    @close="drawer.close"
    @created="created"
    @changed="changed"
    @deleted="deleted"
  />
</template>
