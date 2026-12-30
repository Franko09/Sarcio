<script setup lang="ts">
defineProps<{
  /** Whether the filters differ from the default view. */
  canClear: boolean;
}>();

defineEmits<{ clear: [] }>();

defineSlots<{
  /** The search box and filters, in order. */
  default(): unknown;
}>();
</script>

<!-- The row of search and filters above a list, ending with "Clear filters". Stacks on a phone. -->
<template>
  <div class="mb-4 flex flex-col flex-wrap gap-3 sm:flex-row sm:items-center">
    <slot />
    <UButton
      variant="ghost"
      color="neutral"
      size="sm"
      icon="i-lucide-funnel-x"
      :disabled="!canClear"
      class="self-start sm:self-auto"
      @click="$emit('clear')"
    >
      Clear filters
    </UButton>
  </div>
</template>
