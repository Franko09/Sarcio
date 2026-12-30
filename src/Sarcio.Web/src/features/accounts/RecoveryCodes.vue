<script setup lang="ts">
import { ref } from 'vue';
import { recoveryCodesText } from './mfaRules';

const props = defineProps<{
  codes: readonly string[];
  /** Whose codes, for the file name and its first line. */
  account: string;
}>();

const copied = ref(false);

async function copy() {
  await navigator.clipboard.writeText(props.codes.join('\n'));
  copied.value = true;
}

function download() {
  const url = URL.createObjectURL(new Blob([recoveryCodesText(props.codes, props.account)], { type: 'text/plain' }));
  const link = Object.assign(document.createElement('a'), { href: url, download: 'sarcio-recovery-codes.txt' });
  link.click();
  URL.revokeObjectURL(url);
}
</script>

<!-- Recovery codes, shown once: each signs in once without the app. Copy or download them to keep. -->
<template>
  <div class="flex flex-col gap-3">
    <UAlert
      color="warning"
      variant="subtle"
      icon="i-lucide-key-round"
      title="Keep these codes somewhere safe"
      description="Each one signs you in once if you don't have your phone. They won't be shown again."
    />
    <ul
      class="grid grid-cols-2 gap-x-6 gap-y-1 rounded-lg border border-default p-4 font-mono text-sm"
      aria-label="Recovery codes"
    >
      <li v-for="code in codes" :key="code">{{ code }}</li>
    </ul>
    <div class="flex flex-wrap gap-2">
      <UButton color="neutral" variant="outline" :icon="copied ? 'i-lucide-check' : 'i-lucide-copy'" @click="copy">
        {{ copied ? 'Copied' : 'Copy' }}
      </UButton>
      <UButton color="neutral" variant="outline" icon="i-lucide-download" @click="download">Download</UButton>
    </div>
  </div>
</template>
