<script setup lang="ts">
import { computed } from 'vue';
import FormActions from '../../components/controls/FormActions.vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useForm } from '../../lib/composables/useForm';
import { useCurrentUser } from '../accounts/useCurrentUser';
import PermissionChecklist from './PermissionChecklist.vue';
import { roleLimits, validateRole } from './rules';
import type { Permission, Role, RoleValues } from './types';
import { usePermissionCatalogue } from './useRoles';

const props = defineProps<{
  initialValues: RoleValues;
  submitLabel: string;
  /** The built-in Administrator role: its permissions can't change. */
  isAdministrator?: boolean;
  /** Sends the values to the API and returns the saved role. Throws an ApiError when refused. */
  onSubmit: (values: RoleValues) => Promise<Role>;
}>();

const emit = defineEmits<{
  saved: [role: Role];
  /** Leaves the form; asked first when there are unsaved changes. */
  cancel: [];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
  initialValues: props.initialValues,
  validate: validateRole,
  onSubmit: props.onSubmit,
  onSaved: (role) => emit('saved', role),
  onCancel: () => emit('cancel'),
});

const { state: catalogue, retry } = usePermissionCatalogue();
// Nobody gives what they don't have: those permissions show, but can't be ticked or unticked.
const { permissions: held } = useCurrentUser();
const locked = computed(() =>
  catalogue.value.status === 'loaded'
    ? catalogue.value.data.map((info) => info.permission).filter((permission) => !held.value.includes(permission))
    : [],
);
const ticked = computed({
  get: () => values.value.permissions,
  set: (permissions: Permission[]) => change('permissions', permissions),
});
</script>

<!--
  The form to add a role or change one: name, description and permissions. Checks the rules before
  sending, shows the API's errors under each field, and asks before leaving with unsaved changes.
-->
<template>
  <form novalidate class="flex flex-1 flex-col gap-5" @submit="submit">
    <UFormField label="Name" required :error="errorFor('name')">
      <UInput
        :model-value="values.name"
        autofocus
        placeholder="e.g. Team lead"
        :maxlength="roleLimits.name"
        class="w-full"
        @update:model-value="(value: string) => change('name', value)"
      />
    </UFormField>

    <UFormField label="Description" :error="errorFor('description')" help="Who has it, or what it is for.">
      <UTextarea
        :model-value="values.description"
        :rows="2"
        autoresize
        placeholder="e.g. Leads a shift and assigns its repairs."
        :maxlength="roleLimits.description"
        class="w-full"
        @update:model-value="(value: string) => change('description', value)"
      />
    </UFormField>

    <!-- A group of checkboxes, so a fieldset rather than a form field, which labels a single input. -->
    <fieldset class="flex flex-col gap-2" :aria-describedby="isAdministrator ? 'permissions-help' : undefined">
      <legend class="text-sm font-medium text-default">Permissions</legend>
      <p v-if="isAdministrator" id="permissions-help" class="text-sm text-muted">
        The administrator role always has every permission.
      </p>
      <LoadErrorAlert
        v-if="catalogue.status === 'failed'"
        message="Couldn't load the permissions."
        :error="catalogue.error"
        @retry="retry"
      />
      <USkeleton v-else-if="catalogue.status === 'loading'" class="h-48 w-full" />
      <PermissionChecklist
        v-else
        v-model="ticked"
        :catalogue="catalogue.data"
        :locked="locked"
        locked-hint="You don't have this permission, so you can't give or take it away."
        :disabled="isAdministrator"
        class="mt-2"
      />
      <p v-if="errorFor('permissions')" class="text-sm text-error" role="alert">{{ errorFor('permissions') }}</p>
    </fieldset>

    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't save the role."
      conflict-message="This role was changed by someone else. Reload to see their changes, then edit again."
      @reload="$emit('reload')"
    />

    <FormActions :submit-label="submitLabel" :saving="saving" :discard-dialog="discardDialog" @cancel="cancel" />
  </form>
</template>
