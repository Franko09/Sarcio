<script setup lang="ts">
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import { createAsset } from './api';
import AssetForm from './AssetForm.vue';
import type { Asset } from './types';
import { emptyAssetValues } from './values';

defineProps<{
  /** Locations already recorded, suggested in the form. */
  locations: string[];
}>();

defineEmits<{ close: []; created: [asset: Asset] }>();
</script>

<!-- Adding a machine or facility to the equipment list: the equipment form, empty. -->
<template>
  <DrawerHeader overline="New equipment" title="Add equipment" @close="$emit('close')" />
  <AssetForm
    :initial-values="emptyAssetValues"
    tag-editable
    submit-label="Add equipment"
    :locations="locations"
    :on-submit="createAsset"
    @saved="(asset: Asset) => $emit('created', asset)"
    @cancel="$emit('close')"
  />
</template>
