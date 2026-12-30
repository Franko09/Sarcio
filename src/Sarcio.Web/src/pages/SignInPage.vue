<script setup lang="ts">
import { computed, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { returnPath } from '../features/accounts/rules';
import SignInCodeForm from '../features/accounts/SignInCodeForm.vue';
import SignInForm from '../features/accounts/SignInForm.vue';
import type { CurrentUser } from '../features/accounts/types';
import { setCurrentUser } from '../features/accounts/useCurrentUser';
import AccountFrame from '../layout/AccountFrame.vue';

const route = useRoute();
const router = useRouter();
const sessionEnded = computed(() => route.query.ended === '1');
// After a right password, someone who uses MFA enters a code; if that takes too long, the password comes again.
const step = ref<'password' | 'code'>('password');
const codeExpired = ref(false);

function codeNeeded() {
  codeExpired.value = false;
  step.value = 'code';
}

function expired() {
  codeExpired.value = true;
  step.value = 'password';
}

function signedIn(user: CurrentUser) {
  setCurrentUser(user);
  void router.replace(returnPath(route.query.returnTo));
}
</script>

<!-- Where everyone starts; brings them back to the page they asked for. -->
<template>
  <AccountFrame :title="step === 'code' ? 'Enter your code' : 'Sign in to Sarcio'">
    <UAlert
      v-if="codeExpired"
      color="warning"
      variant="subtle"
      icon="i-lucide-timer"
      description="That took too long. Enter your email and password again."
    />
    <UAlert
      v-if="sessionEnded && step === 'password' && !codeExpired"
      color="info"
      variant="subtle"
      icon="i-lucide-info"
      description="Your session ended. Sign in again to continue."
    />
    <SignInCodeForm v-if="step === 'code'" @signed-in="signedIn" @expired="expired" />
    <template v-else>
      <SignInForm @signed-in="signedIn" @code-needed="codeNeeded" />
      <p class="text-sm text-muted">No access yet, or forgot your password? Ask an administrator for a setup link.</p>
    </template>
    <p v-if="step === 'code'" class="text-sm text-muted">
      Lost your phone and your recovery codes? Ask an administrator to reset your MFA.
    </p>
  </AccountFrame>
</template>
