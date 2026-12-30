<script setup lang="ts">
import { useCurrentUser } from '../accounts/useCurrentUser';
import { computed, ref } from 'vue';
import AppChip from '../../components/controls/AppChip.vue';
import DetailItem from '../../components/drawers/DetailItem.vue';
import DetailList from '../../components/drawers/DetailList.vue';
import DetailsSkeleton from '../../components/drawers/DetailsSkeleton.vue';
import DetailText from '../../components/drawers/DetailText.vue';
import DrawerActions from '../../components/drawers/DrawerActions.vue';
import type { ActionCopy } from '../../components/drawers/DrawerActions.vue';
import DrawerHeader from '../../components/drawers/DrawerHeader.vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import { isNotFound } from '../../lib/api';
import { formatDate, formatFullDateTime } from '../../lib/dates';
import { requestsOfAssetUrl } from '../workRequests/filterParams';
import RequestCountsText from '../workRequests/RequestCountsText.vue';
import { assetActions } from './actions';
import type { AssetAction, AssetChange } from './actions';
import { deleteAsset, reactivateAsset, retireAsset, updateAsset } from './api';
import { assetStatusAppearance } from './assetAppearance';
import AssetForm from './AssetForm.vue';
import CategoryLabel from './CategoryLabel.vue';
import type { Asset, AssetValues } from './types';
import { useAsset } from './useAssets';
import { valuesOf } from './values';

const props = defineProps<{
  tag: string;
  /** Locations already recorded, suggested when editing. */
  locations: string[];
}>();

const emit = defineEmits<{
  close: [];
  /** The equipment was edited, retired or reactivated, and saved. */
  changed: [asset: Asset, change: AssetChange];
  deleted: [asset: Asset];
}>();

/** The buttons and confirmations of the drawer's actions. */
const actionCopy: Record<AssetAction, ActionCopy> = {
  retire: {
    label: 'Retire',
    icon: 'i-lucide-archive',
    explanation:
      "It stays in the list as Retired, with its requests, but can't be chosen for new requests. You can reactivate it later.",
    failure: "Couldn't retire the equipment.",
  },
  reactivate: {
    label: 'Reactivate',
    icon: 'i-lucide-archive-restore',
    explanation: 'It goes back in use, so new requests can choose it again.',
    failure: "Couldn't reactivate the equipment.",
  },
  delete: {
    label: 'Delete',
    icon: 'i-lucide-trash-2',
    explanation: "No request uses it, so it can be deleted for good. This can't be undone.",
    failure: "Couldn't delete the equipment.",
    destructive: true,
  },
};

const { state, retry, reload, setData } = useAsset(() => props.tag);
const { can } = useCurrentUser();
const editing = ref(false);
const asset = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));
// The link may spell the tag in lower case; once loaded, show it as it is stored.
const shownTag = computed(() => asset.value?.assetTag ?? props.tag);
const notFound = computed(() => state.value.status === 'failed' && isNotFound(state.value.error));
const heading = computed(() => asset.value?.name ?? (notFound.value ? 'Equipment not found' : 'Equipment'));

const retiredAt = computed(() => (asset.value?.retiredAt ? new Date(asset.value.retiredAt) : undefined));
const statusChip = computed(() => {
  if (!asset.value) return undefined;
  const status = assetStatusAppearance[asset.value.status];
  return retiredAt.value ? { ...status, label: `${status.label} ${formatDate(retiredAt.value)}` } : status;
});

function saved(updated: Asset) {
  editing.value = false;
  setData(updated);
  emit('changed', updated, 'saved');
}

async function runAction(action: AssetAction) {
  const current = asset.value!;
  if (action === 'delete') {
    await deleteAsset(current.assetTag, current.version);
    emit('deleted', current);
    return;
  }
  const change = action === 'retire' ? retireAsset : reactivateAsset;
  const updated = await change(current.assetTag, current.version);
  setData(updated);
  emit('changed', updated, action === 'retire' ? 'retired' : 'reactivated');
}
</script>

<!--
  Everything about one piece of equipment: status, category, where it is, make and notes. It can be
  edited, retired or reactivated, and deleted while no request uses it.
-->
<template>
  <template v-if="asset && editing">
    <DrawerHeader :overline="shownTag" title="Edit equipment" @close="$emit('close')" />
    <!-- A reload brings a new version: start again from its values. -->
    <AssetForm
      :key="asset.version"
      :initial-values="valuesOf(asset)"
      :tag-editable="false"
      submit-label="Save changes"
      :locations="locations"
      :on-submit="(values: AssetValues) => updateAsset(asset!.assetTag, values, asset!.version)"
      @saved="saved"
      @cancel="editing = false"
      @reload="reload"
    />
  </template>

  <template v-else>
    <DrawerHeader :overline="shownTag" :title="heading" :loading="state.status === 'loading'" @close="$emit('close')">
      <template v-if="asset && can('ManageEquipment')" #actions>
        <UButton color="neutral" variant="outline" icon="i-lucide-pencil" @click="editing = true">Edit</UButton>
      </template>
    </DrawerHeader>

    <DetailsSkeleton v-if="state.status === 'loading'" label="Loading equipment" />
    <template v-else-if="state.status === 'failed'">
      <UAlert
        v-if="notFound"
        color="info"
        variant="subtle"
        icon="i-lucide-info"
        :description="`There is no equipment ${tag}. It may have been typed wrong in the link.`"
      />
      <LoadErrorAlert v-else message="Couldn't load this equipment." :error="state.error" @retry="retry" />
    </template>

    <template v-if="asset && statusChip">
      <div class="flex flex-wrap gap-2">
        <AppChip :appearance="statusChip" />
      </div>

      <DetailList>
        <DetailItem label="Category"><CategoryLabel :category="asset.category" /></DetailItem>
        <DetailItem label="Location" :value="asset.location" />
        <DetailItem label="Manufacturer" :value="asset.manufacturer" />
        <DetailItem label="Model" :value="asset.model" />
        <DetailItem label="Serial no." :value="asset.serialNumber" />
        <DetailItem label="Requests">
          <RequestCountsText :counts="asset.requests" :list-url="requestsOfAssetUrl(asset.assetTag)" />
        </DetailItem>
        <DetailItem v-if="retiredAt" label="Retired" :value="formatFullDateTime(retiredAt)" />
      </DetailList>

      <USeparator />

      <DetailText heading="Notes" :text="asset.notes" empty-text="No notes." />

      <DrawerActions
        v-if="can('ManageEquipment')"
        :actions="assetActions(asset)"
        :copy="actionCopy"
        :subject="asset.assetTag"
        conflict-message="This equipment was changed by someone else. Reload to see their changes, then decide again."
        :on-confirm="runAction"
        @reload="reload"
      />
    </template>
  </template>
</template>
