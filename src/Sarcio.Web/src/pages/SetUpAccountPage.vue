<script setup lang="ts">
import { computed, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import LoadErrorAlert from '../components/alerts/LoadErrorAlert.vue';
import { checkSetupLink } from '../features/accounts/api';
import { isSetupLinkInvalid } from '../features/accounts/rules';
import SetUpAccountForm from '../features/accounts/SetUpAccountForm.vue';
import type { CurrentUser, SetupLink } from '../features/accounts/types';
import { setCurrentUser } from '../features/accounts/useCurrentUser';
import AccountFrame from '../layout/AccountFrame.vue';
import { useAsync } from '../lib/composables/useAsync';

const route = useRoute();
const router = useRouter();

const link = computed<SetupLink | undefined>(() => {
  const { user, token } = route.query;
  return typeof user === 'string' && typeof token === 'string' && user && token ? { user, token } : undefined;
});

// A link that stopped working while the form was open, e.g. replaced by a newer one.
const expiredMeanwhile = ref(false);
// Without a link there is nothing to check; the page explains instead.
const { state, retry } = useAsync(
  (signal) => (link.value ? checkSetupLink(link.value, signal) : Promise.reject(new Error('No setup link.'))),
  () => link.value,
);
const invalid = computed(
  () =>
    !link.value || expiredMeanwhile.value || (state.value.status === 'failed' && isSetupLinkInvalid(state.value.error)),
);
const user = computed(() => (state.value.status === 'loaded' ? state.value.data : undefined));

function signedIn(signedInUser: CurrentUser) {
  setCurrentUser(signedInUser);
  void router.replace('/requests');
}
</script>

<!-- Opened from the setup link an administrator sends: the person chooses their password and is signed in. -->
<template>
  <AccountFrame
    :title="user && !invalid ? `Welcome, ${user.name}` : 'Set up your account'"
    :description="user && !invalid ? `Choose a password to sign in to Sarcio as ${user.email}.` : undefined"
  >
    <template v-if="invalid">
      <UAlert
        color="warning"
        variant="subtle"
        icon="i-lucide-link-2-off"
        title="This setup link doesn't work"
        description="It has expired, was already used, or a newer one was made. Ask an administrator for a new link."
      />
      <UButton to="/sign-in" color="neutral" variant="outline" icon="i-lucide-log-in" block>Go to sign-in</UButton>
    </template>
    <USkeleton v-else-if="state.status === 'loading'" class="h-48 w-full" aria-label="Checking the link" />
    <LoadErrorAlert
      v-else-if="state.status === 'failed'"
      message="Couldn't check the setup link."
      :error="state.error"
      @retry="retry"
    />
    <SetUpAccountForm
      v-else-if="user && link"
      :link="link"
      :user="user"
      @signed-in="signedIn"
      @link-invalid="expiredMeanwhile = true"
    />
  </AccountFrame>
</template>
