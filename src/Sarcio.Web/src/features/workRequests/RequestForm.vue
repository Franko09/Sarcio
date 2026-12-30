<script setup lang="ts">
import { useCurrentUser } from '../accounts/useCurrentUser';
import { computed } from 'vue';
import AppChip from '../../components/controls/AppChip.vue';
import FormActions from '../../components/controls/FormActions.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useForm } from '../../lib/composables/useForm';
import AssetPicker from '../assets/AssetPicker.vue';
import UserPicker from '../users/UserPicker.vue';
import { priorityAppearance } from './requestAppearance';
import { requestLimits, validateRequest } from './rules';
import { prioritiesByUrgency } from './types';
import type { Priority, WorkRequest, WorkRequestValues } from './types';

const props = defineProps<{
  initialValues: WorkRequestValues;
  /** Editing adds "Assigned to", for giving the request to a technician. */
  mode: 'create' | 'edit';
  submitLabel: string;
  /** Sends the values to the API and returns the saved request. Throws an ApiError when refused. */
  onSubmit: (values: WorkRequestValues) => Promise<WorkRequest>;
}>();

const emit = defineEmits<{
  saved: [request: WorkRequest];
  /** Leaves the form; asked first when there are unsaved changes. */
  cancel: [];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
  initialValues: props.initialValues,
  validate: validateRequest,
  onSubmit: props.onSubmit,
  onSaved: (request) => emit('saved', request),
  onCancel: () => emit('cancel'),
});

const priorityItems = prioritiesByUrgency.map((value) => ({ value, label: priorityAppearance[value].label }));
const priority = computed({
  get: () => values.value.priority,
  set: (value: Priority) => change('priority', value),
});
const assigned = !!props.initialValues.technicianId;
// Only those who may assign see who it is assigned to here; the drawer still shows it.
const { can } = useCurrentUser();
</script>

<!--
  The form to report a request or correct one. Checks the rules before sending, shows the API's
  errors under each field, and asks before leaving with unsaved changes (see useForm).
-->
<template>
  <form novalidate class="flex flex-1 flex-col gap-5" @submit="submit">
    <UFormField label="Title" required :error="errorFor('title')">
      <UInput
        :model-value="values.title"
        autofocus
        placeholder="What's wrong, in a few words"
        :maxlength="requestLimits.title"
        class="w-full"
        @update:model-value="(value: string) => change('title', value)"
      />
    </UFormField>

    <UFormField label="Asset" required :error="errorFor('assetTag')">
      <AssetPicker
        :model-value="values.assetTag"
        :keep-tag="initialValues.assetTag"
        @update:model-value="(tag: string) => change('assetTag', tag)"
      />
    </UFormField>

    <UFormField label="Priority" :error="errorFor('priority')">
      <USelect v-model="priority" :items="priorityItems" class="w-full">
        <template #default>
          <AppChip :appearance="priorityAppearance[values.priority]" />
        </template>
        <template #item-label="{ item }">
          <AppChip :appearance="priorityAppearance[item.value]" />
        </template>
      </USelect>
    </UFormField>

    <UFormField
      label="Description"
      :error="errorFor('description')"
      :help="`${values.description.length} / ${requestLimits.description}`"
    >
      <UTextarea
        :model-value="values.description"
        :rows="4"
        autoresize
        placeholder="Symptoms, when it started, what you already tried"
        :maxlength="requestLimits.description"
        class="w-full"
        @update:model-value="(value: string) => change('description', value)"
      />
    </UFormField>

    <!-- When editing, the reporter it has stays shown even if since deactivated; it can change, not go. -->
    <UFormField label="Reported by" required :error="errorFor('reportedById')">
      <UserPicker
        :model-value="values.reportedById"
        placeholder="Search by name"
        :keep-id="initialValues.reportedById || undefined"
        :disable-clearable="mode === 'edit'"
        @update:model-value="(id: string) => change('reportedById', id)"
      />
    </UFormField>

    <!-- The technician it has stays shown, even if no longer active; once assigned, it can only change. -->
    <UFormField
      v-if="mode === 'edit' && can('AssignRequests')"
      label="Assigned to"
      :error="errorFor('technicianId')"
      :help="assigned ? undefined : 'Optional: leave empty to assign it later.'"
    >
      <UserPicker
        :model-value="values.technicianId"
        :placeholder="assigned ? 'Search technicians by name' : 'Unassigned: search technicians'"
        takes-repairs
        :keep-id="initialValues.technicianId || undefined"
        :disable-clearable="assigned"
        @update:model-value="(id: string) => change('technicianId', id)"
      />
    </UFormField>

    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't save the request."
      conflict-message="This request was changed by someone else. Reload to see their changes, then edit again."
      @reload="$emit('reload')"
    />

    <FormActions :submit-label="submitLabel" :saving="saving" :discard-dialog="discardDialog" @cancel="cancel" />
  </form>
</template>
