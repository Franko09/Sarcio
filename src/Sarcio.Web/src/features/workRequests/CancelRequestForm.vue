<script setup lang="ts">
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useDialogForm } from '../../lib/composables/useDialogForm';
import { cancelRequest } from './api';
import { requestLimits, validateCancellation } from './rules';
import type { WorkRequest } from './types';

const props = defineProps<{
  /** The request to cancel, as the user sees it; its version guards against changes they haven't seen. */
  request: WorkRequest;
  saving: boolean;
  setSaving: (saving: boolean) => void;
}>();

const emit = defineEmits<{
  /** Closes without cancelling. */
  close: [];
  cancelled: [request: WorkRequest];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const {
  value: reason,
  change,
  error,
  saveError,
  submit,
} = useDialogForm({
  initialValue: '',
  field: 'reason',
  validate: (text) => validateCancellation(text).reason?.[0],
  onSubmit: (text) => cancelRequest(props.request.number, text, props.request.version),
  onSaved: (cancelled) => emit('cancelled', cancelled),
  setSaving: props.setSaving,
});
</script>

<!-- Asks for the reason before cancelling a request. -->
<template>
  <form novalidate class="flex flex-col gap-4" @submit="submit">
    <UFormField label="Reason" required :error="error" :help="`${reason.length} / ${requestLimits.cancellationReason}`">
      <UTextarea
        :model-value="reason"
        autofocus
        :rows="3"
        autoresize
        placeholder="e.g. Not a fault, reported twice, machine retired"
        :maxlength="requestLimits.cancellationReason"
        class="w-full"
        @update:model-value="change"
      />
    </UFormField>
    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't cancel the request."
      conflict-message="This request was changed by someone else. Reload to see their changes, then decide again."
      @reload="$emit('reload')"
    />
    <div class="flex justify-end gap-2">
      <UButton color="neutral" variant="outline" :disabled="saving" @click="$emit('close')">Keep request</UButton>
      <UButton type="submit" color="error" :loading="saving">Cancel request</UButton>
    </div>
  </form>
</template>
