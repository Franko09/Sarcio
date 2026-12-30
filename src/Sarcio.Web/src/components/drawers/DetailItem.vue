<script setup lang="ts">
import { useSlots } from 'vue';

const props = withDefaults(
  defineProps<{
    label: string;
    /** The value as text; or give it in the slot. When empty, `emptyText` shows instead, muted. */
    value?: string | null;
    emptyText?: string;
  }>(),
  { value: undefined, emptyText: 'Not recorded' },
);

const slots = useSlots();
const isEmpty = () => !slots.default && (props.value === null || props.value === undefined || props.value === '');
</script>

<!-- One label and its value in a DetailList. -->
<template>
  <dt class="text-muted">{{ label }}</dt>
  <dd class="m-0 min-w-0 wrap-anywhere" :class="{ 'text-muted italic': isEmpty() }">
    <slot>{{ isEmpty() ? emptyText : value }}</slot>
  </dd>
</template>
