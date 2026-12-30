<script setup lang="ts">
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import DiscardChangesDialog from '../../components/dialogs/DiscardChangesDialog.vue';
import { useForm } from '../../lib/composables/useForm';
import type { Role } from '../roles/types';
import { updateSignInSettings } from './api';
import { mfaRequirementLabels, toggleRole, validateSignInSettings } from './rules';
import { mfaRequirements } from './types';
import type { MfaRequirement, SignInSettings } from './types';
import { valuesOf } from './values';

const props = defineProps<{
  settings: SignInSettings;
  roles: Role[];
}>();

const emit = defineEmits<{ saved: [settings: SignInSettings]; reload: [] }>();

const initialValues = valuesOf(props.settings);
const { values, change, errorFor, submit, saving, saveError, isDirty, cancel, discardDialog } = useForm({
  initialValues,
  validate: validateSignInSettings,
  onSubmit: (changed) => updateSignInSettings(changed, props.settings.version),
  onSaved: (saved) => emit('saved', saved),
  onCancel: () => {
    values.value = { ...initialValues, mfaRoleIds: [...initialValues.mfaRoleIds] };
  },
});

const choices = mfaRequirements.map((value) => ({ value, ...mfaRequirementLabels[value] }));
const allRoleIds = props.roles.map((role) => role.id);
</script>

<!-- Who must use MFA: nobody, everyone, or people with chosen roles. -->
<template>
  <form novalidate class="flex flex-col gap-5" @submit="submit">
    <URadioGroup
      :model-value="values.mfaRequirement"
      legend="Who must use MFA"
      :items="choices"
      @update:model-value="change('mfaRequirement', $event as MfaRequirement)"
    />

    <fieldset v-if="values.mfaRequirement === 'ChosenRoles'" class="flex flex-col gap-2 pl-6">
      <legend class="mb-2 text-sm font-medium text-highlighted">Roles</legend>
      <UCheckbox
        v-for="role in roles"
        :id="`mfa-role-${role.id}`"
        :key="role.id"
        :model-value="values.mfaRoleIds.includes(role.id)"
        :label="role.name"
        @update:model-value="change('mfaRoleIds', toggleRole(values.mfaRoleIds, role.id, $event === true, allRoleIds))"
      />
      <p v-if="errorFor('mfaRoleIds')" class="text-sm text-error">{{ errorFor('mfaRoleIds') }}</p>
    </fieldset>

    <p class="text-sm text-muted">
      People newly required set MFA up before going any further, starting with their next click in Sarcio.
    </p>

    <SaveErrorAlert
      v-if="saveError"
      :error="saveError"
      failure="Couldn't save the sign-in settings."
      conflict-message="Someone else changed the sign-in settings."
      @reload="emit('reload')"
    />
    <div class="flex gap-2">
      <UButton type="submit" :loading="saving" :disabled="!isDirty">Save</UButton>
      <UButton color="neutral" variant="outline" :disabled="saving || !isDirty" @click="cancel">Undo changes</UButton>
    </div>
    <DiscardChangesDialog
      :open="discardDialog.open.value"
      @keep-editing="discardDialog.keepEditing"
      @discard="discardDialog.discard"
    />
  </form>
</template>
