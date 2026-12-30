<script setup lang="ts">
defineProps<{
  /** Says what is searched, e.g. "Search number, title or asset". */
  placeholder: string;
  /** Names the box for screen readers, e.g. "Search requests". */
  label: string;
}>();

const value = defineModel<string>({ required: true });
</script>

<!-- The search box at the start of a filter bar. -->
<template>
  <UInput
    v-model="value"
    :placeholder="placeholder"
    :aria-label="label"
    icon="i-lucide-search"
    type="search"
    class="sm:max-w-96 sm:flex-[1_1_320px]"
  />
</template>
