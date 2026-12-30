<script setup lang="ts">
import PasswordInput from '../../components/controls/PasswordInput.vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { useForm } from '../../lib/composables/useForm';
import { userLimits } from '../users/rules';
import { signIn } from './api';
import { validateSignIn } from './rules';
import type { CurrentUser, SignInResult } from './types';
import { emptySignInValues } from './values';

const emit = defineEmits<{ signedIn: [user: CurrentUser]; codeNeeded: [] }>();

const { values, change, errorFor, submit, saving, saveError } = useForm({
  initialValues: emptySignInValues,
  validate: validateSignIn,
  onSubmit: signIn,
  onSaved: (result: SignInResult) => (result.user ? emit('signedIn', result.user) : emit('codeNeeded')),
  askBeforeLeaving: false,
});
</script>

<!-- Email and password. A refusal says the same whatever the reason (see SignIn.cs). Someone who uses MFA gets a code step next. -->
<template>
  <form novalidate class="flex flex-col gap-5" @submit="submit">
    <UFormField label="Email" :error="errorFor('email')">
      <UInput
        :model-value="values.email"
        type="email"
        autocomplete="username"
        autofocus
        :maxlength="userLimits.email"
        class="w-full"
        @update:model-value="change('email', String($event))"
      />
    </UFormField>
    <UFormField label="Password" :error="errorFor('password')">
      <PasswordInput
        :model-value="values.password"
        autocomplete="current-password"
        @update:model-value="change('password', $event)"
      />
    </UFormField>
    <UCheckbox
      :model-value="values.keepSignedIn"
      label="Keep me signed in"
      description="On this device, for up to 14 days without using Sarcio."
      @update:model-value="change('keepSignedIn', $event === true)"
    />
    <SaveErrorAlert v-if="saveError" :error="saveError" failure="Couldn't sign in." />
    <UButton type="submit" block :loading="saving" icon="i-lucide-log-in">Sign in</UButton>
  </form>
</template>
