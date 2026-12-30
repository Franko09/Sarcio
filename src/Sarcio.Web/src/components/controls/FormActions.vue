<script setup lang="ts">
import type { DiscardDialog } from '../../lib/composables/useForm';
import DiscardChangesDialog from '../dialogs/DiscardChangesDialog.vue';

defineProps<{
  submitLabel: string;
  saving: boolean;
  /** From useForm: asks before unsaved changes are lost. */
  discardDialog: DiscardDialog;
}>();

defineEmits<{ cancel: [] }>();
</script>

<!-- The buttons at the bottom of a drawer form, Cancel and submit, and the discard-changes question. -->
<template>
  <div class="mt-auto flex justify-end gap-2 pt-2">
    <UButton color="neutral" variant="outline" :disabled="saving" @click="$emit('cancel')">Cancel</UButton>
    <UButton type="submit" :loading="saving">{{ submitLabel }}</UButton>
  </div>
  <DiscardChangesDialog
    :open="discardDialog.open.value"
    @keep-editing="discardDialog.keepEditing"
    @discard="discardDialog.discard"
  />
</template>
