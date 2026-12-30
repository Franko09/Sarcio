<script setup lang="ts">
defineProps<{
  /** Values already recorded, e.g. every location, so the same one is spelled the same way. */
  suggestions: readonly string[];
  placeholder?: string;
  maxlength: number;
}>();

const value = defineModel<string>({ required: true });
</script>

<!-- A free-text input that suggests values already recorded, such as a location or a team. -->
<template>
  <UInputMenu
    v-model="value"
    mode="autocomplete"
    :items="[...suggestions]"
    :placeholder="placeholder"
    :maxlength="maxlength"
    class="w-full"
  />
</template>
