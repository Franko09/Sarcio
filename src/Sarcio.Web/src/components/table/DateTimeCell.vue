<script setup lang="ts">
import { computed } from 'vue';
import { formatFullDateTime, formatShortDateTime } from '../../lib/dates';

const props = withDefaults(
  defineProps<{
    value: Date;
    /** Shows the date in red with a warning icon. */
    overdue?: boolean;
  }>(),
  { overdue: false },
);

const fullDate = computed(() => formatFullDateTime(props.value));
</script>

<!-- A short local date and time, with the full date and time on hover. -->
<template>
  <UTooltip :text="overdue ? `Overdue since ${fullDate}` : fullDate">
    <span class="inline-flex items-center gap-1" :class="{ 'font-semibold text-error': overdue }">
      <UIcon v-if="overdue" name="i-lucide-triangle-alert" class="size-4" aria-label="Overdue" role="img" />
      {{ formatShortDateTime(value) }}
    </span>
  </UTooltip>
</template>
