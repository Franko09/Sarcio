<script setup lang="ts">
import { computed } from 'vue';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import { useRoles } from '../features/roles/useRoles';
import { fetchSignInSettings } from '../features/settings/api';
import SignInSettingsForm from '../features/settings/SignInSettingsForm.vue';
import type { SignInSettings } from '../features/settings/types';
import PageHeader from '../layout/PageHeader.vue';
import { useAsync } from '../lib/composables/useAsync';
import { useNotify } from '../lib/composables/useNotify';

const notify = useNotify();
const settings = useAsync(fetchSignInSettings);
const roles = useRoles();
const failed = computed(() =>
  settings.state.value.status === 'failed'
    ? settings.state.value.error
    : roles.state.value.status === 'failed'
      ? roles.state.value.error
      : undefined,
);

function saved(changed: SignInSettings) {
  settings.setData(changed);
  notify.saved('MFA settings saved');
}

function retry() {
  settings.retry();
  roles.retry();
}
</script>

<!-- App-wide settings, one card per section: for now, who must use multi-factor authentication. -->
<template>
  <PageHeader title="Settings" description="How Sarcio works for everyone." />
  <LoadErrorAlert v-if="failed" message="Couldn't load the settings." :error="failed" @retry="retry" />
  <UCard v-else class="max-w-2xl">
    <template #header>
      <h2 class="text-lg font-semibold text-highlighted">Multi-factor authentication (MFA)</h2>
      <p class="text-sm text-muted">
        After their password, people enter a code from an authenticator app on their phone.
      </p>
    </template>
    <SignInSettingsForm
      v-if="settings.state.value.status === 'loaded' && roles.state.value.status === 'loaded'"
      :key="settings.state.value.data.version"
      :settings="settings.state.value.data"
      :roles="roles.state.value.data"
      @saved="saved"
      @reload="settings.reload"
    />
    <USkeleton v-else class="h-40 w-full" />
  </UCard>
</template>
