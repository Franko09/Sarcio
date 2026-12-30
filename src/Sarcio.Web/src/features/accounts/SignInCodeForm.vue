<script setup lang="ts">
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useForm } from '../../lib/composables/useForm';
import { signInWithCode } from './api';
import { isCodeStepExpired, mfaLimits, validateCode } from './mfaRules';
import type { CurrentUser, SignInResult } from './types';
import { emptyCodeValues } from './values';

const emit = defineEmits<{ signedIn: [user: CurrentUser]; expired: [] }>();

const { values, change, errorFor, submit, saving, saveError } = useForm({
  initialValues: emptyCodeValues,
  validate: validateCode,
  onSubmit: async (code) => {
    try {
      return await signInWithCode(code);
    } catch (error) {
      // Too long since the password: back to it, where the reason is shown.
      if (isCodeStepExpired(error)) emit('expired');
      throw error;
    }
  },
  onSaved: (result: SignInResult) => {
    if (result.user) emit('signedIn', result.user);
  },
  askBeforeLeaving: false,
});
</script>

<!-- The second step for someone who uses MFA: a code from their app, or one of their recovery codes. -->
<template>
  <form novalidate class="flex flex-col gap-5" @submit="submit">
    <UFormField
      label="Code"
      help="The 6-digit code from your authenticator app, or one of your recovery codes."
      :error="errorFor('code')"
    >
      <UInput
        :model-value="values.code"
        autocomplete="one-time-code"
        autofocus
        :maxlength="20"
        class="w-full"
        @update:model-value="change('code', String($event))"
      />
    </UFormField>
    <UCheckbox
      :model-value="values.rememberDevice"
      :label="`Remember this device for ${mfaLimits.rememberDays} days`"
      description="Skip the code when you sign in on this browser."
      @update:model-value="change('rememberDevice', $event === true)"
    />
    <SaveErrorAlert v-if="saveError" :error="saveError" failure="Couldn't sign in." />
    <UButton type="submit" block :loading="saving" icon="i-lucide-shield-check">Verify</UButton>
  </form>
</template>
