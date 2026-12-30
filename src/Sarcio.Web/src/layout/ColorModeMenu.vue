<script setup lang="ts">
import type { DropdownMenuItem } from '@nuxt/ui';
import { useColorMode } from '@vueuse/core';
import { computed } from 'vue';

// The same storage Nuxt UI uses, so the choice survives a reload; "auto" follows the system.
const mode = useColorMode({ emitAuto: true });

const choices = [
  { label: 'System', value: 'auto', icon: 'i-lucide-monitor' },
  { label: 'Light', value: 'light', icon: 'i-lucide-sun' },
  { label: 'Dark', value: 'dark', icon: 'i-lucide-moon' },
] as const;

const items = computed<DropdownMenuItem[]>(() =>
  choices.map(({ label, value, icon }) => ({
    label,
    icon,
    type: 'checkbox' as const,
    checked: mode.store.value === value,
    onSelect: () => (mode.store.value = value),
  })),
);

const icon = computed(() => (mode.state.value === 'dark' ? 'i-lucide-moon' : 'i-lucide-sun'));
</script>

<!-- Chooses light, dark or the system's colours. -->
<template>
  <UDropdownMenu :items="items" :content="{ align: 'end' }">
    <UButton :icon="icon" color="neutral" variant="ghost" aria-label="Change color mode" />
  </UDropdownMenu>
</template>
