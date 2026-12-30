<script setup lang="ts">
import PasswordInput from '../../components/controls/PasswordInput.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useForm } from '../../lib/composables/useForm';
import { setUpAccount } from './api';
import { isSetupLinkInvalid, passwordLimits, validateSetup } from './rules';
import type { CurrentUser, SetupLink, SetupValues } from './types';
import { emptySetupValues } from './values';

const props = defineProps<{
  link: SetupLink;
  /** Who the link is for, so a password manager saves the password under their email. */
  user: CurrentUser;
}>();

const emit = defineEmits<{
  signedIn: [user: CurrentUser];
  /** The link stopped working meanwhile, e.g. an administrator made a newer one. */
  linkInvalid: [];
}>();

const { values, change, errorFor, submit, saving, saveError } = useForm({
  initialValues: emptySetupValues,
  validate: validateSetup,
  onSubmit: async (values: SetupValues) => {
    try {
      return await setUpAccount(props.link, values.password);
    } catch (error) {
      if (isSetupLinkInvalid(error)) emit('linkInvalid');
      throw error;
    }
  },
  onSaved: (user) => emit('signedIn', user),
  askBeforeLeaving: false,
});
</script>

<!-- Choosing a password, typed twice. -->
<template>
  <form novalidate class="flex flex-col gap-5" @submit="submit">
    <!-- Lets a password manager save the new password under the right email. -->
    <input type="email" autocomplete="username" :value="user.email ?? ''" class="hidden" readonly tabindex="-1" />
    <UFormField
      label="New password"
      :help="`At least ${passwordLimits.min} characters. A few words you'll remember work well.`"
      :error="errorFor('password')"
    >
      <PasswordInput
        :model-value="values.password"
        autocomplete="new-password"
        autofocus
        :maxlength="passwordLimits.max"
        @update:model-value="change('password', $event)"
      />
    </UFormField>
    <UFormField label="Type it again" :error="errorFor('confirmation')">
      <PasswordInput
        :model-value="values.confirmation"
        autocomplete="new-password"
        :maxlength="passwordLimits.max"
        @update:model-value="change('confirmation', $event)"
      />
    </UFormField>
    <SaveErrorAlert v-if="saveError" :error="saveError" failure="Couldn't set the password." />
    <UButton type="submit" block :loading="saving" icon="i-lucide-key-round">Set password and sign in</UButton>
  </form>
</template>
