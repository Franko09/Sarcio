<script setup lang="ts">
import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { returnPath } from '../features/accounts/rules';
import SignInForm from '../features/accounts/SignInForm.vue';
import type { CurrentUser } from '../features/accounts/types';
import { setCurrentUser } from '../features/accounts/useCurrentUser';
import AccountFrame from '../layout/AccountFrame.vue';

const route = useRoute();
const router = useRouter();
const sessionEnded = computed(() => route.query.ended === '1');

function signedIn(user: CurrentUser) {
  setCurrentUser(user);
  void router.replace(returnPath(route.query.returnTo));
}
</script>

<!-- Where everyone starts; brings them back to the page they asked for. -->
<template>
  <AccountFrame title="Sign in to Sarcio">
    <UAlert
      v-if="sessionEnded"
      color="info"
      variant="subtle"
      icon="i-lucide-info"
      description="Your session ended. Sign in again to continue."
    />
    <SignInForm @signed-in="signedIn" />
    <p class="text-sm text-muted">No access yet, or forgot your password? Ask an administrator for a setup link.</p>
  </AccountFrame>
</template>
