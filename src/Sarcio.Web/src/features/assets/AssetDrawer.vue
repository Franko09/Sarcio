<script setup lang="ts">
import SideDrawer from '../../components/drawers/SideDrawer.vue';
import type { DrawerView } from '../../lib/composables/useDrawerUrl';
import type { AssetChange } from './actions';
import AssetDetails from './AssetDetails.vue';
import CreateAssetForm from './CreateAssetForm.vue';
import type { Asset } from './types';

defineProps<{
  /** What to show; the drawer is closed when undefined. */
  view: DrawerView;
  /** Locations already recorded, suggested in the form. */
  locations: string[];
}>();

defineEmits<{
  close: [];
  created: [asset: Asset];
  /** Existing equipment was edited, retired or reactivated. */
  changed: [asset: Asset, change: AssetChange];
  deleted: [asset: Asset];
}>();
</script>

<!-- The drawer over the equipment list: one piece of equipment, or the form to add one. -->
<template>
  <SideDrawer :view="view" @close="$emit('close')">
    <template #default="{ view: shown }">
      <AssetDetails
        v-if="shown.kind === 'details'"
        :tag="shown.id"
        :locations="locations"
        @close="$emit('close')"
        @changed="(asset, change) => $emit('changed', asset, change)"
        @deleted="(asset) => $emit('deleted', asset)"
      />
      <CreateAssetForm
        v-else
        :locations="locations"
        @close="$emit('close')"
        @created="(asset) => $emit('created', asset)"
      />
    </template>
  </SideDrawer>
</template>
