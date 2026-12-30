<script setup lang="ts">
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useDialogForm } from '../../lib/composables/useDialogForm';
import UserPicker from '../users/UserPicker.vue';
import { assignRequest } from './api';
import type { WorkRequest } from './types';

const props = defineProps<{
  /** The request to assign, as the user sees it; its version guards against changes they haven't seen. */
  request: WorkRequest;
  saving: boolean;
  setSaving: (saving: boolean) => void;
}>();

const emit = defineEmits<{
  /** Closes without assigning. */
  close: [];
  assigned: [request: WorkRequest];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const technicianOnly = ['Technician'] as const;
const current = props.request.assignedTo;
const action = current ? 'Reassign' : 'Assign';
const {
  value: technicianId,
  change,
  error,
  saveError,
  submit,
} = useDialogForm({
  initialValue: '',
  field: 'technicianId',
  validate: (id) => (id ? undefined : 'Choose a technician.'),
  onSubmit: (id) => assignRequest(props.request.number, id, props.request.version),
  onSaved: (assigned) => emit('assigned', assigned),
  setSaving: props.setSaving,
});
</script>

<!-- Picks the technician to give a request to, or another one when it already has one. -->
<template>
  <form novalidate class="flex flex-col gap-4" @submit="submit">
    <UFormField label="Technician" required :error="error">
      <UserPicker
        :model-value="technicianId"
        placeholder="Search technicians by name"
        :roles="technicianOnly"
        :exclude-id="current?.id"
        autofocus
        @update:model-value="change"
      />
    </UFormField>
    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't assign the request."
      conflict-message="This request was changed by someone else. Reload to see their changes, then decide again."
      @reload="$emit('reload')"
    />
    <div class="flex justify-end gap-2">
      <UButton color="neutral" variant="outline" :disabled="saving" @click="$emit('close')">Cancel</UButton>
      <UButton type="submit" :loading="saving">{{ action }}</UButton>
    </div>
  </form>
</template>
