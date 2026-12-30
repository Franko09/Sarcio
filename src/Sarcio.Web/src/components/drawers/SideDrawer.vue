<script setup lang="ts">
import { provide, ref, watch } from 'vue';
import { drawerTitleKey } from './drawerTitle';
import { drawerViewKey } from '../../lib/composables/useDrawerUrl';
import type { DrawerView } from '../../lib/composables/useDrawerUrl';

const props = defineProps<{
  /** What to show, from useDrawerUrl; the drawer is closed when undefined. */
  view: DrawerView;
}>();

defineEmits<{ close: [] }>();

defineSlots<{
  /** The content for a view; start it with a DrawerHeader, which names the drawer. */
  default(props: { view: NonNullable<DrawerView> }): unknown;
}>();

// Keep showing the last content while the drawer slides out after closing.
const shown = ref(props.view);
watch(
  () => props.view,
  (view) => {
    if (view) shown.value = view;
  },
);
const title = ref('');
provide(drawerTitleKey, title);
</script>

<!-- A drawer that slides in from the right over a list, full width on a phone. -->
<template>
  <USlideover
    :open="view !== undefined"
    :title="title || 'Details'"
    :ui="{ content: 'w-full sm:max-w-[480px]' }"
    @update:open="(open: boolean) => !open && $emit('close')"
  >
    <template #content>
      <!-- A new key starts the content afresh, e.g. a form's values. -->
      <div v-if="shown" :key="drawerViewKey(shown)" class="flex h-full flex-col gap-4 overflow-y-auto p-6">
        <slot :view="shown" />
      </div>
    </template>
  </USlideover>
</template>
