<script setup lang="ts">
defineProps<{
  heading: string;
  /** The text, line breaks kept; when null or empty, `emptyText` shows instead, muted. */
  text: string | null;
  emptyText: string;
}>();
</script>

<!-- A headed block of free text in a details drawer, such as a description or notes. -->
<template>
  <section>
    <h3 class="mb-1 text-sm font-semibold text-highlighted">{{ heading }}</h3>
    <p class="text-sm whitespace-pre-line wrap-anywhere" :class="{ 'text-muted italic': !text }">
      {{ text || emptyText }}
    </p>
  </section>
</template>
