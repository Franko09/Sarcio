<script setup lang="ts">
import QRCode from 'qrcode';
import { onMounted, ref, shallowRef } from 'vue';
import SaveErrorAlert from '../../components/alerts/SaveErrorAlert.vue';
import { ApiError } from '../../lib/api';
import { confirmMfaSetup, startMfaSetup } from './api';
import { mfaLimits, validateSetupCode } from './mfaRules';
import RecoveryCodes from './RecoveryCodes.vue';
import type { MfaSetup } from './types';

withDefaults(
  defineProps<{
    /** Whose account, for the recovery codes file. */
    account: string;
    /** Offer Cancel; not when MFA must be set up before anything else. */
    cancellable?: boolean;
  }>(),
  { cancellable: true },
);

const emit = defineEmits<{ done: []; cancel: [] }>();

// Scan the key, confirm a code, then keep the recovery codes.
const setup = shallowRef<MfaSetup>();
const qrCode = ref<string>();
const startError = shallowRef<unknown>();
const code = ref('');
const codeError = ref<string>();
const confirming = ref(false);
const confirmError = shallowRef<unknown>();
const recoveryCodes = ref<string[]>();

async function start() {
  startError.value = undefined;
  try {
    setup.value = await startMfaSetup();
    qrCode.value = await QRCode.toDataURL(setup.value.authenticatorUri, { margin: 1, width: 192 });
  } catch (error) {
    startError.value = error;
  }
}

async function confirm(event: Event) {
  event.preventDefault();
  confirmError.value = undefined;
  codeError.value = validateSetupCode(code.value);
  if (codeError.value) return;
  confirming.value = true;
  try {
    recoveryCodes.value = await confirmMfaSetup(code.value);
  } catch (error) {
    if (error instanceof ApiError && error.fieldErrors.code) codeError.value = error.fieldErrors.code[0];
    else confirmError.value = error;
  } finally {
    confirming.value = false;
  }
}

onMounted(start);
</script>

<!-- Turning MFA on: add the key to an authenticator app, confirm a code from it, keep the recovery codes. -->
<template>
  <div class="flex flex-col gap-5">
    <SaveErrorAlert v-if="startError" :error="startError" failure="Couldn't start setting up MFA." />

    <RecoveryCodes v-if="recoveryCodes" :codes="recoveryCodes" :account="account" />
    <template v-else-if="setup">
      <ol class="flex list-decimal flex-col gap-4 pl-5 text-sm">
        <li>
          <p>
            Open an authenticator app on your phone, such as Microsoft Authenticator or Google Authenticator, and scan
            this code.
          </p>
          <img
            v-if="qrCode"
            :src="qrCode"
            alt="QR code to add Sarcio to your authenticator app"
            class="mt-3 size-48 rounded-lg border border-default bg-white"
          />
          <p class="mt-3 text-muted">Can't scan it? Enter this key in the app instead:</p>
          <p class="mt-1 font-mono text-base font-semibold tracking-wide text-highlighted select-all">
            {{ setup.key }}
          </p>
        </li>
        <li>
          <form novalidate class="flex flex-col gap-3" @submit="confirm">
            <UFormField
              label="Code from the app"
              :help="`The ${mfaLimits.codeLength} digits the app shows for Sarcio.`"
              :error="codeError"
            >
              <UInput
                v-model="code"
                autocomplete="one-time-code"
                inputmode="numeric"
                :maxlength="7"
                class="w-40"
                @update:model-value="codeError = undefined"
              />
            </UFormField>
            <SaveErrorAlert v-if="confirmError" :error="confirmError" failure="Couldn't turn on MFA." />
            <div class="flex gap-2">
              <UButton type="submit" :loading="confirming" icon="i-lucide-shield-check">Turn on MFA</UButton>
              <UButton
                v-if="cancellable"
                color="neutral"
                variant="outline"
                :disabled="confirming"
                @click="emit('cancel')"
              >
                Cancel
              </UButton>
            </div>
          </form>
        </li>
      </ol>
    </template>
    <USkeleton v-else-if="!startError" class="h-64 w-full" />

    <div v-if="recoveryCodes">
      <UButton icon="i-lucide-check" @click="emit('done')">I've saved my codes</UButton>
    </div>
  </div>
</template>
