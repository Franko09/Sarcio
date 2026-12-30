<script setup lang="ts">
import { ref } from 'vue';
import LoadErrorAlert from '../../components/alerts/LoadErrorAlert.vue';
import AppChip from '../../components/controls/AppChip.vue';
import ConfirmDialog from '../../components/dialogs/ConfirmDialog.vue';
import { useAsync } from '../../lib/composables/useAsync';
import { useNotify } from '../../lib/composables/useNotify';
import { createRecoveryCodes, fetchMfa, turnOffMfa } from './api';
import { mfaAppearance } from './mfaAppearance';
import { mfaLimits } from './mfaRules';
import MfaSetupPanel from './MfaSetupPanel.vue';
import RecoveryCodes from './RecoveryCodes.vue';
import { useCurrentUser } from './useCurrentUser';

const notify = useNotify();
const { currentUser } = useCurrentUser();
const { state, retry, reload, setData } = useAsync(fetchMfa);

const settingUp = ref(false);
const confirming = ref<'codes' | 'off'>();
const newCodes = ref<string[]>();

function setUpDone() {
  settingUp.value = false;
  reload();
  notify.saved('MFA is on');
}

async function makeNewCodes() {
  newCodes.value = await createRecoveryCodes();
  confirming.value = undefined;
  reload();
}

async function turnOff() {
  setData(await turnOffMfa());
  confirming.value = undefined;
  newCodes.value = undefined;
  notify.saved('MFA is off');
}
</script>

<!-- The signed-in user's MFA: its status, and turning it on or off or making new recovery codes. -->
<template>
  <UCard>
    <template #header>
      <div class="flex items-center justify-between gap-3">
        <div>
          <h2 class="text-lg font-semibold text-highlighted">Multi-factor authentication (MFA)</h2>
          <p class="text-sm text-muted">After your password, sign-in asks for a code from an app on your phone.</p>
        </div>
        <AppChip v-if="state.status === 'loaded'" :appearance="mfaAppearance(state.data.isOn)" />
      </div>
    </template>

    <LoadErrorAlert
      v-if="state.status === 'failed'"
      message="Couldn't load your MFA."
      :error="state.error"
      @retry="retry"
    />
    <USkeleton v-else-if="state.status === 'loading'" class="h-16 w-full" />
    <template v-else>
      <MfaSetupPanel
        v-if="settingUp"
        :account="currentUser?.email ?? currentUser?.name ?? ''"
        @done="setUpDone"
        @cancel="settingUp = false"
      />
      <div v-else-if="!state.data.isOn" class="flex flex-col items-start gap-3">
        <p class="text-sm">MFA keeps your account safe even if someone learns your password.</p>
        <UButton icon="i-lucide-shield-plus" @click="settingUp = true">Turn on MFA</UButton>
      </div>
      <div v-else class="flex flex-col gap-4">
        <p class="text-sm">
          {{ state.data.recoveryCodesLeft }} of {{ mfaLimits.recoveryCodes }} recovery codes left.
          <span v-if="state.data.isRequired" class="text-muted">Your role requires MFA, so it stays on.</span>
        </p>
        <RecoveryCodes v-if="newCodes" :codes="newCodes" :account="currentUser?.email ?? currentUser?.name ?? ''" />
        <div class="flex flex-wrap gap-2">
          <UButton color="neutral" variant="outline" icon="i-lucide-refresh-cw" @click="confirming = 'codes'">
            New recovery codes
          </UButton>
          <UButton
            v-if="!state.data.isRequired"
            color="error"
            variant="outline"
            icon="i-lucide-shield-off"
            @click="confirming = 'off'"
          >
            Turn off MFA
          </UButton>
        </div>
      </div>
    </template>

    <ConfirmDialog
      :open="confirming === 'codes'"
      title="Make new recovery codes?"
      explanation="Your current recovery codes will stop working. Keep the new ones somewhere safe."
      confirm-label="Make new codes"
      failure="Couldn't make new recovery codes."
      :on-confirm="makeNewCodes"
      @close="confirming = undefined"
    />
    <ConfirmDialog
      :open="confirming === 'off'"
      title="Turn off MFA?"
      explanation="Sign-in will ask only for your password. Your authenticator app's code and your recovery codes stop working, and remembered devices are forgotten."
      confirm-label="Turn off MFA"
      destructive
      failure="Couldn't turn off MFA."
      :on-confirm="turnOff"
      @close="confirming = undefined"
    />
  </UCard>
</template>
