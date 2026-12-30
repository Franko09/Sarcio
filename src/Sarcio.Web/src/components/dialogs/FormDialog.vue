<script setup lang="ts">
import { ref, watch } from 'vue';

const props = defineProps<{
  open: boolean;
  title: string;
  /** What the form is for, under the title. */
  description: string;
}>();

defineEmits<{
  /** Closes without saving; refused while saving. */
  close: [];
}>();

defineSlots<{
  /** The form, mounted only while open so each opening starts afresh; it says when it is saving. */
  default(props: { saving: boolean; setSaving: (saving: boolean) => void }): unknown;
}>();

const saving = ref(false);
watch(
  () => props.open,
  (open) => {
    if (!open) saving.value = false;
  },
);
const setSaving = (value: boolean) => (saving.value = value);
</script>

<!-- A small dialog holding a form, e.g. the reason to cancel a request; it can't be closed mid-save. -->
<template>
  <UModal
    :open="open"
    :title="title"
    :description="description"
    :dismissible="!saving"
    :close="false"
    @update:open="(value: boolean) => !value && $emit('close')"
  >
    <template #body>
      <slot :saving="saving" :set-saving="setSaving" />
    </template>
  </UModal>
</template>
