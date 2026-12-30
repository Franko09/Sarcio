<script setup lang="ts" generic="V extends string">
import { computed } from 'vue';

export interface FilterOption<V extends string> {
  value: V;
  label: string;
}

const props = defineProps<{
  label: string;
  options: readonly FilterOption<V>[];
}>();

const selected = defineModel<V[]>({ required: true });

const summary = computed(() => {
  if (selected.value.length === props.options.length) return 'All';
  if (selected.value.length === 0) return 'None';
  if (selected.value.length === 1)
    return props.options.find((option) => option.value === selected.value[0])?.label ?? selected.value[0];
  return `${selected.value.length} selected`;
});

// The menu works with plain strings; the options' own type comes back on the way out.
const items = computed(() => props.options.map(({ value, label }) => ({ value: value as string, label })));
const picked = computed<string[]>({
  get: () => selected.value,
  // Keep the options' order, whatever order they were clicked in.
  set: (values) =>
    (selected.value = props.options.map((option) => option.value).filter((value) => values.includes(value))),
});
</script>

<!-- A drop-down of choices to tick. Shows a short summary, e.g. "Status: 3 selected". -->
<template>
  <USelect v-model="picked" :items="items" value-key="value" multiple :aria-label="label" class="sm:min-w-44">
    <template #default>
      <span class="truncate">{{ label }}: {{ summary }}</span>
    </template>
  </USelect>
</template>
