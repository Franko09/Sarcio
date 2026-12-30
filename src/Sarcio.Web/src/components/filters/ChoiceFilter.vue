<script setup lang="ts" generic="T">
import { computed } from 'vue';

const props = defineProps<{
  /** What is filtered on, e.g. "Asset": the field's accessible name, and its placeholder "Asset: All". */
  label: string;
  options: readonly T[];
  keyOf: (option: T) => string;
  labelOf: (option: T) => string;
  /** Stands in for a chosen key that isn't among the options, e.g. from a typed link, so it stays shown. */
  missing: (key: string) => T;
  noOptionsText: string;
}>();

/** The chosen option's key, or '' for all. */
const value = defineModel<string>({ required: true });

interface Item {
  value: string;
  label: string;
}

const items = computed<Item[]>(() => {
  const shown = props.options.map((option) => ({ value: props.keyOf(option), label: props.labelOf(option) }));
  if (value.value && !shown.some((item) => item.value === value.value)) {
    shown.unshift({ value: value.value, label: props.labelOf(props.missing(value.value)) });
  }
  return shown;
});

const chosen = computed({
  get: () => items.value.find((item) => item.value === value.value),
  set: (item: Item | undefined) => (value.value = item?.value ?? ''),
});
</script>

<!-- A filter above a list that narrows it to one choice, searching the options as you type. -->
<template>
  <USelectMenu
    v-model="chosen"
    :items="items"
    :placeholder="`${label}: All`"
    :aria-label="label"
    :search-input="{ placeholder: `Search ${label.toLowerCase()}…` }"
    :clear="{ 'aria-label': `Show all, whatever the ${label.toLowerCase()}` }"
    class="sm:w-56"
    :ui="{ placeholder: 'text-default' }"
  >
    <template v-if="chosen" #default>
      <span class="truncate">{{ label }}: {{ chosen.label }}</span>
    </template>
    <template #empty>{{ noOptionsText }}</template>
  </USelectMenu>
</template>
