<script setup lang="ts">
import { computed } from 'vue';
import { assetLabel } from './assetAppearance';
import { useAssets } from './useAssets';

const props = defineProps<{
  /** An asset that may stay chosen though retired: the one a request already has. */
  keepTag?: string;
}>();

/** The chosen asset tag, or '' for none. */
const value = defineModel<string>({ required: true });

const { state, retry } = useAssets();
const items = computed(() =>
  (state.value.status === 'loaded' ? state.value.data : [])
    .filter((asset) => asset.status === 'Active' || asset.assetTag === props.keepTag)
    // Searching matches the label, so by tag or by name.
    .map((asset) => ({ value: asset.assetTag, label: assetLabel(asset) })),
);
const chosen = computed({
  get: () => value.value || undefined,
  set: (tag: string | undefined) => (value.value = tag ?? ''),
});
</script>

<!-- Picks a piece of equipment in use, searching by asset tag or name. Loads the equipment list itself. -->
<template>
  <USelectMenu
    v-model="chosen"
    :items="items"
    value-key="value"
    :loading="state.status === 'loading'"
    placeholder="Search by tag or name, e.g. PRS-03"
    :search-input="{ placeholder: 'Search by tag or name…' }"
    class="w-full"
    @update:open="(open: boolean) => open && state.status === 'failed' && retry()"
  >
    <template #empty>
      {{
        state.status === 'loading'
          ? 'Loading equipment…'
          : state.status === 'failed'
            ? "Couldn't load the equipment."
            : 'No equipment matches.'
      }}
    </template>
  </USelectMenu>
</template>
