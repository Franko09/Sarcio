<script setup lang="ts">
import AppLogo from './AppLogo.vue';
import ColorModeMenu from './ColorModeMenu.vue';

defineProps<{
  title: string;
  description?: string;
}>();
</script>

<!-- The frame of the pages used before signing in: the logo over a card, without the app's navigation. -->
<template>
  <div class="flex min-h-dvh flex-col items-center justify-center gap-6 bg-muted px-4 py-10">
    <div class="absolute top-3 right-3"><ColorModeMenu /></div>
    <AppLogo />
    <UCard class="w-full max-w-md" :ui="{ body: 'flex flex-col gap-5 sm:p-8' }">
      <div class="flex flex-col gap-1">
        <h1 class="text-xl font-bold tracking-tight text-highlighted">{{ title }}</h1>
        <p v-if="description" class="text-sm text-muted">{{ description }}</p>
      </div>
      <slot />
    </UCard>
  </div>
</template>
