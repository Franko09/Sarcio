<script setup lang="ts">
import { computed } from 'vue';
import { useCurrentUser } from '../accounts/useCurrentUser';
import FormActions from '../../components/controls/FormActions.vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import SuggestingInput from '../../components/controls/SuggestingInput.vue';
import { useForm } from '../../lib/composables/useForm';
import { userLimits, validateUser } from './rules';
import { isWithin } from '../roles/rules';
import { useRoles } from '../roles/useRoles';
import type { User, UserValues } from './types';

const props = defineProps<{
  initialValues: UserValues;
  submitLabel: string;
  /** Teams already recorded, offered as suggestions so the same team is spelled the same way. */
  teams: readonly string[];
  /** Sends the values to the API and returns the saved user. Throws an ApiError when refused. */
  onSubmit: (values: UserValues) => Promise<User>;
}>();

const emit = defineEmits<{
  saved: [user: User];
  /** Leaves the form; asked first when there are unsaved changes. */
  cancel: [];
  /** Loads the latest version after someone else saved first. */
  reload: [];
}>();

const { values, change, errorFor, submit, saving, saveError, cancel, discardDialog } = useForm({
  initialValues: props.initialValues,
  validate: validateUser,
  onSubmit: props.onSubmit,
  onSaved: (user) => emit('saved', user),
  onCancel: () => emit('cancel'),
});

// Nobody gives a role with permissions they don't have; the one already given stays listed.
const { permissions: held } = useCurrentUser();
const { state: roles, retry: retryRoles } = useRoles();
const roleItems = computed(() =>
  (roles.value.status === 'loaded' ? roles.value.data : [])
    .filter((r) => isWithin(r.permissions, held.value) || r.id === props.initialValues.roleId)
    .map((r) => ({ value: r.id, label: r.name, description: r.description ?? undefined })),
);
const roleId = computed({
  get: () => values.value.roleId || undefined,
  set: (value: string | undefined) => change('roleId', value ?? ''),
});
</script>

<!--
  The form to add a user or correct one. Checks the rules before sending, shows the API's errors under
  each field, and asks before leaving with unsaved changes (see useForm).
-->
<template>
  <form novalidate class="flex flex-1 flex-col gap-5" @submit="submit">
    <UFormField label="Name" required :error="errorFor('name')">
      <UInput
        :model-value="values.name"
        autofocus
        placeholder="e.g. Dana Roy"
        :maxlength="userLimits.name"
        class="w-full"
        @update:model-value="(value: string) => change('name', value)"
      />
    </UFormField>

    <UFormField
      label="Role"
      required
      :error="errorFor('roleId')"
      help="It sets what they can do, and whether they can be assigned repairs."
    >
      <LoadErrorAlert
        v-if="roles.status === 'failed'"
        message="Couldn't load the roles."
        :error="roles.error"
        @retry="retryRoles"
      />
      <USelect
        v-else
        v-model="roleId"
        :items="roleItems"
        :loading="roles.status === 'loading'"
        placeholder="Choose a role"
        class="w-full"
      />
    </UFormField>

    <UFormField label="Email" :error="errorFor('email')">
      <UInput
        :model-value="values.email"
        type="email"
        autocomplete="off"
        placeholder="e.g. dana.roy@example.com"
        :maxlength="userLimits.email"
        class="w-full"
        @update:model-value="(value: string) => change('email', value)"
      />
    </UFormField>

    <div class="flex flex-col gap-5 sm:flex-row">
      <UFormField label="Phone" :error="errorFor('phone')" help="A number or an extension" class="flex-1">
        <UInput
          :model-value="values.phone"
          type="tel"
          placeholder="e.g. x214"
          :maxlength="userLimits.phone"
          class="w-full"
          @update:model-value="(value: string) => change('phone', value)"
        />
      </UFormField>
      <UFormField label="Team" :error="errorFor('team')" class="flex-1">
        <SuggestingInput
          :model-value="values.team"
          :suggestions="teams"
          placeholder="e.g. Day shift"
          :maxlength="userLimits.team"
          @update:model-value="(value: string) => change('team', value)"
        />
      </UFormField>
    </div>

    <SaveErrorAlert
      v-if="saveError !== undefined"
      :error="saveError"
      failure="Couldn't save the user."
      conflict-message="This user was changed by someone else. Reload to see their changes, then edit again."
      @reload="$emit('reload')"
    />

    <FormActions :submit-label="submitLabel" :saving="saving" :discard-dialog="discardDialog" @cancel="cancel" />
  </form>
</template>
