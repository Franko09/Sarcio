<script setup lang="ts">
import { inject, watchEffect } from 'vue';
import { drawerTitleKey } from './drawerTitle';

const props = defineProps<{
  /** Small text above the title, e.g. the request number. */
  overline: string;
  title: string;
  /** Shows a placeholder bar instead of the title while the record loads. */
  loading?: boolean;
}>();

defineEmits<{ close: [] }>();

defineSlots<{
  /** Buttons shown before the close button, such as "Edit". */
  actions?(): unknown;
}>();

// Names the drawer after this title, e.g. "WR-1042 Hydraulic leak".
const drawerTitle = inject(drawerTitleKey, undefined);
watchEffect(() => {
  if (drawerTitle) drawerTitle.value = `${props.overline} ${props.title}`;
});
</script>

<!-- The top of a side drawer: an overline, a title and a close button. -->
<template>
  <div class="flex items-start gap-2">
    <div class="min-w-0 flex-1">
      <p class="text-xs font-medium tracking-wide text-muted uppercase">{{ overline }}</p>
      <USkeleton v-if="loading" class="mt-1 h-7 w-4/5" />
      <h2 v-else class="text-xl font-semibold text-highlighted">{{ title }}</h2>
    </div>
    <slot name="actions" />
    <UButton icon="i-lucide-x" color="neutral" variant="ghost" aria-label="Close" @click="$emit('close')" />
  </div>
</template>
