<script setup lang="ts">
defineProps<{
  title: string;
  description?: string;
}>();

defineSlots<{
  /** Buttons shown on the right, such as "New request". */
  actions?(): unknown;
}>();
</script>

<!-- Title block at the top of every page. -->
<template>
  <div class="mb-6 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
    <div class="flex flex-col gap-1">
      <h1 class="text-2xl font-semibold text-highlighted sm:text-3xl">{{ title }}</h1>
      <p v-if="description" class="text-sm text-muted">{{ description }}</p>
    </div>
    <div v-if="$slots.actions" class="flex gap-2">
      <slot name="actions" />
    </div>
  </div>
</template>
