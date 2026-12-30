<script setup lang="ts">
withDefaults(
  defineProps<{
    /** What a screen reader hears while it loads, e.g. "Loading request". */
    label: string;
    /** How many label and value lines to show. */
    lines?: number;
  }>(),
  { lines: 5 },
);
</script>

<!-- Grey placeholders the shape of a details drawer: chips, a text block and lines. -->
<template>
  <div class="flex flex-col gap-3" aria-busy="true" :aria-label="label" role="status">
    <div class="flex gap-2">
      <USkeleton class="h-6 w-22 rounded-full" />
      <USkeleton class="h-6 w-30 rounded-full" />
    </div>
    <USkeleton class="h-4 w-2/5" />
    <USkeleton class="h-16 rounded-xl" />
    <USkeleton v-for="line in lines" :key="line" class="h-4" />
  </div>
</template>
