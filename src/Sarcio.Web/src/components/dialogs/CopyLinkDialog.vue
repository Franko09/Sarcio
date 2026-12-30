<script setup lang="ts">
import { useClipboard } from '@vueuse/core';

defineProps<{
  open: boolean;
  title: string;
  /** What the link is for and who to send it to. */
  explanation: string;
  /** The full address to copy. */
  link: string;
}>();

defineEmits<{ close: [] }>();

const { copy, copied, isSupported } = useClipboard({ copiedDuring: 2500 });
</script>

<!-- Shows a link to send someone, with a Copy button; the field can also be selected and copied by hand. -->
<template>
  <UModal
    :open="open"
    :title="title"
    :description="explanation"
    @update:open="(value: boolean) => !value && $emit('close')"
  >
    <template #body>
      <div class="flex gap-2">
        <UInput
          :model-value="link"
          readonly
          aria-label="Link"
          class="min-w-0 flex-1"
          @focus="($event.target as HTMLInputElement).select()"
        />
        <UButton
          v-if="isSupported"
          :icon="copied ? 'i-lucide-check' : 'i-lucide-copy'"
          :color="copied ? 'success' : 'primary'"
          @click="copy(link)"
        >
          {{ copied ? 'Copied' : 'Copy' }}
        </UButton>
      </div>
    </template>
    <template #footer>
      <div class="flex w-full justify-end">
        <UButton color="neutral" variant="outline" @click="$emit('close')">Done</UButton>
      </div>
    </template>
  </UModal>
</template>
