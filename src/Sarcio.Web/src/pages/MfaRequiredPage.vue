<script setup lang="ts">
import { shallowRef } from 'vue';
import SaveErrorAlert from '../components/alerts/SaveErrorAlert.vue';
import MfaSetupPanel from '../features/accounts/MfaSetupPanel.vue';
import { refreshCurrentUser, useCurrentUser } from '../features/accounts/useCurrentUser';
import PageHeader from '../layout/PageHeader.vue';

const { currentUser } = useCurrentUser();
const refreshError = shallowRef<unknown>();

// Once it's on, the session gets the role's permissions back and the page asked for shows.
async function done() {
  refreshError.value = undefined;
  try {
    await refreshCurrentUser();
  } catch (error) {
    refreshError.value = error;
  }
}
</script>

<!-- Shown in place of every page while the user's role requires MFA and they haven't turned it on. -->
<template>
  <PageHeader
    title="Set up MFA to continue"
    :description="`Your role, ${currentUser?.roleName ?? ''}, requires multi-factor authentication. It takes a minute with an authenticator app on your phone.`"
  />
  <UCard class="max-w-2xl">
    <MfaSetupPanel :account="currentUser?.email ?? currentUser?.name ?? ''" :cancellable="false" @done="done" />
    <SaveErrorAlert
      v-if="refreshError"
      :error="refreshError"
      failure="MFA is on, but the page couldn't continue. Reload it."
      class="mt-4"
    />
  </UCard>
</template>
